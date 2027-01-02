using System.Data;
using Microsoft.EntityFrameworkCore;
using TradeManager.Application.Interfaces.Orders;
using TradeManager.Application.Interfaces.Prices;
using TradeManager.Application.Models.Common;
using TradeManager.Application.Models.Orders;
using TradeManager.Application.Specifications;
using TradeManager.Domain.Entities.Orders;
using TradeManager.Domain.Enums;
using TradeManager.Domain.Enums.Invoices;
using TradeManager.Infrastructure.Persistence;

namespace TradeManager.Infrastructure.Services;

public sealed class OrderService : IOrderService
{
    private const string OrderMissing = "الأوردر غير موجود.";
    private const string CompanyUnavailable = "الشركة غير موجودة أو موقوفة أو نوعها لا يناسب الأوردر.";
    private const string ContactUnavailable = "جهة الاتصال لا تتبع الشركة أو موقوفة.";
    private const string LineInvalid = "فيه صنف أو وحدة موقوفة أو غير مناسبة لنوع الأوردر.";
    private const string PriceMissing = "اكتب السعر، الوحدة ملهاش سعر افتراضي.";
    private const string DateInvalid = "التاريخ المتوقع مينفعش يكون قبل تاريخ الأوردر.";
    private const string UpdateLocked = "مينفعش تعدل أوردر حصل عليه تسليم أو إلغاء أو فاتورة.";
    private const string SalesOnly = "حالة التجهيز لأوردرات البيع بس.";
    private const string NothingRemaining = "مفيش كميات باقية في الأوردر.";
    private const string QuantityTooBig = "الكمية أكبر من الباقي.";
    private const string LineMissing = "الصنف غير موجود في الأوردر.";
    private const string FulfillmentMissing = "التسليم غير موجود.";
    private const string AlreadyInvoiced = "مينفعش تلغي كمية اتعملها فاتورة.";
    private const string HasInvoice = "الأوردر عليه فاتورة، مينفعش تلغي التسليم.";

    private readonly AppIdentityDbContext _db;

    private readonly IPriceService _prices;

    public OrderService(AppIdentityDbContext db, IPriceService prices)
    {
        _db = db;
        _prices = prices;
    }

    public async Task<Pagination<OrderListItemDto>> GetOrdersAsync(
        OrderSpecParams parameters, CancellationToken ct)
    {
        var spec = new OrdersSpecification(parameters);
        var count = await _db.Orders.CountAsync(spec.Criteria, ct);
        var data = await SpecificationEvaluator
            .GetQuery(_db.Orders.AsNoTracking(), spec)
            .Select(o => new OrderListItemDto(
                o.Id, o.OrderNumber, o.Type, o.Company.Name, o.OrderDate, o.ExpectedDate,
                o.preparationStatus, o.fulfillmentStatus))
            .ToListAsync(ct);

        return new Pagination<OrderListItemDto>(
            parameters.PageIndex, parameters.PageSize, count, data);
    }

    public async Task<Result<OrderDetailsDto>> GetOrderAsync(int id, CancellationToken ct)
    {
        var order = await LoadOrderAsync(id, ct);
        return order is null
            ? Result<OrderDetailsDto>.NotFound(OrderMissing)
            : Result<OrderDetailsDto>.Ok(await ToDetailsAsync(order, ct));
    }

