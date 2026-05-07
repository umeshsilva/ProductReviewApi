using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProductReviewApi.Models;

public class Product
{
    public long Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    public string? Description { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public List<Review> Reviews { get; set; } = new();
}