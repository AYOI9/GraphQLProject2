namespace GraphQLClient.DataAccess.Model
{
    public class SupplierGoodsLine
    {
        public string? SupplierName { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal TotalSum { get; set; }
    }
}
