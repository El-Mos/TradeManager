namespace TradeManager.Domain.Enums.Invoices
{
    [Flags]
    public enum InvoiceAlert
    {
        None = 0,
        PriceDiffers = 1,
        Discount = 2,
        Cancelled = 4,
        Edited = 8,
        ScrapSale = 16
    }
}
