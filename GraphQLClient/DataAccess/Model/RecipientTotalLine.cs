namespace GraphQLClient.DataAccess.Model
{
    public class RecipientTotalLine
    {
        public string? RecipientName { get; set; }
        public string? RecipientPassport { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalSum { get; set; }
    }
}
