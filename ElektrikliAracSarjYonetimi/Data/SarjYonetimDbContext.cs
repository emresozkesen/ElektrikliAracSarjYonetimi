using ElektrikliAracSarjYonetimi.Models;
using Microsoft.EntityFrameworkCore;

namespace ElektrikliAracSarjYonetimi.Data;

/// <summary>
/// MSSQL üzerinde Elektrikli Araç Şarj İstasyonu ve Enerji Yönetim Sisteminin
/// 30 tablosunu yöneten Entity Framework Core DbContext sınıfı.
/// </summary>
public class SarjYonetimDbContext : DbContext
{
    public SarjYonetimDbContext(DbContextOptions<SarjYonetimDbContext> options)
        : base(options)
    {
    }

    // 1. İstasyon ve Makine Tabloları
    public DbSet<Istasyon> Istasyonlar => Set<Istasyon>();
    public DbSet<SarjMakinesi> SarjMakineleri => Set<SarjMakinesi>();
    public DbSet<SarjMakinesiYorumu> SarjMakinesiYorumlari => Set<SarjMakinesiYorumu>();
    public DbSet<SarjMakinesiPuanlamasi> SarjMakinesiPuanlamalari => Set<SarjMakinesiPuanlamasi>();
    public DbSet<IstasyonMap> IstasyonMap => Set<IstasyonMap>();
    public DbSet<IstasyonKonumu> IstasyonKonumlari => Set<IstasyonKonumu>();

    // 2. Ürün ve Kampanya Tabloları
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<UrunMedia> UrunMedia => Set<UrunMedia>();
    public DbSet<UrunFiyati> UrunFiyatlari => Set<UrunFiyati>();
    public DbSet<SarjTipi> SarjTipleri => Set<SarjTipi>();
    public DbSet<Kampanya> Kampanyalar => Set<Kampanya>();
    public DbSet<KampanyaDetayi> KampanyaDetaylari => Set<KampanyaDetayi>();

    // 3. Kullanıcı ve Araç Tabloları
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<KullaniciKaydi> KullaniciKayitlari => Set<KullaniciKaydi>();
    public DbSet<Arac> Araclar => Set<Arac>();
    public DbSet<AracSarjTakip> AracSarjTakip => Set<AracSarjTakip>();
    public DbSet<FavoriIstasyon> FavoriIstasyonlar => Set<FavoriIstasyon>();

    // 4. Şarj, Enerji ve Finans Tabloları
    public DbSet<SarjIslemi> SarjIslemleri => Set<SarjIslemi>();
    public DbSet<EnerjiTuketimi> EnerjiTuketimi => Set<EnerjiTuketimi>();
    public DbSet<EnerjiTarifesi> EnerjiTarifeleri => Set<EnerjiTarifesi>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();
    public DbSet<OdemeDetayi> OdemeDetaylari => Set<OdemeDetayi>();
    public DbSet<OdemeYontemi> OdemeYontemleri => Set<OdemeYontemi>();
    public DbSet<Fatura> Faturalar => Set<Fatura>();
    public DbSet<SarjRezervasyonu> SarjRezervasyonlari => Set<SarjRezervasyonu>();

