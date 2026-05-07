using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductReviewApi.Data;
using ProductReviewApi.Models;

namespace ProductReviewApi.Controllers;

[ApiController]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReviewsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("api/products/{productId}/reviews")]
    public IActionResult GetProductReviews(long productId)
    {
        var reviews = _context.Reviews
            .Where(r => r.ProductId == productId)
            .ToList();

        return Ok(reviews);
    }

    [HttpPost("api/products/{productId}/reviews")]
    public IActionResult AddReview(long productId, Review review)
    {
        review.ProductId = productId;

        review.CreatedAt = DateTime.UtcNow;

        _context.Reviews.Add(review);

        _context.SaveChanges();

        return StatusCode(201, review);
    }

    [HttpGet("api/reviews/{id}")]
    public IActionResult GetReview(long id)
    {
        var review = _context.Reviews.Find(id);

        if (review == null)
            return NotFound();

        return Ok(review);
    }

    [HttpPut("api/reviews/{id}")]
    public IActionResult UpdateReview(long id, Review updated)
    {
        var review = _context.Reviews.Find(id);

        if (review == null)
            return NotFound();

        review.Rating = updated.Rating;
        review.Comment = updated.Comment;
        review.ReviewerName = updated.ReviewerName;

        _context.SaveChanges();

        return Ok(review);
    }

    [HttpDelete("api/reviews/{id}")]
    public IActionResult DeleteReview(long id)
    {
        var review = _context.Reviews.Find(id);

        if (review == null)
            return NotFound();

        _context.Reviews.Remove(review);

        _context.SaveChanges();

        return NoContent();
    }
}