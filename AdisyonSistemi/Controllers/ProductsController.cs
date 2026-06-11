using AdisyonSistemi.Data;
using AdisyonSistemi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdisyonSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // Ürünleri kategorileriyle birlikte getir (Include)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            // Sadece IsActive (Aktif) olanları getir
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive == true)
                .ToListAsync();
        }

        // YENİ: Admin Paneli için gizli/açık TÜM ürünleri getir
        [HttpGet("admin-list")]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllProductsForAdmin()
        {
            // Burada "Where" filtresi yok, hepsini çekiyoruz
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }

        // Belirli bir kategoriye ait ürünleri getir (Filtreleme)
        // KATEGORİYE GÖRE GETİRİRKEN:
        [HttpGet("by-category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsByCategory(int categoryId)
        {
            return await _context.Products
                .Where(p => p.CategoryId == categoryId && p.IsActive == true) // Burayı ekle
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, product);
        }

        // YENİ 1: Ürün Güncelleme (Fiyat değişimi veya Pasife alma)
        // PUT: api/products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product product)
        {
            if (id != product.Id) return BadRequest();

            // Veritabanındaki ürünü bul
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null) return NotFound();

            // Alanları güncelle
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.IsActive = product.IsActive; // Stok durumu
            existingProduct.CategoryId = product.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent(); // 204: Başarılı ama veri dönmüyorum
        }

        // YENİ 2: Ürün Silme (Menüden tamamen kaldırma)
        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}