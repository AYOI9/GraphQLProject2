namespace GraphQLClient.DataAccess.Model
{
    public class CreateMovementReturnModel
    {
        public int MovementId { get; set; }
        public DateTime MovementDate { get; set; }
        public string? Type { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int ProductId { get; set; }
        public string? SupplierName { get; set; }
        public string? RecipientName { get; set; }
        public string? StorekeeperName { get; set; }
    }
}
