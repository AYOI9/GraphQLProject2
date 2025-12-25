namespace GraphQLClient.DataAccess.Model
{
    public class CreateProductReturnModel
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public decimal UnitPrice { get; set; }
        public int MinStock { get; set; }
    }
}
