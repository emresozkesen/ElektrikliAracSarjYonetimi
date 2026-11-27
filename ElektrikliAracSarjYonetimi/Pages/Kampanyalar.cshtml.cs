using ElektrikliAracSarjYonetimi.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ElektrikliAracSarjYonetimi.Pages;

public class KampanyalarModel : PageModel
{
    private readonly SarjVeriServisi _servis;

    public KampanyalarModel(SarjVeriServisi servis)
    {
        _servis = servis;
    }

    public SistemVeriOzeti Veri { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken ct)
    {
        Veri = await _servis.GetOverviewAsync(ct);
    }
}
