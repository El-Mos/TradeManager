using TradeManager.Application.Models.Catalog;
using TradeManager.Application.Models.Companies;
using TradeManager.Application.Models.Orders;
using TradeManager.Domain.Entities.Catalog;
using TradeManager.Domain.Entities.Companies;
using TradeManager.Domain.Entities.Orders;

namespace TradeManager.Application.Specifications;

public sealed class CompaniesSpecification : BaseSpecification<Company>
{
    public CompaniesSpecification(CompanySpecParams p) : base(c =>
        (string.IsNullOrWhiteSpace(p.Search) || c.Name.Contains(p.Search)
            || (c.TaxNumber != null && c.TaxNumber.Contains(p.Search))) &&
        (!p.IsCustomer.HasValue || c.IsCustomer == p.IsCustomer) &&
        (!p.IsSupplier.HasValue || c.IsSupplier == p.IsSupplier) &&
        (!p.IsActive.HasValue || c.IsActive == p.IsActive))
    {
        if (p.Sort == "newest") AddOrderByDesc(c => c.CreatedAtUtc);
        else AddOrderBy(c => c.Name);
        ApplyPagination(p);
    }
}

public sealed class ItemsSpecification : BaseSpecification<Item>
{
    public ItemsSpecification(ItemSpecParams p) : base(i =>
        (string.IsNullOrWhiteSpace(p.Search)
            || i.Name.Contains(p.Search) || i.Code.Contains(p.Search)) &&
        (!p.CategoryId.HasValue || i.CategoryId == p.CategoryId) &&
        (!p.IsActive.HasValue || i.IsActive == p.IsActive))
    {
        if (p.Sort == "code") AddOrderBy(i => i.Code);
        else if (p.Sort == "newest") AddOrderByDesc(i => i.CreatedAtUtc);
        else AddOrderBy(i => i.Name);
        ApplyPagination(p);
    }
}

public sealed class OrdersSpecification : BaseSpecification<Order>
{
    public OrdersSpecification(OrderSpecParams p) : base(o =>
        (string.IsNullOrWhiteSpace(p.Search)
            || o.OrderNumber.Contains(p.Search) || o.Company.Name.Contains(p.Search)) &&
        (!p.Type.HasValue || o.Type == p.Type) &&
        (!p.CompanyId.HasValue || o.CompanyId == p.CompanyId) &&
        (!p.PreparationStatus.HasValue || o.preparationStatus == p.PreparationStatus) &&
        (!p.FulfillmentStatus.HasValue || o.fulfillmentStatus == p.FulfillmentStatus) &&
        (!p.From.HasValue || o.OrderDate >= p.From) &&
        (!p.To.HasValue || o.OrderDate < p.ToExclusive()))
    {
        if (p.Sort == "oldest") AddOrderBy(o => o.OrderDate);
        else AddOrderByDesc(o => o.OrderDate);
        ApplyPagination(p);
    }
}

public sealed class InvoicesSpecification : BaseSpecification<TradeManager.Domain.Entities.Invoices.Invoice>
{
    public InvoicesSpecification(Models.Invoices.InvoiceSpecParams p) : base(i =>
        (string.IsNullOrWhiteSpace(p.Search)
            || i.InvoiceNumber.Contains(p.Search) || i.Company.Name.Contains(p.Search)) &&
        (!p.Type.HasValue || i.Type == p.Type) &&
        (!p.Purpose.HasValue || i.Purpose == p.Purpose) &&
        (!p.Status.HasValue || i.Status == p.Status) &&
        (!p.CompanyId.HasValue || i.CompanyId == p.CompanyId) &&
        (!p.From.HasValue || i.InvoiceDate >= p.From) &&
        (!p.To.HasValue || i.InvoiceDate < p.ToExclusive()) &&
        (!p.IsUnreviewedOnly() || i.ReviewedAtUtc == null) &&
        (!p.IsAlertsOnly() || i.Alerts != TradeManager.Domain.Enums.Invoices.InvoiceAlert.None))
    {
        if (p.Sort == "oldest") AddOrderBy(i => i.InvoiceDate);
        else AddOrderByDesc(i => i.InvoiceDate);
        ApplyPagination(p);
    }
}

public sealed class CompanyPricesSpecification : BaseSpecification<CompanyItemPrice>
{
    public CompanyPricesSpecification(Models.Prices.CompanyPriceSpecParams p) : base(x =>
        (string.IsNullOrWhiteSpace(p.Search) || x.ItemUnit.Item.Name.Contains(p.Search)) &&
        (!p.CompanyId.HasValue || x.CompanyId == p.CompanyId) &&
        (!p.Type.HasValue || x.Type == p.Type))
    {
        AddOrderByDesc(x => x.UpdatedAtUtc);
        ApplyPagination(p);
    }
}

public sealed class PriceHistorySpecification : BaseSpecification<TradeManager.Domain.Entities.Invoices.InvoiceItem>
{
    public PriceHistorySpecification(Models.Prices.PriceHistorySpecParams p) : base(x =>
        x.Invoice.CompanyId == p.CompanyId &&
        x.Invoice.Status == TradeManager.Domain.Enums.Invoices.InvoiceStatus.Issued &&
        (!p.Type.HasValue || x.Invoice.Type == p.Type) &&
        (!p.ItemId.HasValue || x.ItemId == p.ItemId) &&
        (string.IsNullOrWhiteSpace(p.Search) || x.Item.Name.Contains(p.Search)))
    {
        AddOrderByDesc(x => x.Invoice.InvoiceDate);
        ApplyPagination(p);
    }
}
