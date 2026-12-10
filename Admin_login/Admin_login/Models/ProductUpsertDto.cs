using System.ComponentModel.DataAnnotations;

namespace Admin_login.Models
{
    public class ProductUpsertDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public List<string> ImageUrls { get; set; } = new();
    }
}
