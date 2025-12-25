using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GraphQLProject.DataAccess.Entity
{
    public class Movement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MovementId { get; set; }

        [Required]
        public DateTime MovementDate { get; set; }

        // "IN" (Поступление) или "OUT" (Выдача)
        [Required]
        public string? Type { get; set; }

        [Required]
        [Range(1, 1000000)]
        public int Quantity { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal UnitPrice { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        // Поставщик (для поступления)
        public string? SupplierName { get; set; }

        // Получатель (для выдачи)
        public string? RecipientName { get; set; }
        public string? RecipientPassport { get; set; }
        public string? RecipientAddress { get; set; }
        public string? RecipientPhone { get; set; }
        public string? RecipientEmail { get; set; }

        // Кладовщик (кто оформил движение)
        public string? StorekeeperName { get; set; }
    }
}
