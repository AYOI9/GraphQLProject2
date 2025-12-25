using System.ComponentModel.DataAnnotations;

namespace GraphQLClient.DataAccess.Model
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        public string? Name { get; set; }

        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Цена должна быть больше 0")]
        public decimal UnitPrice { get; set; }

        [Range(0, 1000000, ErrorMessage = "Минимальный остаток должен быть >= 0")]
        public int MinStock { get; set; }

        public ICollection<Movement>? Movements { get; set; }
    }
}
