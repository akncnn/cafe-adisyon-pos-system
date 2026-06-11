using AdisyonSistemi.Data;
using AdisyonSistemi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdisyonSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. LİSTELEME (GET)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            return await _context.Categories.ToListAsync();
        }

        // 2. EKLEME (POST)
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] Category category)
        {
            if (string.IsNullOrEmpty(category.Name)) return BadRequest("İsim boş olamaz");

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return Ok(category);
        }

        // 3. GÜNCELLEME (PUT)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] Category category)
        {
            var existing = await _context.Categories.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = category.Name;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 4. SİLME (DELETE)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            // Kategoriyi, içindeki ürünlerle beraber kontrol etmek için çekiyoruz
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return NotFound();

            // Güvenlik: Eğer içinde ürün varsa silme!
            if (category.Products.Count > 0)
            {
                return BadRequest("Bu kategoride ürünler var! Önce ürünleri silin veya başka kategoriye taşıyın.");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}