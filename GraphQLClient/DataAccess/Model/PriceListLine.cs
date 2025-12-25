namespace GraphQLClient.DataAccess.Model
{
    public class PriceListLine
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
