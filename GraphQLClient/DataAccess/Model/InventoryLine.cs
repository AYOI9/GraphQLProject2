namespace GraphQLClient.DataAccess.Model
{
    public class InventoryLine
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int QuantityOnHand { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalValue { get; set; }
    }
}
