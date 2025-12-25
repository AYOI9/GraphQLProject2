namespace GraphQLClient.DataAccess.Model
{
    public class PurchaseOrderLine
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int CurrentQty { get; set; }
        public int MinStock { get; set; }
        public int ToOrder { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal EstimatedCost { get; set; }
    }
}
