using System.ComponentModel.DataAnnotations;

namespace GraphQLClient.DataAccess.Model
{
    public class CreateOutgoingMovementModel
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 1000000)]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal UnitPrice { get; set; }

        [Required]
        public string? RecipientName { get; set; }

        [Required]
        public string? RecipientPassport { get; set; }

        public string? RecipientAddress { get; set; }

        [Required]
        public string? RecipientPhone { get; set; }

        [Required]
        [EmailAddress]
        public string? RecipientEmail { get; set; }

        [Required]
        public string? StorekeeperName { get; set; }

        [Required]
        public DateTime MovementDate { get; set; } = DateTime.Today;
    }
}
