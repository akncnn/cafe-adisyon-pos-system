using AdisyonSistemi.Data;
using AdisyonSistemi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdisyonSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TablesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TablesController(AppDbContext context)
        {
            _context = context;
        }

        // GÜNCELLENMİŞ GET METODU (Süre bilgisi içerir)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetTables()
        {
            var tables = await _context.Tables
                .Select(t => new
                {
                    t.Id,
                    t.TableName,
                    t.IsOccupied,
                    // Eğer masa doluysa, açık olan siparişin tarihini al
                    OrderStartTime = t.IsOccupied
                        ? _context.Orders.Where(o => o.TableId == t.Id && !o.IsClosed).Select(o => o.CreatedDate).FirstOrDefault()
                        : (DateTime?)null
                })
                .ToListAsync();

            return Ok(tables);
        }

        // YENİ 1: Masa Ekleme (POST)
        [HttpPost]
        public async Task<IActionResult> CreateTable([FromBody] Table table)
        {
            if (string.IsNullOrEmpty(table.TableName))
                return BadRequest("Masa adı boş olamaz.");

            // Varsayılan ayarlar
            table.IsOccupied = false;

            _context.Tables.Add(table);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTables), new { id = table.Id }, table);
        }

        // YENİ 2: Masa Adı Değiştirme (PUT)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTable(int id, [FromBody] Table table)
        {
            var existingTable = await _context.Tables.FindAsync(id);
            if (existingTable == null) return NotFound();

            existingTable.TableName = table.TableName; // Sadece ismini değiştiriyoruz

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // YENİ 3: Masa Silme (DELETE)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTable(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null) return NotFound();

            // Güvenlik: Dolu masa silinmesin!
            if (table.IsOccupied)
                return BadRequest("Dolu masa silinemez! Önce hesabı kapatın.");

            _context.Tables.Remove(table);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // YENİ: Masa Taşıma İşlemi
        [HttpPost("move")]
        public async Task<IActionResult> MoveTable([FromBody] MoveTableDto request)
        {
            // 1. Kaynak masa (Eski) ve Hedef masa (Yeni) kontrolü
            var sourceTable = await _context.Tables.FindAsync(request.SourceTableId);
            var targetTable = await _context.Tables.FindAsync(request.TargetTableId);

            if (sourceTable == null || targetTable == null) return NotFound("Masa bulunamadı.");
            if (!sourceTable.IsOccupied) return BadRequest("Boş masa taşınamaz.");
            if (targetTable.IsOccupied) return BadRequest("Hedef masa dolu! (Birleştirme özelliği şu an aktif değil)");

            // 2. Aktif siparişi bul
            var activeOrder = await _context.Orders
                .FirstOrDefaultAsync(o => o.TableId == request.SourceTableId && !o.IsClosed);

            if (activeOrder == null) return BadRequest("Taşınacak aktif sipariş yok.");

            // 3. TRANSFER İŞLEMİ
            // Siparişi yeni masaya aktar
            activeOrder.TableId = request.TargetTableId;

            // Eski masayı boşalt
            sourceTable.IsOccupied = false;

            // Yeni masayı doldur
            targetTable.IsOccupied = true;

            await _context.SaveChangesAsync();

            return Ok(new { message = $"Masa {sourceTable.TableName}, {targetTable.TableName} konumuna taşındı." });
        }

        // DTO Sınıfı (Bunu class'ın dışına veya altına ekleyebilirsin)
        public class MoveTableDto
        {
            public int SourceTableId { get; set; }
            public int TargetTableId { get; set; }
        }
    }
}