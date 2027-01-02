using System.Data;
using Microsoft.EntityFrameworkCore;
using TradeManager.Application.Interfaces.Invoices;
using TradeManager.Application.Interfaces.Prices;
using TradeManager.Application.Models.Common;
using TradeManager.Application.Models.Invoices;
using TradeManager.Application.Specifications;
using TradeManager.Domain.Entities.Invoices;
using TradeManager.Domain.Entities.Orders;
using TradeManager.Domain.Enums;
using TradeManager.Domain.Enums.Invoices;
using TradeManager.Infrastructure.Persistence;

namespace TradeManager.Infrastructure.Services;

public sealed class InvoiceService : IInvoiceService
{
    // Scrap invoices accept items of the category with this code only
    private const string ScrapCategoryCode = "SCRAP";

    private const string InvoiceMissing = "الفاتورة غير موجودة.";
    private const string CompanyUnavailable = "الشركة غير موجودة أو موقوفة أو نوعها لا يناسب الفاتورة.";
    private const string ContactUnavailable = "جهة الاتصال لا تتبع الشركة أو موقوفة.";
    private const string DueDateInvalid = "تاريخ الاستحقاق مينفعش يكون قبل تاريخ الفاتورة.";
    private const string ScrapSalesOnly = "فاتورة الخردة بيع بس ومن غير أوردر.";
    private const string ScrapItemsOnly = "فاتورة الخردة تقبل أصناف تصنيف الخردة بس.";
    private const string OrderMismatch = "الأوردر غير موجود أو لا يناسب الشركة ونوع الفاتورة.";
    private const string OrderLineMismatch = "سطر الأوردر لا يطابق الصنف.";
    private const string OrderQuantityExceeded = "الكمية أكبر من المتبقي للفوترة في الأوردر.";
    private const string LineInvalid = "فيه صنف أو وحدة موقوفة أو غير مناسبة لنوع الفاتورة.";
    private const string PriceMissing = "اكتب السعر، مفيش سعر مقترح للوحدة دي.";
    private const string SaveForbidden = "حفظ السعر للشركة للأونر والأدمن بس.";
    private const string DiscountInvalid = "الخصم أكبر من المبلغ.";
    private const string NotEditable = "الفاتورة ملغاة أو عليها مدفوعات أو مرتجعات.";

    private readonly AppIdentityDbContext _db;
    private readonly IPriceService _prices;

    public InvoiceService(AppIdentityDbContext db, IPriceService prices)
    {
        _db = db;
        _prices = prices;
    }

    public async Task<Pagination<InvoiceListItemDto>> GetInvoicesAsync(
        InvoiceSpecParams parameters, CancellationToken ct)
    {
        var spec = new InvoicesSpecification(parameters);
        var count = await _db.Invoices.CountAsync(spec.Criteria, ct);
        var rows = await SpecificationEvaluator
            .GetQuery(_db.Invoices.AsNoTracking(), spec)
            .Select(i => new
            {
                i.Id, i.InvoiceNumber, i.Type, i.Purpose, CompanyName = i.Company.Name,
                i.InvoiceDate, i.TotalAmount, i.Status, i.CreatedByName, i.Alerts
            })
            .ToListAsync(ct);

        var data = rows.Select(i => new InvoiceListItemDto(
            i.Id, i.InvoiceNumber, i.Type, i.Purpose, i.CompanyName, i.InvoiceDate,
            i.TotalAmount, i.Status, i.CreatedByName, InvoiceAlertText.From(i.Alerts))).ToList();

        return new Pagination<InvoiceListItemDto>(
            parameters.PageIndex, parameters.PageSize, count, data);
    }

    public async Task<Result<InvoiceDetailsDto>> GetInvoiceAsync(int id, CancellationToken ct)
    {
        var invoice = await LoadAsync(id, ct);
        return invoice is null
            ? Result<InvoiceDetailsDto>.NotFound(InvoiceMissing)
            : Result<InvoiceDetailsDto>.Ok(ToDetails(invoice));
    }

