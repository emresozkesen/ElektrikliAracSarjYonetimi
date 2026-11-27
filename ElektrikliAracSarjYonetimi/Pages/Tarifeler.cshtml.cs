using ElektrikliAracSarjYonetimi.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ElektrikliAracSarjYonetimi.Pages;

public class TarifelerModel : PageModel
{
    private readonly SarjVeriServisi _servis;

    public TarifelerModel(SarjVeriServisi servis)
    {
        _servis = servis;
    }

    public SistemVeriOzeti Veri { get; private set; } = new();

    public async Task OnGetAsync(CancellationToken ct)
    {
        Veri = await _servis.GetOverviewAsync(ct);
    }
}
