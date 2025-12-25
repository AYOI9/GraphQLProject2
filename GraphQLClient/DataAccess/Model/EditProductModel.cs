using System.ComponentModel.DataAnnotations;

namespace GraphQLClient.DataAccess.Model
{
    public class EditProductModel
    {
        [Required]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Цена должна быть больше 0")]
        public decimal UnitPrice { get; set; }

        [Range(0, 1000000)]
        public int MinStock { get; set; }
    }
}
