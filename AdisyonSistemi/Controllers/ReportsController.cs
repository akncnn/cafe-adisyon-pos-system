using AdisyonSistemi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdisyonSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/reports/daily (Z Raporu)
        [HttpGet("daily")]
        public async Task<IActionResult> GetDailyReport()
        {
            // Bugünün tarihini al (Saat 00:00'dan itibaren)
            var today = DateTime.Today;

            // Bugün kapatılmış (ödenmiş) siparişleri çek
            var completedOrders = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Where(o => o.IsClosed == true && o.CreatedDate >= today)
                .ToListAsync();

            // 1. Toplam Ciro
            decimal totalRevenue = completedOrders
                .SelectMany(o => o.OrderDetails)
                .Sum(od => od.Quantity * od.UnitPrice);

            // 2. Ürün Bazlı Satışlar (Örn: Çay'dan kaç tane satıldı?)
            var productSales = completedOrders
                .SelectMany(o => o.OrderDetails)
                .GroupBy(od => od.Product.Name)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalQuantity = g.Sum(od => od.Quantity),
                    TotalIncome = g.Sum(od => od.Quantity * od.UnitPrice)
                })
                .OrderByDescending(x => x.TotalIncome) // En çok kazandıran en üstte
                .ToList();

            return Ok(new
            {
                Date = today.ToString("dd.MM.yyyy"),
                TotalRevenue = totalRevenue,
                TotalOrders = completedOrders.Count,
                ProductBreakdown = productSales
            });
        }

        // GET: api/reports/hourly?date=2026-01-23&startHour=14&endHour=17
        [HttpGet("hourly")]
        public IActionResult GetHourlySales(DateTime date, int startHour, int endHour)
        {
            // Saat aralığını ayarla
            var startTime = date.Date.AddHours(startHour);
            // Bitiş saatini o saatin son dakikasına ayarla (Örn: 17:00 seçildiyse 17:59:59 olsun)
            var endTime = date.Date.AddHours(endHour).AddMinutes(59).AddSeconds(59);

            // 1. ÖNCE VERİLERİ FİLTRELE VE SADECE TUTARLARI ÇEK
            // Not: .ToList() diyerek veriyi RAM'e alıyoruz, böylece SQLite'ın toplama hatasından kurtuluyoruz.
            var salesData = _context.Orders
                .Where(x => x.IsClosed == true && x.CreatedDate >= startTime && x.CreatedDate <= endTime)
                .Select(x => x.PaidAmount) // Bize tüm sipariş değil, sadece parası lazım
                .ToList();

            // 2. C# TARAFINDA HESAPLA (RAM üzerinde)
            var totalSales = salesData.Sum();
            var count = salesData.Count();

            return Ok(new
            {
                total = totalSales,
                count = count,
                period = $"{startHour:00}:00 - {endHour:00}:59"
            });
        }

        [HttpGet("range")]
        public async Task<IActionResult> GetRangeReport(DateTime start, DateTime end)
        {
            end = end.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

            var orders = await _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(od => od.Product)
                .Where(x => x.IsClosed == true && x.CreatedDate >= start && x.CreatedDate <= end)
                .ToListAsync();

            var totalRevenue = orders.Sum(x => x.PaidAmount);
            var totalDiscounts = orders.Sum(x => x.DiscountAmount);

            // --- BURASI DEĞİŞTİ: Artık PaymentMethod yok, kumbaralar var ---
            var cashTotal = orders.Sum(x => x.PaidCashAmount);
            var cardTotal = orders.Sum(x => x.PaidCardAmount);
            // -------------------------------------------------------------

            var productBreakdown = orders
                .SelectMany(x => x.OrderDetails)
                .GroupBy(x => x.Product.Name)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalIncome = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(x => x.TotalIncome)
                .Take(10)
                .ToList();

            return Ok(new
            {
                startDate = start.ToShortDateString(),
                endDate = end.ToShortDateString(),
                totalRevenue = totalRevenue,
                totalDiscounts = totalDiscounts,
                cashTotal = cashTotal,
                cardTotal = cardTotal,
                productBreakdown = productBreakdown
            });
        }

        // GÜVENLİK LOGLARINI GETİR
        [HttpGet("logs")]
        public async Task<IActionResult> GetSystemLogs()
        {
            var logs = await _context.SystemLogs
                .OrderByDescending(l => l.Date) // En yeniden eskiye
                .Take(50) // Son 50 işlemi getir
                .ToListAsync();

            return Ok(logs);
        }
    }
}