    // 5. Bakım ve Web Sitesi Tabloları
    public DbSet<BakimKaydi> BakimKayitlari => Set<BakimKaydi>();
    public DbSet<MusteriHizmeti> MusteriHizmetleri => Set<MusteriHizmeti>();
    public DbSet<SikcaSorulanSoru> SikcaSorulanSorular => Set<SikcaSorulanSoru>();
    public DbSet<SikayetOneri> SikayetOneriler => Set<SikayetOneri>();
    public DbSet<Duyuru> Duyurular => Set<Duyuru>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Bileşik Birincil Anahtar: FavoriIstasyonlar (KullaniciID, IstasyonID)
        modelBuilder.Entity<FavoriIstasyon>(entity =>
        {
            entity.HasKey(e => new { e.KullaniciID, e.IstasyonID });

            entity.HasOne(e => e.Kullanici)
                .WithMany(k => k.FavoriIstasyonlar)
                .HasForeignKey(e => e.KullaniciID)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Istasyon)
                .WithMany(i => i.Favorileyenler)
                .HasForeignKey(e => e.IstasyonID)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Istasyonlar & IstasyonMap
        modelBuilder.Entity<Istasyon>(entity =>
        {
            entity.HasOne(i => i.Konum)
                .WithMany(k => k.Istasyonlar)
                .HasForeignKey(i => i.IstasyonKonumID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.Harita)
                .WithOne(m => m.Istasyon)
                .HasForeignKey<IstasyonMap>(m => m.IstasyonID)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // SarjMakineleri
        modelBuilder.Entity<SarjMakinesi>(entity =>
        {
            entity.HasIndex(m => m.MakineKodu).IsUnique();
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_SarjMakineleri_Durum",
                "MakineDurumu IN (N'Boş', N'Dolu', N'Şarj Ediyor', N'Arızalı', N'Bakımda')"));

            entity.HasOne(m => m.Istasyon)
                .WithMany(i => i.Makineler)
                .HasForeignKey(m => m.IstasyonID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Urun)
                .WithMany(u => u.Makineler)
                .HasForeignKey(m => m.UrunID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // SarjMakinesiYorumlari
        modelBuilder.Entity<SarjMakinesiYorumu>(entity =>
        {
            entity.HasOne(y => y.Makine)
                .WithMany(m => m.Yorumlar)
                .HasForeignKey(y => y.MakineID)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(y => y.Kullanici)
                .WithMany(k => k.Yorumlar)
                .HasForeignKey(y => y.KullaniciID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // SarjMakinesiPuanlamalari: Aynı kullanıcı ve makine için tek puan kuralı
        modelBuilder.Entity<SarjMakinesiPuanlamasi>(entity =>
        {
            entity.HasIndex(p => new { p.KullaniciID, p.MakineID }).IsUnique();
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_SarjMakinesiPuanlamalari_Puan",
                "Puan BETWEEN 1 AND 5"));

            entity.HasOne(p => p.Makine)
                .WithMany(m => m.Puanlamalar)
                .HasForeignKey(p => p.MakineID)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.Kullanici)
                .WithMany(k => k.Puanlamalar)
                .HasForeignKey(p => p.KullaniciID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Urunler
        modelBuilder.Entity<Urun>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Urunler_ElektrikTuru",
                "ElektrikTuru IN (N'AC', N'DC')"));

            entity.HasOne(u => u.SarjTipi)
                .WithMany(s => s.Urunler)
                .HasForeignKey(u => u.SarjTipiID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Kullanicilar & Araclar
        modelBuilder.Entity<Kullanici>()
            .HasIndex(k => k.KullaniciEposta)
            .IsUnique();

        modelBuilder.Entity<Arac>()
            .HasIndex(a => a.Plaka)
            .IsUnique();

        // SarjIslemleri (MSSQL çoklu cascade yolu hatasını önlemek için Restrict)
        modelBuilder.Entity<SarjIslemi>(entity =>
        {
            entity.HasOne(s => s.Kullanici)
                .WithMany(k => k.SarjIslemleri)
                .HasForeignKey(s => s.KullaniciID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Arac)
                .WithMany(a => a.SarjIslemleri)
                .HasForeignKey(s => s.AracID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Makine)
                .WithMany(m => m.SarjIslemleri)
                .HasForeignKey(s => s.MakineID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // AracSarjTakip
        modelBuilder.Entity<AracSarjTakip>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_AracSarjTakip_Yuzde",
                "AnlikSarjYuzdesi BETWEEN 0 AND 100"));
        });

        // Odemeler
        modelBuilder.Entity<Odeme>(entity =>
        {
            entity.ToTable(t => t.HasTrigger("trg_Odemeler_Islem"));
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Odemeler_Durum",
                "OdemeDurumu IN (N'Başarılı', N'Bekliyor', N'Başarısız', N'İade Edildi')"));

            entity.HasOne(o => o.SarjIslemi)
                .WithMany(s => s.Odemeler)
                .HasForeignKey(o => o.SarjIslemiID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.OdemeYontemi)
                .WithMany(y => y.Odemeler)
                .HasForeignKey(o => o.OdemeYontemiID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Fatura>().ToTable
        (t => t.HasTrigger("trg_Faturalar_Islem"));

        // Faturalar
        modelBuilder.Entity<Fatura>()
            .HasOne(f => f.SarjIslemi)
            .WithMany(s => s.Faturalar)
            .HasForeignKey(f => f.SarjIslemiID)
            .OnDelete(DeleteBehavior.Restrict);

        // SarjRezervasyonlari
        modelBuilder.Entity<SarjRezervasyonu>(entity =>
        {
            entity.ToTable(t =>
            {
                t.HasTrigger("TR_SarjRezervasyonlari_CakismaEngelle");
                t.HasCheckConstraint("CK_SarjRezervasyonlari_Tarih", "BitisTarihi > BaslangicTarihi");
                t.HasCheckConstraint("CK_SarjRezervasyonlari_Durum", "RezervasyonDurumu IN (N'Aktif', N'Tamamlandı', N'İptal Edildi')");
            });

            entity.HasOne(r => r.Kullanici)
                .WithMany(k => k.Rezervasyonlar)
                .HasForeignKey(r => r.KullaniciID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Makine)
                .WithMany(m => m.Rezervasyonlar)
                .HasForeignKey(r => r.MakineID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // MusteriHizmetleri
        modelBuilder.Entity<MusteriHizmeti>()
            .HasIndex(d => d.DestekNo)
            .IsUnique();
    }
}
