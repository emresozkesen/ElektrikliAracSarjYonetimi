using ElektrikliAracSarjYonetimi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ElektrikliAracSarjYonetimi.Pages;

public class DestekModel : PageModel
{
    private readonly SarjVeriServisi _servis;

    public DestekModel(SarjVeriServisi servis)
    {
        _servis = servis;
    }

    public SistemVeriOzeti Veri { get; private set; } = new();

    [BindProperty]
    public string TalepTuru { get; set; } = "destek";

    [BindProperty]
    public string MesajMetni { get; set; } = string.Empty;

    public string? SonucMesaji { get; private set; }
    public bool SonucBasarili { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        Veri = await _servis.GetOverviewAsync(ct);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        var (ok, msg) = await _servis.CreateSupportOrFeedbackAsync(TalepTuru, MesajMetni, ct);
        SonucBasarili = ok;
        SonucMesaji = msg;
        if (ok)
        {
            ModelState.Clear();
            MesajMetni = string.Empty;
        }
        Veri = await _servis.GetOverviewAsync(ct);
        return Page();
    }
}
