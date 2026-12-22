namespace postAssesstmenttraining.Invoicing
{
    public record InvoiceLine(string Description, decimal UnitPrice, int Quantity, bool IsTaxable);
}
