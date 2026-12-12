using ElektrikliAracSarjYonetimi.Data;
using ElektrikliAracSarjYonetimi.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var keysDir = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtectionKeys");
Directory.CreateDirectory(keysDir);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysDir));

builder.Services.AddRazorPages();

var resolvedConnection = DbSeeder.ResolveConnectionString(
    builder.Configuration.GetConnectionString("DefaultConnection"));

builder.Services.AddDbContext<SarjYonetimDbContext>(options =>
    options.UseSqlServer(resolvedConnection));

builder.Services.AddScoped<SarjVeriServisi>();

var app = builder.Build();

// Uygulama açılışında veritabanı yoksa otomatik oluştur ve örnek verileri yükle.
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<SarjYonetimDbContext>();
        await DbSeeder.InitializeAsync(db);
        Console.WriteLine($"[YIM DB] Hazir -> {db.Database.GetDbConnection().DataSource} / {db.Database.GetDbConnection().Database}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[YIM DB] SQL Server baglantisi kurulamadi (Demo modu): {ex.Message}");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
