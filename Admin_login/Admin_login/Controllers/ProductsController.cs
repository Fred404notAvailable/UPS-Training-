using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Admin_login.Data;
using Admin_login.Models;

namespace Admin_login.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.Images.OrderBy(i => i.Id))
                .OrderBy(p => p.Id)
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Images.OrderBy(i => i.Id))
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new { message = $"Product {id} not found." });
            }

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct([FromBody] ProductUpsertDto dto)
        {
            var (primaryImage, galleryUrls) = NormalizeImages(dto);

            var product = new Product
            {
                Name = dto.Name.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
                Price = dto.Price,
                ImageUrl = primaryImage,
                Images = galleryUrls.Select(url => new ProductImage { ImageUrl = url }).ToList()
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT: api/products/5
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Product>> UpdateProduct(int id, [FromBody] ProductUpsertDto dto)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new { message = $"Product {id} not found." });
            }

            var (primaryImage, galleryUrls) = NormalizeImages(dto);

            product.Name = dto.Name.Trim();
            product.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            product.Price = dto.Price;
            product.ImageUrl = primaryImage;

            _context.ProductImages.RemoveRange(product.Images);
            product.Images = galleryUrls
                .Select(url => new ProductImage { ProductId = product.Id, ImageUrl = url })
                .ToList();

            await _context.SaveChangesAsync();

            return Ok(product);
        }

        // DELETE: api/products/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = $"Product {id} not found." });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static (string PrimaryImage, List<string> GalleryUrls) NormalizeImages(ProductUpsertDto dto)
        {
            var cleanedGallery = dto.ImageUrls
                .Where(u => !string.IsNullOrWhiteSpace(u))
                .Select(u => u.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var trimmedPrimary = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim();

            if (cleanedGallery.Count == 0 && trimmedPrimary != null)
            {
                cleanedGallery.Add(trimmedPrimary);
            }

            if (cleanedGallery.Count == 0)
            {
                var label = Uri.EscapeDataString(string.IsNullOrWhiteSpace(dto.Name) ? "Product" : dto.Name.Trim());
                cleanedGallery.Add($"https://placehold.co/300x200?text={label}+1");
                cleanedGallery.Add($"https://placehold.co/300x200?text={label}+2");
            }

            var primaryImage = trimmedPrimary ?? cleanedGallery[0];
            return (primaryImage, cleanedGallery);
        }
    }
}
