using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GraphQLProject.DataAccess.Entity
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Range(0, 1000000)]
        public int MinStock { get; set; }

        public ICollection<Movement> Movements { get; set; }
    }
}