    public async Task<Result<InvoiceDetailsDto>> CreateAsync(
        InvoiceCreateDto dto, string userName, bool canSavePrices, CancellationToken ct)
    {
        await using var transaction = await _db.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, ct);

        var invoice = new Invoice
        {
            // Temporary; replaced by a number built from the Id
            InvoiceNumber = Guid.NewGuid().ToString("N"),
            Type = dto.Type!.Value,
            Purpose = dto.Purpose,
            CompanyId = dto.CompanyId,
            OrderId = dto.OrderId,
            Status = InvoiceStatus.Issued,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByName = userName
        };

        var failure = await FillAsync(invoice, dto, canSavePrices, ct);
        if (failure is not null)
            return failure;

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync(ct);
        var prefix = invoice.Type == InvoiceType.Sales ? "SI" : "PI";
        invoice.InvoiceNumber = $"{prefix}-{invoice.Id:D6}";
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return Result<InvoiceDetailsDto>.Created(ToDetails((await LoadAsync(invoice.Id, ct))!));
    }

    public async Task<Result<InvoiceDetailsDto>> UpdateAsync(
        int id, InvoiceUpdateDto dto, bool canSavePrices, CancellationToken ct)
    {
        await using var transaction = await _db.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, ct);

        var invoice = await LoadAsync(id, ct);
        if (invoice is null)
            return Result<InvoiceDetailsDto>.NotFound(InvoiceMissing);
        if (await IsLockedAsync(invoice, ct))
            return Result<InvoiceDetailsDto>.Conflict(NotEditable);

        var failure = await FillAsync(invoice, dto, canSavePrices, ct);
        if (failure is not null)
            return failure;

        invoice.Alerts |= InvoiceAlert.Edited;
        invoice.ReviewedAtUtc = null; // goes back to review
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return Result<InvoiceDetailsDto>.Ok(ToDetails((await LoadAsync(id, ct))!));
    }

    public async Task<Result<bool>> CancelAsync(int id, CancellationToken ct)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (invoice is null)
            return Result<bool>.NotFound(InvoiceMissing);
        if (await IsLockedAsync(invoice, ct))
            return Result<bool>.Conflict(NotEditable);

        invoice.Status = InvoiceStatus.Cancelled;
        invoice.Alerts |= InvoiceAlert.Cancelled;
        invoice.ReviewedAtUtc = null;
        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    // ---------- Review ----------
    public async Task<Result<bool>> MarkReviewedAsync(int id, CancellationToken ct)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (invoice is null)
            return Result<bool>.NotFound(InvoiceMissing);

        invoice.ReviewedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    public Task<List<DeliveryReversalDto>> GetUnreviewedReversalsAsync(CancellationToken ct) =>
        _db.Set<DeliveryReversal>().AsNoTracking()
            .Where(x => x.ReviewedAtUtc == null)
            .OrderByDescending(x => x.ReversedAtUtc)
            .Select(x => new DeliveryReversalDto(
                x.Id, x.OrderId, x.Order.OrderNumber, x.FulfillmentDate,
                x.Details, x.ReversedByName, x.ReversedAtUtc))
            .ToListAsync(ct);

    public async Task<Result<bool>> MarkReversalReviewedAsync(int id, CancellationToken ct)
    {
        var row = await _db.Set<DeliveryReversal>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row is null)
            return Result<bool>.NotFound("العملية غير موجودة.");

        row.ReviewedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return Result<bool>.NoContent();
    }

    // ---------- Helpers ----------
    // Validates and fills header, lines and totals; null means success
    private async Task<Result<InvoiceDetailsDto>?> FillAsync(
        Invoice invoice, InvoiceUpdateDto dto, bool canSavePrices, CancellationToken ct)
    {
        static Result<InvoiceDetailsDto> Invalid(string message) =>
            Result<InvoiceDetailsDto>.Invalid(message);

        var isSales = invoice.Type == InvoiceType.Sales;
        var isScrap = invoice.Purpose == InvoicePurpose.ScrapSale;

        if (!canSavePrices && dto.Items.Any(x => x.SavePriceForCompany))
            return Result<InvoiceDetailsDto>.Forbidden(SaveForbidden);
        if (dto.DueDate.HasValue && dto.DueDate.Value.Date < dto.InvoiceDate!.Value.Date)
            return Invalid(DueDateInvalid);
        if (isScrap && (!isSales || invoice.OrderId.HasValue))
            return Invalid(ScrapSalesOnly);
        if (!await _db.Companies.AnyAsync(c => c.Id == invoice.CompanyId && c.IsActive
                && (isSales ? c.IsCustomer : c.IsSupplier), ct))
            return Invalid(CompanyUnavailable);
        if (dto.CompanyContactId.HasValue && !await _db.CompanyContacts.AnyAsync(
                c => c.Id == dto.CompanyContactId && c.CompanyId == invoice.CompanyId && c.IsActive, ct))
            return Invalid(ContactUnavailable);

        Order? order = null;
        if (invoice.OrderId.HasValue)
        {
            order = await _db.Orders.Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == invoice.OrderId, ct);
            var orderType = isSales ? OrderType.Sales : OrderType.Purchase;
            if (order is null || order.CompanyId != invoice.CompanyId || order.Type != orderType
                || order.fulfillmentStatus == FulfillmentStatus.Cancelled)
                return Invalid(OrderMismatch);
        }

        var unitIds = dto.Items.Select(x => x.ItemUnitId).Distinct().ToList();
        var units = await _db.ItemUnits
            .Include(u => u.Item).ThenInclude(i => i.Category)
            .Where(u => unitIds.Contains(u.Id))
            .ToListAsync(ct);

        var suggested = await _prices.SuggestAsync(invoice.CompanyId, invoice.Type, unitIds,
            invoice.Id == 0 ? null : invoice.Id, ct);

        var old = invoice.Items.ToList();
        var lines = new List<InvoiceItem>();
        var pricesToSave = new Dictionary<int, decimal>();
        var priceDiffers = false;

        foreach (var input in dto.Items)
        {
            var unit = units.FirstOrDefault(u => u.Id == input.ItemUnitId);
            // Units already on the invoice stay allowed even if stopped later
            var wasThere = old.Any(x => x.ItemUnitId == input.ItemUnitId);
            if (unit is null || (!wasThere && (!unit.Item.IsActive
                    || !(isSales ? unit.CanBeSold : unit.CanBePurchased))))
                return Invalid(LineInvalid);
            if (isScrap && unit.Item.Category.Code != ScrapCategoryCode)
                return Invalid(ScrapItemsOnly);

            if (input.OrderItemId.HasValue)
            {
                var orderLine = order?.Items.FirstOrDefault(x => x.Id == input.OrderItemId);
                if (orderLine is null || orderLine.ItemUnitId != unit.Id)
                    return Invalid(OrderLineMismatch);
            }

            var price = input.UnitPrice ?? suggested[unit.Id];
            if (price is null)
                return Invalid(PriceMissing);
            if (input.Discount > Math.Round(input.Quantity * price.Value, 2))
                return Invalid(DiscountInvalid);

            // An unchanged price on an edited invoice keeps its old mark
            var previous = old.FirstOrDefault(
                x => x.ItemUnitId == unit.Id && x.UnitPrice == price.Value);
            var differs = suggested[unit.Id].HasValue && suggested[unit.Id] != price;
            var exceptional = !input.SavePriceForCompany
                && (previous?.IsExceptionalPrice ?? differs);

            priceDiffers |= differs || exceptional;
            if (input.SavePriceForCompany)
                pricesToSave[unit.Id] = price.Value;

            lines.Add(new InvoiceItem
            {
                ItemId = unit.ItemId,
                ItemUnitId = unit.Id,
                OrderItemId = input.OrderItemId,
                UnitName = unit.UnitName,
                ConversionFactor = unit.ConversionFactor,
                Quantity = input.Quantity,
                UnitPrice = price.Value,
                Discount = input.Discount,
                IsExceptionalPrice = exceptional
            });
        }

        if (order is not null)
        {
            var orderLineIds = order.Items.Select(x => x.Id).ToList();
            var invoiced = await _db.InvoiceItems
                .Where(x => x.OrderItemId != null && orderLineIds.Contains(x.OrderItemId.Value)
                    && x.Invoice.Status != InvoiceStatus.Cancelled && x.InvoiceId != invoice.Id)
                .Select(x => new { OrderItemId = x.OrderItemId!.Value, x.Quantity })
                .ToListAsync(ct);

            foreach (var group in lines.Where(x => x.OrderItemId.HasValue).GroupBy(x => x.OrderItemId!.Value))
            {
                var orderLine = order.Items.First(x => x.Id == group.Key);
                var total = group.Sum(x => x.Quantity)
                    + invoiced.Where(x => x.OrderItemId == group.Key).Sum(x => x.Quantity);
                if (total > orderLine.Quantity - orderLine.CancelledQuantity)
                    return Invalid(OrderQuantityExceeded);
            }
        }

        var subTotal = lines.Sum(x => Math.Round(x.Quantity * x.UnitPrice, 2) - x.Discount);
        if (dto.Discount > subTotal)
            return Invalid(DiscountInvalid);

        _db.InvoiceItems.RemoveRange(old);
        invoice.Items = lines;
        invoice.CompanyContactId = dto.CompanyContactId;
        invoice.InvoiceDate = dto.InvoiceDate!.Value;
        invoice.DueDate = dto.DueDate;
        invoice.Notes = dto.Notes;
        invoice.SubTotal = subTotal;
        invoice.Discount = dto.Discount;
        invoice.TaxAmount = dto.TaxAmount;
        invoice.TotalAmount = subTotal - dto.Discount + dto.TaxAmount;

        var alerts = InvoiceAlert.None;
        if (priceDiffers) alerts |= InvoiceAlert.PriceDiffers;
        if (dto.Discount > 0 || lines.Any(x => x.Discount > 0)) alerts |= InvoiceAlert.Discount;
        if (isScrap) alerts |= InvoiceAlert.ScrapSale;
        invoice.Alerts = alerts;

        await _prices.StageAsync(invoice.CompanyId, invoice.Type, pricesToSave, ct);
        return null;
    }

    private async Task<bool> IsLockedAsync(Invoice invoice, CancellationToken ct) =>
        invoice.Status == InvoiceStatus.Cancelled
        || await _db.PaymentAllocations.AnyAsync(x => x.InvoiceId == invoice.Id, ct)
        || await _db.Returns.AnyAsync(x => x.InvoiceId == invoice.Id, ct);

    private Task<Invoice?> LoadAsync(int id, CancellationToken ct) =>
        _db.Invoices
            .Include(i => i.Company)
            .Include(i => i.CompanyContact)
            .Include(i => i.Items).ThenInclude(x => x.Item)
            .FirstOrDefaultAsync(i => i.Id == id, ct);

    private static InvoiceDetailsDto ToDetails(Invoice i) =>
        new(i.Id, i.InvoiceNumber, i.Type, i.Purpose, i.CompanyId, i.Company.Name,
            i.CompanyContact?.Name, i.OrderId, i.InvoiceDate, i.DueDate,
            i.SubTotal, i.Discount, i.TaxAmount, i.TotalAmount, i.Status, i.Notes,
            i.CreatedByName, i.ReviewedAtUtc, InvoiceAlertText.From(i.Alerts),
            i.Items.Select(x => new InvoiceLineDto(
                x.Id, x.ItemUnitId, x.Item.Name, x.UnitName, x.OrderItemId,
                x.Quantity, x.UnitPrice, x.Discount,
                Math.Round(x.Quantity * x.UnitPrice, 2) - x.Discount,
                x.IsExceptionalPrice)).ToList());
}
