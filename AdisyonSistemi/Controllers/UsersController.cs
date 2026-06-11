using AdisyonSistemi.Data;
using AdisyonSistemi.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdisyonSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // 1. PIN KONTROL ET (Login İşlemi)
        [HttpPost("verify")]
        public async Task<IActionResult> VerifyPin([FromBody] string pinCode)
        {
            // Eğer veritabanında hiç kullanıcı yoksa, 1234 şifreli Admin'i otomatik oluştur
            if (!await _context.Users.AnyAsync())
            {
                _context.Users.Add(new User { Name = "Yönetici", PinCode = "1234", Role = "Admin" });
                _context.Users.Add(new User { Name = "Garson 1", PinCode = "1111", Role = "Personel" });
                await _context.SaveChangesAsync();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.PinCode == pinCode);

            if (user == null)
                return Unauthorized(new { message = "Hatalı PIN Kodu!" });

            return Ok(new { success = true, userId = user.Id, name = user.Name, role = user.Role });
        }

        // 2. KULLANICILARI LİSTELE (Admin Panelinde Göstermek İçin)
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(await _context.Users.ToListAsync());
        }

        // 3. YENİ KULLANICI EKLE
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] User user)
        {
            if (await _context.Users.AnyAsync(u => u.PinCode == user.PinCode))
                return BadRequest("Bu PIN kodu zaten kullanılıyor.");

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        // 4. KULLANICI SİL
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok();
        }
        // 5. YÖNETİCİ ŞİFRESİNİ GÜNCELLE
        [HttpPost("change-admin-pin")]
        public async Task<IActionResult> ChangeAdminPin([FromBody] string newPin)
        {
            // Veritabanındaki 'Admin' yetkili kullanıcıyı bul
            var adminUser = await _context.Users.FirstOrDefaultAsync(u => u.Role == "Admin");

            if (adminUser == null)
            {
                // Eğer yanlışlıkla silindiyse tekrar oluştur
                adminUser = new User { Name = "Yönetici", Role = "Admin", PinCode = newPin };
                _context.Users.Add(adminUser);
            }
            else
            {
                // Mevcut adminin şifresini güncelle
                adminUser.PinCode = newPin;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Yönetici şifresi güncellendi." });
        }
    }
}