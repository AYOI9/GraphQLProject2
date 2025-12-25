using System.ComponentModel.DataAnnotations;

namespace GraphQLClient.DataAccess.Model
{
    public class Movement
    {
        public int MovementId { get; set; }
        public DateTime MovementDate { get; set; }
        public string? Type { get; set; } // IN / OUT

        [Range(1, 1000000)]
        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public string? SupplierName { get; set; }

        public string? RecipientName { get; set; }
        public string? RecipientPassport { get; set; }
        public string? RecipientAddress { get; set; }
        public string? RecipientPhone { get; set; }
        public string? RecipientEmail { get; set; }

        public string? StorekeeperName { get; set; }
    }
}
