using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductReviewApi.Data;
using ProductReviewApi.Models;

namespace ProductReviewApi.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_context.Products.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(long id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        product.CreatedAt = DateTime.UtcNow;

        _context.Products.Add(product);

        _context.SaveChanges();

        return StatusCode(201, product);
    }

    [HttpPut("{id}")]
    public IActionResult Update(long id, Product updated)
    {
        var product = _context.Products.Find(id);

        if (product == null)
            return NotFound();

        product.Name = updated.Name;
        product.Description = updated.Description;
        product.Price = updated.Price;

        _context.SaveChanges();

        return Ok(product);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(long id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);

        _context.SaveChanges();

        return NoContent();
    }
}