    public async Task<Result<OrderDetailsDto>> CreateAsync(OrderCreateDto dto, CancellationToken ct)
    {
        var type = dto.Type!.Value;

        var error = await ValidateHeaderAsync(type, dto.CompanyId, dto, ct);
        if (error is not null)
            return Result<OrderDetailsDto>.Invalid(error);

        var (lines, lineError) = await BuildLinesAsync(type, dto.CompanyId, dto.Items, ct);
        if (lineError is not null)
            return Result<OrderDetailsDto>.Invalid(lineError);

        var order = new Order
        {
            // Temporary; replaced by a number built from the Id
            OrderNumber = Guid.NewGuid().ToString("N"),
            Type = type,
            CompanyId = dto.CompanyId,
            preparationStatus = PreparationStatus.InProgress,
            fulfillmentStatus = FulfillmentStatus.NotDelivered,
            Items = lines
        };
        ApplyHeader(order, dto);

        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);
        var prefix = type == OrderType.Sales ? "SO" : "PO";
        order.OrderNumber = $"{prefix}-{order.Id:D6}";
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        var saved = await LoadOrderAsync(order.Id, ct);
        return Result<OrderDetailsDto>.Created(await ToDetailsAsync(saved!, ct));
    }

    public async Task<Result<OrderDetailsDto>> UpdateAsync(
        int id, OrderUpdateDto dto, CancellationToken ct)
    {
        await using var transaction = await BeginSerializableAsync(ct);

        var order = await LoadOrderAsync(id, ct);
        if (order is null)
            return Result<OrderDetailsDto>.NotFound(OrderMissing);
        if (order.Items.Any(i => i.CancelledQuantity > 0)
            || await _db.OrderFulfillments.AnyAsync(f => f.OrderId == id, ct)
            || await _db.Invoices.AnyAsync(i => i.OrderId == id, ct))
            return Result<OrderDetailsDto>.Conflict(UpdateLocked);

        var error = await ValidateHeaderAsync(order.Type, order.CompanyId, dto, ct);
        if (error is not null)
            return Result<OrderDetailsDto>.Invalid(error);

        var (lines, lineError) = await BuildLinesAsync(order.Type, order.CompanyId, dto.Items, ct);
        if (lineError is not null)
            return Result<OrderDetailsDto>.Invalid(lineError);

        _db.OrderItems.RemoveRange(order.Items);
        order.Items = lines;
        ApplyHeader(order, dto);

        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        var saved = await LoadOrderAsync(id, ct);
        return Result<OrderDetailsDto>.Ok(await ToDetailsAsync(saved!, ct));
    }

    public async Task<Result<OrderDetailsDto>> SetPreparationStatusAsync(
        int id, PreparationStatus status, CancellationToken ct)
    {
        var order = await LoadOrderAsync(id, ct);
        if (order is null)
            return Result<OrderDetailsDto>.NotFound(OrderMissing);
        if (order.Type != OrderType.Sales)
            return Result<OrderDetailsDto>.Invalid(SalesOnly);
        if (order.fulfillmentStatus == FulfillmentStatus.Cancelled)
            return Result<OrderDetailsDto>.Conflict(NothingRemaining);

        order.preparationStatus = status;
        await _db.SaveChangesAsync(ct);
        return Result<OrderDetailsDto>.Ok(await ToDetailsAsync(order, ct));
    }

    public async Task<Result<OrderDetailsDto>> AddFulfillmentAsync(
        int id, FulfillmentCreateDto dto, CancellationToken ct)
    {
        await using var transaction = await BeginSerializableAsync(ct);

        var order = await LoadOrderAsync(id, ct);
        if (order is null)
            return Result<OrderDetailsDto>.NotFound(OrderMissing);

        var delivered = await DeliveredAsync(id, ct);
        var fulfillment = new OrderFulfillment
        {
            OrderId = id,
            FulfillmentDate = dto.FulfillmentDate!.Value,
            Notes = dto.Notes
        };

        // The same line sent twice is added up before checking
        foreach (var group in dto.Items.GroupBy(x => x.OrderItemId))
        {
            var line = order.Items.FirstOrDefault(i => i.Id == group.Key);
            if (line is null)
                return Result<OrderDetailsDto>.Invalid(LineMissing);

            var quantity = group.Sum(x => x.Quantity);
            if (quantity > Remaining(line, delivered))
                return Result<OrderDetailsDto>.Invalid(QuantityTooBig);

            fulfillment.Items.Add(new OrderFulfillmentItem
            {
                OrderItemId = line.Id, Quantity = quantity
            });
            delivered[line.Id] = delivered.GetValueOrDefault(line.Id) + quantity;
        }

        _db.OrderFulfillments.Add(fulfillment);
        order.fulfillmentStatus = CalculateStatus(order, delivered);
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return Result<OrderDetailsDto>.Created(await ToDetailsAsync(order, ct));
    }

    public async Task<Result<OrderDetailsDto>> DeleteFulfillmentAsync(
        int id, int fulfillmentId, string userName, CancellationToken ct)
    {
        await using var transaction = await BeginSerializableAsync(ct);

        var order = await LoadOrderAsync(id, ct);
        var fulfillment = await _db.OrderFulfillments
            .Include(f => f.Items)
            .FirstOrDefaultAsync(f => f.Id == fulfillmentId && f.OrderId == id, ct);
        if (order is null || fulfillment is null)
            return Result<OrderDetailsDto>.NotFound(FulfillmentMissing);
        if (await _db.Invoices.AnyAsync(
                i => i.OrderId == id && i.Status != InvoiceStatus.Cancelled, ct))
            return Result<OrderDetailsDto>.Conflict(HasInvoice);

        // Keep a trace for the review page
        _db.Set<DeliveryReversal>().Add(new DeliveryReversal
        {
            OrderId = id,
            FulfillmentDate = fulfillment.FulfillmentDate,
            Details = string.Join("، ", fulfillment.Items.Select(x =>
            {
                var line = order.Items.First(i => i.Id == x.OrderItemId);
                return $"{line.Item.Name}: {x.Quantity:0.###} {line.UnitName}";
            })),
            ReversedByName = userName,
            ReversedAtUtc = DateTime.UtcNow
        });

        _db.OrderFulfillmentItems.RemoveRange(fulfillment.Items);
        _db.OrderFulfillments.Remove(fulfillment);
        await _db.SaveChangesAsync(ct);

        order.fulfillmentStatus = CalculateStatus(order, await DeliveredAsync(id, ct));
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return Result<OrderDetailsDto>.Ok(await ToDetailsAsync(order, ct));
    }

    public async Task<Result<OrderDetailsDto>> CancelItemQuantityAsync(
        int id, int orderItemId, decimal quantity, CancellationToken ct)
    {
        await using var transaction = await BeginSerializableAsync(ct);

        var order = await LoadOrderAsync(id, ct);
        var line = order?.Items.FirstOrDefault(i => i.Id == orderItemId);
        if (order is null || line is null)
            return Result<OrderDetailsDto>.NotFound(LineMissing);

        var delivered = await DeliveredAsync(id, ct);
        if (quantity > Remaining(line, delivered))
            return Result<OrderDetailsDto>.Invalid(QuantityTooBig);

        line.CancelledQuantity += quantity;
        if (await CancelledInvoicedAsync(order, ct))
            return Result<OrderDetailsDto>.Conflict(AlreadyInvoiced);
        order.fulfillmentStatus = CalculateStatus(order, delivered);
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return Result<OrderDetailsDto>.Ok(await ToDetailsAsync(order, ct));
    }

    public async Task<Result<OrderDetailsDto>> CancelOrderAsync(int id, CancellationToken ct)
    {
        await using var transaction = await BeginSerializableAsync(ct);

        var order = await LoadOrderAsync(id, ct);
        if (order is null)
            return Result<OrderDetailsDto>.NotFound(OrderMissing);

        var delivered = await DeliveredAsync(id, ct);
        if (order.Items.All(i => Remaining(i, delivered) <= 0))
            return Result<OrderDetailsDto>.Conflict(NothingRemaining);

        foreach (var line in order.Items)
            line.CancelledQuantity += Remaining(line, delivered);
        if (await CancelledInvoicedAsync(order, ct))
            return Result<OrderDetailsDto>.Conflict(AlreadyInvoiced);

        order.fulfillmentStatus = CalculateStatus(order, delivered);
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return Result<OrderDetailsDto>.Ok(await ToDetailsAsync(order, ct));
    }

    // ---------- Helpers ----------
    private async Task<bool> CancelledInvoicedAsync(Order order, CancellationToken ct)
    {
        var ids = order.Items.Select(x => x.Id).ToList();
        var invoiced = await _db.InvoiceItems
            .Where(x => x.OrderItemId != null && ids.Contains(x.OrderItemId.Value)
                && x.Invoice.Status != InvoiceStatus.Cancelled)
            .Select(x => new { OrderItemId = x.OrderItemId!.Value, x.Quantity })
            .ToListAsync(ct);

        return order.Items.Any(line =>
            invoiced.Where(x => x.OrderItemId == line.Id).Sum(x => x.Quantity)
                > line.Quantity - line.CancelledQuantity);
    }

    private Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction> BeginSerializableAsync(
        CancellationToken ct) =>
        _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

    private Task<Order?> LoadOrderAsync(int id, CancellationToken ct) =>
        _db.Orders
            .Include(o => o.Company)
            .Include(o => o.CompanyContact)
            .Include(o => o.Items).ThenInclude(i => i.Item)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    private async Task<Dictionary<int, decimal>> DeliveredAsync(int orderId, CancellationToken ct)
    {
        var rows = await _db.OrderFulfillmentItems
            .Where(x => x.OrderFulfillment.OrderId == orderId)
            .Select(x => new { x.OrderItemId, x.Quantity })
            .ToListAsync(ct);

        return rows.GroupBy(x => x.OrderItemId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));
    }

    private static decimal Remaining(OrderItem line, Dictionary<int, decimal> delivered) =>
        line.Quantity - line.CancelledQuantity - delivered.GetValueOrDefault(line.Id);

    private static FulfillmentStatus CalculateStatus(
        Order order, Dictionary<int, decimal> delivered)
    {
        var anyDelivered = delivered.Values.Any(q => q > 0);
        var nothingLeft = order.Items.All(i => Remaining(i, delivered) <= 0);

        if (nothingLeft)
            return anyDelivered ? FulfillmentStatus.FullyDelivered : FulfillmentStatus.Cancelled;

        return anyDelivered
            ? FulfillmentStatus.PartiallyDelivered
            : FulfillmentStatus.NotDelivered;
    }

    private async Task<string?> ValidateHeaderAsync(
        OrderType type, int companyId, OrderUpdateDto dto, CancellationToken ct)
    {
        if (dto.ExpectedDate.HasValue && dto.ExpectedDate.Value.Date < dto.OrderDate!.Value.Date)
            return DateInvalid;

        var isSales = type == OrderType.Sales;
        if (!await _db.Companies.AnyAsync(c => c.Id == companyId && c.IsActive
                && (isSales ? c.IsCustomer : c.IsSupplier), ct))
            return CompanyUnavailable;

        if (dto.CompanyContactId.HasValue && !await _db.CompanyContacts.AnyAsync(
                c => c.Id == dto.CompanyContactId && c.CompanyId == companyId && c.IsActive, ct))
            return ContactUnavailable;

        return null;
    }

    private async Task<(List<OrderItem> Lines, string? Error)> BuildLinesAsync(
        OrderType type, int companyId, List<OrderLineInputDto> inputs, CancellationToken ct)
    {
        var unitIds = inputs.Select(x => x.ItemUnitId).Distinct().ToList();
        var units = await _db.ItemUnits
            .Include(u => u.Item)
            .Where(u => unitIds.Contains(u.Id))
            .ToListAsync(ct);

        var suggested = await _prices.SuggestAsync(
            companyId, (InvoiceType)(int)type, unitIds, null, ct);
        var lines = new List<OrderItem>();
        var isSales = type == OrderType.Sales;

        foreach (var input in inputs)
        {
            var unit = units.FirstOrDefault(u => u.Id == input.ItemUnitId);
            if (unit is null || unit.ItemId != input.ItemId || !unit.Item.IsActive
                || !(isSales ? unit.CanBeSold : unit.CanBePurchased))
                return (lines, LineInvalid);

            var price = input.UnitPrice ?? suggested[unit.Id];
            if (price is null)
                return (lines, PriceMissing);

            lines.Add(new OrderItem
            {
                ItemId = unit.ItemId,
                ItemUnitId = unit.Id,
                UnitName = unit.UnitName,
                ConversionFactor = unit.ConversionFactor,
                Quantity = input.Quantity,
                UnitPrice = price.Value
            });
        }

        return (lines, null);
    }

    private static void ApplyHeader(Order order, OrderUpdateDto dto)
    {
        order.CompanyContactId = dto.CompanyContactId;
        order.OrderDate = dto.OrderDate!.Value;
        order.ExpectedDate = dto.ExpectedDate;
        order.Notes = dto.Notes;
    }

    private async Task<OrderDetailsDto> ToDetailsAsync(Order order, CancellationToken ct)
    {
        var fulfillments = await _db.OrderFulfillments.AsNoTracking()
            .Include(f => f.Items)
            .Where(f => f.OrderId == order.Id)
            .OrderBy(f => f.FulfillmentDate)
            .ToListAsync(ct);

        var delivered = fulfillments.SelectMany(f => f.Items)
            .GroupBy(x => x.OrderItemId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        return new OrderDetailsDto(
            order.Id, order.OrderNumber, order.Type, order.CompanyId, order.Company.Name,
            order.CompanyContactId, order.CompanyContact?.Name,
            order.OrderDate, order.ExpectedDate, order.Notes,
            order.preparationStatus, order.fulfillmentStatus,
            order.Items.Select(i => new OrderLineDto(
                i.Id, i.ItemId, i.Item.Name, i.UnitName, i.UnitPrice, i.Quantity,
                delivered.GetValueOrDefault(i.Id), i.CancelledQuantity,
                Remaining(i, delivered))).ToList(),
            fulfillments.Select(f => new FulfillmentDto(
                f.Id, f.FulfillmentDate, f.Notes,
                f.Items.Select(x => new DeliveredLineDto(x.OrderItemId, x.Quantity)).ToList()))
                .ToList());
    }
}
