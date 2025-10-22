using System.ComponentModel.DataAnnotations;


namespace Application.DTO
{
    public class CreateProductDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Price must be greater or equal to 0.")]
        public decimal Price { get; set; }
    }
}
