using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElektrikliAracSarjYonetimi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Duyurular",
                columns: table => new
                {
                    DuyuruID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DuyuruBaslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DuyuruMetni = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    YayinTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    YayinDurumu = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duyurular", x => x.DuyuruID);
                });

            migrationBuilder.CreateTable(
                name: "EnerjiTarifeleri",
                columns: table => new
                {
                    TarifeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TarifeAdi = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    BirimFiyatKWh = table.Column<decimal>(type: "decimal(10,4)", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnerjiTarifeleri", x => x.TarifeID);
                });

            migrationBuilder.CreateTable(
                name: "IstasyonKonumlari",
                columns: table => new
                {
                    KonumID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Il = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Ilce = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Enlem = table.Column<decimal>(type: "decimal(9,6)", nullable: false),
                    Boylam = table.Column<decimal>(type: "decimal(9,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IstasyonKonumlari", x => x.KonumID);
                });

            migrationBuilder.CreateTable(
                name: "Kampanyalar",
                columns: table => new
                {
                    KampanyaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KampanyaBaslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    KampanyaBaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KampanyaBitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KampanyaDurumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kampanyalar", x => x.KampanyaID);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    KullaniciID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    KullaniciSoyadi = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    KullaniciTelefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    KullaniciEposta = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ParolaHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.KullaniciID);
                });

            migrationBuilder.CreateTable(
                name: "OdemeYontemleri",
                columns: table => new
                {
                    OdemeYontemiID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OdemeYontemiAdi = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OdemeYontemleri", x => x.OdemeYontemiID);
                });

            migrationBuilder.CreateTable(
                name: "SarjTipleri",
                columns: table => new
                {
                    SarjTipiID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SarjTipiAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SarjTipleri", x => x.SarjTipiID);
                });

            migrationBuilder.CreateTable(
                name: "SikcaSorulanSorular",
                columns: table => new
                {
                    SoruID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoruMetni = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    CevapMetni = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    YayinDurumu = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SikcaSorulanSorular", x => x.SoruID);
                });

            migrationBuilder.CreateTable(
                name: "Istasyonlar",
                columns: table => new
                {
                    IstasyonID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IstasyonAdi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IstasyonDurumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IstasyonKonumID = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Istasyonlar", x => x.IstasyonID);
                    table.ForeignKey(
                        name: "FK_Istasyonlar_IstasyonKonumlari_IstasyonKonumID",
                        column: x => x.IstasyonKonumID,
                        principalTable: "IstasyonKonumlari",
                        principalColumn: "KonumID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KampanyaDetaylari",
                columns: table => new
                {
                    KampanyaDetayID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KampanyaID = table.Column<int>(type: "int", nullable: false),
                    KampanyaMetni = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    IndirimKuponKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IndirimOrani = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KampanyaDetaylari", x => x.KampanyaDetayID);
                    table.ForeignKey(
                        name: "FK_KampanyaDetaylari_Kampanyalar_KampanyaID",
                        column: x => x.KampanyaID,
                        principalTable: "Kampanyalar",
                        principalColumn: "KampanyaID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Araclar",
                columns: table => new
                {
                    AracID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciID = table.Column<int>(type: "int", nullable: false),
                    AracModel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AracMarkasi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Plaka = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Araclar", x => x.AracID);
                    table.ForeignKey(
                        name: "FK_Araclar_Kullanicilar_KullaniciID",
                        column: x => x.KullaniciID,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KullaniciKayitlari",
                columns: table => new
                {
                    KullaniciKayitID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciID = table.Column<int>(type: "int", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OnayDurumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KullaniciKayitlari", x => x.KullaniciKayitID);
                    table.ForeignKey(
                        name: "FK_KullaniciKayitlari_Kullanicilar_KullaniciID",
                        column: x => x.KullaniciID,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusteriHizmetleri",
                columns: table => new
                {
                    DestekID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciID = table.Column<int>(type: "int", nullable: false),
                    DestekNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DestekMetni = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DestekDurumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusteriHizmetleri", x => x.DestekID);
                    table.ForeignKey(
                        name: "FK_MusteriHizmetleri_Kullanicilar_KullaniciID",
                        column: x => x.KullaniciID,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SikayetOneriler",
                columns: table => new
                {
                    SikayetOneriID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciID = table.Column<int>(type: "int", nullable: false),
                    MesajMetni = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SikayetOneriler", x => x.SikayetOneriID);
                    table.ForeignKey(
                        name: "FK_SikayetOneriler_Kullanicilar_KullaniciID",
                        column: x => x.KullaniciID,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Urunler",
                columns: table => new
                {
                    UrunID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunAdi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SarjTipiID = table.Column<int>(type: "int", nullable: false),
                    ElektrikTuru = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    UrunAciklama = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urunler", x => x.UrunID);
                    table.CheckConstraint("CK_Urunler_ElektrikTuru", "ElektrikTuru IN (N'AC', N'DC')");
                    table.ForeignKey(
                        name: "FK_Urunler_SarjTipleri_SarjTipiID",
                        column: x => x.SarjTipiID,
                        principalTable: "SarjTipleri",
                        principalColumn: "SarjTipiID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FavoriIstasyonlar",
                columns: table => new
                {
                    KullaniciID = table.Column<int>(type: "int", nullable: false),
                    IstasyonID = table.Column<int>(type: "int", nullable: false),
                    FavoriyeEklemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriIstasyonlar", x => new { x.KullaniciID, x.IstasyonID });
                    table.ForeignKey(
                        name: "FK_FavoriIstasyonlar_Istasyonlar_IstasyonID",
                        column: x => x.IstasyonID,
                        principalTable: "Istasyonlar",
                        principalColumn: "IstasyonID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FavoriIstasyonlar_Kullanicilar_KullaniciID",
                        column: x => x.KullaniciID,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IstasyonMap",
                columns: table => new
                {
                    MapID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IstasyonID = table.Column<int>(type: "int", nullable: false),
                    MapLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IstasyonMap", x => x.MapID);
                    table.ForeignKey(
                        name: "FK_IstasyonMap_Istasyonlar_IstasyonID",
                        column: x => x.IstasyonID,
                        principalTable: "Istasyonlar",
                        principalColumn: "IstasyonID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SarjMakineleri",
                columns: table => new
                {
                    MakineID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IstasyonID = table.Column<int>(type: "int", nullable: false),
                    UrunID = table.Column<int>(type: "int", nullable: false),
                    MakineKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MakineDurumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SarjMakineleri", x => x.MakineID);
                    table.CheckConstraint("CK_SarjMakineleri_Durum", "MakineDurumu IN (N'Boş', N'Dolu', N'Şarj Ediyor', N'Arızalı', N'Bakımda')");
                    table.ForeignKey(
                        name: "FK_SarjMakineleri_Istasyonlar_IstasyonID",
                        column: x => x.IstasyonID,
                        principalTable: "Istasyonlar",
                        principalColumn: "IstasyonID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SarjMakineleri_Urunler_UrunID",
                        column: x => x.UrunID,
                        principalTable: "Urunler",
                        principalColumn: "UrunID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UrunFiyatlari",
                columns: table => new
                {
                    UrunFiyatID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunID = table.Column<int>(type: "int", nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrunFiyatlari", x => x.UrunFiyatID);
                    table.ForeignKey(
                        name: "FK_UrunFiyatlari_Urunler_UrunID",
                        column: x => x.UrunID,
                        principalTable: "Urunler",
                        principalColumn: "UrunID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UrunMedia",
                columns: table => new
                {
                    UrunMediaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunID = table.Column<int>(type: "int", nullable: false),
                    MediaLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MediaTuru = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrunMedia", x => x.UrunMediaID);
                    table.ForeignKey(
                        name: "FK_UrunMedia_Urunler_UrunID",
                        column: x => x.UrunID,
                        principalTable: "Urunler",
                        principalColumn: "UrunID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BakimKayitlari",
                columns: table => new
                {
                    BakimID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MakineID = table.Column<int>(type: "int", nullable: false),
                    BakimTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BakimAciklamasi = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    BakimSonucu = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakimKayitlari", x => x.BakimID);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_SarjMakineleri_MakineID",
                        column: x => x.MakineID,
                        principalTable: "SarjMakineleri",
                        principalColumn: "MakineID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EnerjiTuketimi",
                columns: table => new
                {
                    EnerjiTuketimiID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MakineID = table.Column<int>(type: "int", nullable: false),
                    OlcumTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TuketilenEnerjiKWh = table.Column<decimal>(type: "decimal(12,3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnerjiTuketimi", x => x.EnerjiTuketimiID);
                    table.ForeignKey(
                        name: "FK_EnerjiTuketimi_SarjMakineleri_MakineID",
                        column: x => x.MakineID,
                        principalTable: "SarjMakineleri",
                        principalColumn: "MakineID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SarjIslemleri",
                columns: table => new
                {
                    SarjIslemiID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciID = table.Column<int>(type: "int", nullable: false),
                    AracID = table.Column<int>(type: "int", nullable: false),
                    MakineID = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TuketilenEnerjiKWh = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    IslemDurumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SarjIslemleri", x => x.SarjIslemiID);
                    table.ForeignKey(
                        name: "FK_SarjIslemleri_Araclar_AracID",
                        column: x => x.AracID,
                        principalTable: "Araclar",
                        principalColumn: "AracID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SarjIslemleri_Kullanicilar_KullaniciID",
                        column: x => x.KullaniciID,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SarjIslemleri_SarjMakineleri_MakineID",
                        column: x => x.MakineID,
                        principalTable: "SarjMakineleri",
                        principalColumn: "MakineID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SarjMakinesiPuanlamalari",
                columns: table => new
                {
                    PuanID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MakineID = table.Column<int>(type: "int", nullable: false),
                    KullaniciID = table.Column<int>(type: "int", nullable: false),
                    Puan = table.Column<byte>(type: "tinyint", nullable: false),
                    PuanTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SarjMakinesiPuanlamalari", x => x.PuanID);
                    table.CheckConstraint("CK_SarjMakinesiPuanlamalari_Puan", "Puan BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_SarjMakinesiPuanlamalari_Kullanicilar_KullaniciID",
                        column: x => x.KullaniciID,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SarjMakinesiPuanlamalari_SarjMakineleri_MakineID",
                        column: x => x.MakineID,
                        principalTable: "SarjMakineleri",
                        principalColumn: "MakineID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SarjMakinesiYorumlari",
                columns: table => new
                {
                    YorumID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MakineID = table.Column<int>(type: "int", nullable: false),
                    KullaniciID = table.Column<int>(type: "int", nullable: false),
                    YorumMetni = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    YorumTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BegeniSayisi = table.Column<int>(type: "int", nullable: false),
                    BegenmemeSayisi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SarjMakinesiYorumlari", x => x.YorumID);
                    table.ForeignKey(
                        name: "FK_SarjMakinesiYorumlari_Kullanicilar_KullaniciID",
                        column: x => x.KullaniciID,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SarjMakinesiYorumlari_SarjMakineleri_MakineID",
                        column: x => x.MakineID,
                        principalTable: "SarjMakineleri",
                        principalColumn: "MakineID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SarjRezervasyonlari",
                columns: table => new
                {
                    RezervasyonID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciID = table.Column<int>(type: "int", nullable: false),
                    MakineID = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RezervasyonDurumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SarjRezervasyonlari", x => x.RezervasyonID);
                    table.CheckConstraint("CK_SarjRezervasyonlari_Durum", "RezervasyonDurumu IN (N'Aktif', N'Tamamlandı', N'İptal Edildi')");
                    table.CheckConstraint("CK_SarjRezervasyonlari_Tarih", "BitisTarihi > BaslangicTarihi");
                    table.ForeignKey(
                        name: "FK_SarjRezervasyonlari_Kullanicilar_KullaniciID",
                        column: x => x.KullaniciID,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SarjRezervasyonlari_SarjMakineleri_MakineID",
                        column: x => x.MakineID,
                        principalTable: "SarjMakineleri",
                        principalColumn: "MakineID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AracSarjTakip",
                columns: table => new
                {
                    TakipID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SarjIslemiID = table.Column<int>(type: "int", nullable: false),
                    AnlikSarjYuzdesi = table.Column<byte>(type: "tinyint", nullable: false),
                    TahminiTamamlanmaSuresi = table.Column<int>(type: "int", nullable: false),
                    OlcumTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AracSarjTakip", x => x.TakipID);
                    table.CheckConstraint("CK_AracSarjTakip_Yuzde", "AnlikSarjYuzdesi BETWEEN 0 AND 100");
                    table.ForeignKey(
                        name: "FK_AracSarjTakip_SarjIslemleri_SarjIslemiID",
                        column: x => x.SarjIslemiID,
                        principalTable: "SarjIslemleri",
                        principalColumn: "SarjIslemiID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Faturalar",
                columns: table => new
                {
                    FaturaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SarjIslemiID = table.Column<int>(type: "int", nullable: false),
                    FaturaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KullanimSuresi = table.Column<int>(type: "int", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faturalar", x => x.FaturaID);
                    table.ForeignKey(
                        name: "FK_Faturalar_SarjIslemleri_SarjIslemiID",
                        column: x => x.SarjIslemiID,
                        principalTable: "SarjIslemleri",
                        principalColumn: "SarjIslemiID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Odemeler",
                columns: table => new
                {
                    OdemeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SarjIslemiID = table.Column<int>(type: "int", nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OdemeDurumu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    OdemeYontemiID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odemeler", x => x.OdemeID);
                    table.CheckConstraint("CK_Odemeler_Durum", "OdemeDurumu IN (N'Başarılı', N'Bekliyor', N'Başarısız', N'İade Edildi')");
                    table.ForeignKey(
                        name: "FK_Odemeler_OdemeYontemleri_OdemeYontemiID",
                        column: x => x.OdemeYontemiID,
                        principalTable: "OdemeYontemleri",
                        principalColumn: "OdemeYontemiID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Odemeler_SarjIslemleri_SarjIslemiID",
                        column: x => x.SarjIslemiID,
                        principalTable: "SarjIslemleri",
                        principalColumn: "SarjIslemiID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OdemeDetaylari",
                columns: table => new
                {
                    OdemeDetayID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OdemeID = table.Column<int>(type: "int", nullable: false),
                    OdemeSaglayiciReferansi = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    KartMarkasi = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    MaskelenmisKartNumarasi = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OdemeDetaylari", x => x.OdemeDetayID);
                    table.ForeignKey(
                        name: "FK_OdemeDetaylari_Odemeler_OdemeID",
                        column: x => x.OdemeID,
                        principalTable: "Odemeler",
                        principalColumn: "OdemeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_KullaniciID",
                table: "Araclar",
                column: "KullaniciID");

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_Plaka",
                table: "Araclar",
                column: "Plaka",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AracSarjTakip_SarjIslemiID",
                table: "AracSarjTakip",
                column: "SarjIslemiID");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_MakineID",
                table: "BakimKayitlari",
                column: "MakineID");

            migrationBuilder.CreateIndex(
                name: "IX_EnerjiTuketimi_MakineID",
                table: "EnerjiTuketimi",
                column: "MakineID");

            migrationBuilder.CreateIndex(
                name: "IX_Faturalar_SarjIslemiID",
                table: "Faturalar",
                column: "SarjIslemiID");

            migrationBuilder.CreateIndex(
                name: "IX_FavoriIstasyonlar_IstasyonID",
                table: "FavoriIstasyonlar",
                column: "IstasyonID");

            migrationBuilder.CreateIndex(
                name: "IX_Istasyonlar_IstasyonKonumID",
                table: "Istasyonlar",
                column: "IstasyonKonumID");

            migrationBuilder.CreateIndex(
                name: "IX_IstasyonMap_IstasyonID",
                table: "IstasyonMap",
                column: "IstasyonID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KampanyaDetaylari_KampanyaID",
                table: "KampanyaDetaylari",
                column: "KampanyaID");

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciKayitlari_KullaniciID",
                table: "KullaniciKayitlari",
                column: "KullaniciID");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_KullaniciEposta",
                table: "Kullanicilar",
                column: "KullaniciEposta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MusteriHizmetleri_DestekNo",
                table: "MusteriHizmetleri",
                column: "DestekNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MusteriHizmetleri_KullaniciID",
                table: "MusteriHizmetleri",
                column: "KullaniciID");

            migrationBuilder.CreateIndex(
                name: "IX_OdemeDetaylari_OdemeID",
                table: "OdemeDetaylari",
                column: "OdemeID");

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_OdemeYontemiID",
                table: "Odemeler",
                column: "OdemeYontemiID");

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_SarjIslemiID",
                table: "Odemeler",
                column: "SarjIslemiID");

            migrationBuilder.CreateIndex(
                name: "IX_SarjIslemleri_AracID",
                table: "SarjIslemleri",
                column: "AracID");

            migrationBuilder.CreateIndex(
                name: "IX_SarjIslemleri_KullaniciID",
                table: "SarjIslemleri",
                column: "KullaniciID");

            migrationBuilder.CreateIndex(
                name: "IX_SarjIslemleri_MakineID",
                table: "SarjIslemleri",
                column: "MakineID");

            migrationBuilder.CreateIndex(
                name: "IX_SarjMakineleri_IstasyonID",
                table: "SarjMakineleri",
                column: "IstasyonID");

            migrationBuilder.CreateIndex(
                name: "IX_SarjMakineleri_MakineKodu",
                table: "SarjMakineleri",
                column: "MakineKodu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SarjMakineleri_UrunID",
                table: "SarjMakineleri",
                column: "UrunID");

            migrationBuilder.CreateIndex(
                name: "IX_SarjMakinesiPuanlamalari_KullaniciID_MakineID",
                table: "SarjMakinesiPuanlamalari",
                columns: new[] { "KullaniciID", "MakineID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SarjMakinesiPuanlamalari_MakineID",
                table: "SarjMakinesiPuanlamalari",
                column: "MakineID");

            migrationBuilder.CreateIndex(
                name: "IX_SarjMakinesiYorumlari_KullaniciID",
                table: "SarjMakinesiYorumlari",
                column: "KullaniciID");

            migrationBuilder.CreateIndex(
                name: "IX_SarjMakinesiYorumlari_MakineID",
                table: "SarjMakinesiYorumlari",
                column: "MakineID");

            migrationBuilder.CreateIndex(
                name: "IX_SarjRezervasyonlari_KullaniciID",
                table: "SarjRezervasyonlari",
                column: "KullaniciID");

            migrationBuilder.CreateIndex(
                name: "IX_SarjRezervasyonlari_MakineID",
                table: "SarjRezervasyonlari",
                column: "MakineID");

            migrationBuilder.CreateIndex(
                name: "IX_SikayetOneriler_KullaniciID",
                table: "SikayetOneriler",
                column: "KullaniciID");

            migrationBuilder.CreateIndex(
                name: "IX_UrunFiyatlari_UrunID",
                table: "UrunFiyatlari",
                column: "UrunID");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_SarjTipiID",
                table: "Urunler",
                column: "SarjTipiID");

            migrationBuilder.CreateIndex(
                name: "IX_UrunMedia_UrunID",
                table: "UrunMedia",
                column: "UrunID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AracSarjTakip");

            migrationBuilder.DropTable(
                name: "BakimKayitlari");

            migrationBuilder.DropTable(
                name: "Duyurular");

            migrationBuilder.DropTable(
                name: "EnerjiTarifeleri");

            migrationBuilder.DropTable(
                name: "EnerjiTuketimi");

            migrationBuilder.DropTable(
                name: "Faturalar");

            migrationBuilder.DropTable(
                name: "FavoriIstasyonlar");

            migrationBuilder.DropTable(
                name: "IstasyonMap");

            migrationBuilder.DropTable(
                name: "KampanyaDetaylari");

            migrationBuilder.DropTable(
                name: "KullaniciKayitlari");

            migrationBuilder.DropTable(
                name: "MusteriHizmetleri");

            migrationBuilder.DropTable(
                name: "OdemeDetaylari");

            migrationBuilder.DropTable(
                name: "SarjMakinesiPuanlamalari");

            migrationBuilder.DropTable(
                name: "SarjMakinesiYorumlari");

            migrationBuilder.DropTable(
                name: "SarjRezervasyonlari");

            migrationBuilder.DropTable(
                name: "SikayetOneriler");

            migrationBuilder.DropTable(
                name: "SikcaSorulanSorular");

            migrationBuilder.DropTable(
                name: "UrunFiyatlari");

            migrationBuilder.DropTable(
                name: "UrunMedia");

            migrationBuilder.DropTable(
                name: "Kampanyalar");

            migrationBuilder.DropTable(
                name: "Odemeler");

            migrationBuilder.DropTable(
                name: "OdemeYontemleri");

            migrationBuilder.DropTable(
                name: "SarjIslemleri");

            migrationBuilder.DropTable(
                name: "Araclar");

            migrationBuilder.DropTable(
                name: "SarjMakineleri");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Istasyonlar");

            migrationBuilder.DropTable(
                name: "Urunler");

            migrationBuilder.DropTable(
                name: "IstasyonKonumlari");

            migrationBuilder.DropTable(
                name: "SarjTipleri");
        }
    }
}
