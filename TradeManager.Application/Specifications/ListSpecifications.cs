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
        (!p.To.HasValue || o.OrderDate < p.To.Value.Date.AddDays(1)))
    {
        if (p.Sort == "oldest") AddOrderBy(o => o.OrderDate);
        else AddOrderByDesc(o => o.OrderDate);
        ApplyPagination(p);
    }
}
