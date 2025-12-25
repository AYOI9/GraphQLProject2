namespace GraphQLClient.DataAccess.Model
{
    public class DeleteProductReturnModel
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public decimal UnitPrice { get; set; }
        public int MinStock { get; set; }
    }
}
