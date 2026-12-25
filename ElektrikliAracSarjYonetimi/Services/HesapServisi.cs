using System.Security.Claims;
using ElektrikliAracSarjYonetimi.Data;
using ElektrikliAracSarjYonetimi.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ElektrikliAracSarjYonetimi.Services;

public class HesapServisi
{
    private readonly SarjYonetimDbContext _db;
    private readonly IConfiguration _ayarlar;
    private readonly PasswordHasher<Kullanici> _sifreleyici = new();

    public HesapServisi(SarjYonetimDbContext db, IConfiguration ayarlar)
    {
        _db = db;
        _ayarlar = ayarlar;
    }

    public async Task<(Kullanici? Kullanici, string Mesaj)> KayitOlAsync(
        string ad, string soyad, string telefon, string eposta, string sifre, CancellationToken ct = default)
    {
        try
        {
            await DbSeeder.InitializeAsync(_db, ct);
            eposta = eposta.Trim().ToLowerInvariant();

            if (await _db.Kullanicilar.AnyAsync(k => k.KullaniciEposta == eposta, ct))
                return (null, "Bu e-posta ile kayıtlı bir hesap zaten var.");

            var kullanici = new Kullanici
            {
                KullaniciAdi = ad.Trim(),
                KullaniciSoyadi = soyad.Trim(),
                KullaniciTelefon = telefon.Trim(),
                KullaniciEposta = eposta
            };
            // Şifrenin kendisi değil, özeti (hash) saklanır.
            kullanici.ParolaHash = _sifreleyici.HashPassword(kullanici, sifre);
            kullanici.KayitSurecleri.Add(new KullaniciKaydi { OnayDurumu = "Onaylandı" });

            // Kullanicilar ve KullaniciKayitlari tek transaction içinde kaydedilir.
            _db.Kullanicilar.Add(kullanici);
            await _db.SaveChangesAsync(ct);
            return (kullanici, "Hesabınız oluşturuldu.");
        }
        catch (Exception)
        {
            return (null, "Hesap oluşturulamadı. Lütfen biraz sonra tekrar deneyin.");
        }
    }

    public async Task<(Kullanici? Kullanici, string Mesaj)> GirisYapAsync(
        string eposta, string sifre, CancellationToken ct = default)
    {
        try
        {
            await DbSeeder.InitializeAsync(_db, ct);
            eposta = eposta.Trim().ToLowerInvariant();

            var kullanici = await _db.Kullanicilar
                .AsNoTracking()
                .FirstOrDefaultAsync(k => k.KullaniciEposta == eposta, ct);

            if (kullanici is null || !SifreDogruMu(kullanici, sifre))
                return (null, "E-posta veya şifre hatalı.");

            return (kullanici, "Giriş yapıldı.");
        }
        catch (Exception)
        {
            return (null, "Şu anda giriş yapılamıyor. Veritabanı bağlantısını kontrol edin.");
        }
    }

    public ClaimsPrincipal KimlikOlustur(Kullanici kullanici)
    {
        var bilgiler = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, kullanici.KullaniciID.ToString()),
            new(ClaimTypes.Name, $"{kullanici.KullaniciAdi} {kullanici.KullaniciSoyadi}")
        };

        // appsettings.json içindeki e-posta yöneticidir.
        if (string.Equals(kullanici.KullaniciEposta, _ayarlar["Yonetici:Eposta"], StringComparison.OrdinalIgnoreCase))
            bilgiler.Add(new Claim(ClaimTypes.Role, "Yonetici"));

        return new ClaimsPrincipal(new ClaimsIdentity(bilgiler, CookieAuthenticationDefaults.AuthenticationScheme));
    }

    private bool SifreDogruMu(Kullanici kullanici, string sifre)
    {
        if (string.IsNullOrEmpty(kullanici.ParolaHash))
            return false;

        try
        {
            return _sifreleyici.VerifyHashedPassword(kullanici, kullanici.ParolaHash, sifre)
                != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            // Örnek verideki uydurma şifre özetleri buraya düşer.
            return false;
        }
    }
}