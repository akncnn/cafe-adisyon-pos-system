using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Sockets;

namespace AdisyonSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemController : ControllerBase
    {
        // Uygulamayı kapatmak için gerekli olan servis
        private readonly IHostApplicationLifetime _appLifetime;

        // Constructor (Yapıcı Metot): Servisi içeri alıyoruz
        public SystemController(IHostApplicationLifetime appLifetime)
        {
            _appLifetime = appLifetime;
        }

        // 1. MEVCUT ÖZELLİK: IP Adresini Getir
        [HttpGet("ip")]
        public IActionResult GetLocalIpAddress()
        {
            string localIp = "IP Bulunamadı";
            var host = Dns.GetHostEntry(Dns.GetHostName());

            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    localIp = ip.ToString();
                    break;
                }
            }

            return Ok(new
            {
                ip = localIp,
                port = Request.Host.Port,
                fullUrl = $"http://{localIp}:{Request.Host.Port}"
            });
        }
        // 4. YENİ ÖZELLİK: Veritabanını Yedekle
        [HttpPost("backup")]
        public IActionResult BackupDatabase()
        {
            try
            {
                // 1. Dosya Yollarını Belirle
                string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AdisyonLocal.db");
                string backupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "YEDEKLER");

                // 2. Yedek Klasörü Yoksa Oluştur
                if (!Directory.Exists(backupFolder))
                {
                    Directory.CreateDirectory(backupFolder);
                }

                // 3. Yedek Dosya İsmi (Örn: Adisyon_2026-01-15_18-30.db)
                string dateStr = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
                string backupPath = Path.Combine(backupFolder, $"AdisyonYedek_{dateStr}.db");

                // 4. Kopyala (Veritabanı çalışırken de kopyalanabilir)
                System.IO.File.Copy(dbPath, backupPath, true);

                // 5. Eski Yedekleri Temizle (Son 30 yedeği tut, eskileri sil - Yer dolmasın)
                var files = new DirectoryInfo(backupFolder).GetFiles().OrderByDescending(x => x.CreationTime).ToList();
                if (files.Count > 30)
                {
                    foreach (var file in files.Skip(30))
                    {
                        file.Delete();
                    }
                }

                return Ok(new { message = "Yedekleme başarılı!", path = backupPath });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Yedeklenemedi: " + ex.Message });
            }
        }
        // 2. YENİ ÖZELLİK: Sistemi Kapat
        [HttpPost("shutdown")]
        public IActionResult Shutdown()
        {
            // Bu komut, siyah pencereyi (Console) veya arka plan servisini güvenle durdurur
            _appLifetime.StopApplication();
            return Ok(new { message = "Sistem kapatılıyor..." });
        }

        // 3. YENİ ÖZELLİK: Kalp Atışı (Hayatta Kalma Sinyali)
        [HttpPost("alive")]
        public IActionResult IAmAlive()
        {
            // Sinyal geldi, süreyi güncelle
            AppState.LastHeartbeat = DateTime.Now;
            return Ok();
        }
    }
}