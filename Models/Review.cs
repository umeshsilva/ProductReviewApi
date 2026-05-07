using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ProductReviewApi.Models;

public class Review
{
    public long Id { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(500)]
    public string Comment { get; set; } = "";

    [MaxLength(100)]
    public string ReviewerName { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public long ProductId { get; set; }

    [ForeignKey("ProductId")]

    [JsonIgnore]
    public Product? Product { get; set; }
}