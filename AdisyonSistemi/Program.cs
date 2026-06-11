using AdisyonSistemi.Data; // Bunu en üste ekle
using Microsoft.EntityFrameworkCore;
using System.Diagnostics; // Tarayýcýyý açmak için bu gerekli


// --- ÇÖKME YAKALAYICI ---
// Program beklenmedik bir hata verip kapanýrsa sebebini kaydeder.
AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
{
    LogYaz($"[KRÝTÝK HATA] Program Çöktü! Hata: {((Exception)e.ExceptionObject).Message}");
};

var builder = WebApplication.CreateBuilder(args);

int port = 5239; // Ýstediðin numarayý ver
builder.WebHost.UseUrls($"http://*:{port}");
// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Bu satýrý ekle (En üste using kýsmýna deðil, direkt builder altýna)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseDefaultFiles(); // index.html gibi varsayýlan dosyalarý arar
app.UseStaticFiles();  // wwwroot klasöründeki dosyalarý dýþarý açar

app.MapControllers();
app.Lifetime.ApplicationStarted.Register(() =>
{
    try
    {
        // Port numarasýný yukarýdaki deðiþkenden alýyoruz
        string url = $"http://localhost:{port}/kasa.html";

        // Brave Browser'ýn standart kurulum yolu (Windows için)
        string bravePath = @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe";

        if (File.Exists(bravePath))
        {
            // BRAVE VARSA: "App Mode" ile aç (Adres çubuðu yok, tam uygulama gibi)
            // --app parametresi siteyi pencere modunda açar
            Process.Start(bravePath, $"--app={url}");
            Console.WriteLine($"\n[SÝSTEM] Brave Browser (App Modu) ile açýldý: {url}\n");
        }
        else
        {
            // BRAVE YOKSA: Windows'un varsayýlan tarayýcýsýný kullan
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            Console.WriteLine($"\n[SÝSTEM] Varsayýlan tarayýcý ile açýldý: {url}\n");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[HATA] Tarayýcý otomatik açýlamadý. Lütfen manuel girin: http://localhost:{port}/kasa.html");
    }
});

// --- ZOMBÝ ENGELLEYÝCÝ (LOGLU VERSÝYON) ---
_ = Task.Run(async () =>
{
    LogYaz("[SÝSTEM] Uygulama Baþlatýldý.");

    // Açýlýþ toleransý
    await Task.Delay(30000);

    while (true)
    {
        double gecenSure = (DateTime.Now - AppState.LastHeartbeat).TotalSeconds;

        // Tarayýcý uyku moduna geçerse sinyal gecikebilir. 
        // Bu yüzden süreyi 180 saniye (3 dakika) yapalým.
        if (gecenSure > 180)
        {
            LogYaz($"[OTOMATÝK KAPATMA] {gecenSure} saniyedir sinyal yok. Sistem kapatýlýyor.");
            Environment.Exit(0);
        }

        await Task.Delay(10000); // 10 saniyede bir kontrol et
    }
});

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        // Migrate() komutu: Veritabaný yoksa oluþturur, varsa eksik tablolarý ekler.
        context.Database.Migrate();
        Console.WriteLine("\n[SÝSTEM] Veritabaný kontrol edildi ve güncellendi.\n");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[HATA] Veritabaný oluþturulurken sorun çýktý: {ex.Message}\n");
    }
}

app.Run();
// --- LOGLAMA YARDIMCISI ---
// Konsol olmadýðý için her þeyi dosyaya yazacaðýz.
void LogYaz(string mesaj)
{
    try
    {
        string dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sistem_loglari.txt");
        string logSatiri = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} -> {mesaj}{Environment.NewLine}";
        File.AppendAllText(dosyaYolu, logSatiri);
    }
    catch { /* Log yazarken hata olursa yapacak bir þey yok */ }
}
public static class AppState
{
    public static DateTime LastHeartbeat = DateTime.Now.AddSeconds(10);
}



