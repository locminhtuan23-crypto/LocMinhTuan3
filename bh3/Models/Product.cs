using System.ComponentModel.DataAnnotations;

namespace bh3.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        [Range(0, 10000000, ErrorMessage = " Giá phải nằm trong khoảng 0 đến 10.000.000.")]
        public decimal Price { get; set; }
        public string? Description { get; set; }

      
    }
}
