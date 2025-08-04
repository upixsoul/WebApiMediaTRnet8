using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiMediaTRnet8.Domain.Entities
{
    // Domain/Entities/Product.cs
    [Table("Product")]
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

}
