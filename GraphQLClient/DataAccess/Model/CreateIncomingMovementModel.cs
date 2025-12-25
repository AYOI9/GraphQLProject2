using System.ComponentModel.DataAnnotations;

namespace GraphQLClient.DataAccess.Model
{
    public class CreateIncomingMovementModel
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 1000000)]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal UnitPrice { get; set; }

        [Required]
        public string? SupplierName { get; set; }

        [Required]
        public string? StorekeeperName { get; set; }

        [Required]
        public DateTime MovementDate { get; set; } = DateTime.Today;
    }
}
