using System.Text.Json;
using ElektrikliAracSarjYonetimi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ElektrikliAracSarjYonetimi.Pages;

public class IstasyonlarModel : PageModel
{
    private const string TepkiCookieAdi = "yim_yorum_tepkileri";
    private readonly SarjVeriServisi _servis;

    public IstasyonlarModel(SarjVeriServisi servis)
    {
        _servis = servis;
    }

    public SistemVeriOzeti Veri { get; private set; } = new();
    public IReadOnlyDictionary<int, bool> YorumTepkileri { get; private set; } = new Dictionary<int, bool>();

    [BindProperty(SupportsGet = true)]
    public string? Il { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ElektrikTuru { get; set; }

    [BindProperty]
    public int MakineID { get; set; }

    [BindProperty]
    public DateTime BaslangicTarihi { get; set; } = DateTime.Now.AddHours(1);

    [BindProperty]
    public DateTime BitisTarihi { get; set; } = DateTime.Now.AddHours(2);

    [BindProperty]
    public byte? Puan { get; set; }

    [BindProperty]
    public string? YorumMetni { get; set; }

    [BindProperty]
    public string? AdSoyad { get; set; }

    [BindProperty]
    public int YorumID { get; set; }

    [BindProperty]
    public bool BegeniMi { get; set; }

    public string? SonucMesaji { get; private set; }
    public bool SonucBasarili { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        Veri = await _servis.GetOverviewAsync(ct);
        YorumTepkileri = LoadReactionsFromCookie();

        if (TempData["SonucMesaji"] is string msg)
        {
            SonucMesaji = msg;
            SonucBasarili = TempData["SonucBasarili"] as bool? ?? true;
        }
    }

    public async Task<IActionResult> OnPostRezerveEtAsync(CancellationToken ct)
    {
        var (ok, msg) = await _servis.CreateReservationAsync(MakineID, BaslangicTarihi, BitisTarihi, ct);
        TempData["SonucBasarili"] = ok;
        TempData["SonucMesaji"] = msg;
        return RedirectToPage(new { Il, ElektrikTuru });
    }

    public async Task<IActionResult> OnPostYorumEkleAsync(CancellationToken ct)
    {
        var (ok, msg) = await _servis.AddCommentAndRatingAsync(MakineID, Puan, YorumMetni, AdSoyad, ct);
        TempData["SonucBasarili"] = ok;
        TempData["SonucMesaji"] = msg;
        return RedirectToPage(new { Il, ElektrikTuru });
    }

    public async Task<IActionResult> OnPostYorumTepkiAsync(CancellationToken ct)
    {
        var tepkiler = LoadReactionsFromCookie();
        bool? mevcutTepki = tepkiler.TryGetValue(YorumID, out var aktifBegeni) ? aktifBegeni : null;

        var (ok, msg, yeniTepki) = await _servis.ReactToCommentAsync(YorumID, BegeniMi, mevcutTepki, ct);
        if (ok)
        {
            if (yeniTepki.HasValue)
                tepkiler[YorumID] = yeniTepki.Value;
            else
                tepkiler.Remove(YorumID);

            SaveReactionsToCookie(tepkiler);
        }

        TempData["SonucBasarili"] = ok;
        TempData["SonucMesaji"] = msg;
        return RedirectToPage(new { Il, ElektrikTuru });
    }

    private Dictionary<int, bool> LoadReactionsFromCookie()
    {
        if (!Request.Cookies.TryGetValue(TepkiCookieAdi, out var raw) || string.IsNullOrWhiteSpace(raw))
            return new Dictionary<int, bool>();

        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, bool>>(raw) ?? new Dictionary<int, bool>();
        }
        catch
        {
            return new Dictionary<int, bool>();
        }
    }

    private void SaveReactionsToCookie(Dictionary<int, bool> reactions)
    {
        var json = JsonSerializer.Serialize(reactions);
        Response.Cookies.Append(TepkiCookieAdi, json, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(30)
        });
    }
}
