using System.ComponentModel.DataAnnotations;
using ElektrikliAracSarjYonetimi.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ElektrikliAracSarjYonetimi.Pages;

public class GirisModel : PageModel
{
    private readonly HesapServisi _hesap;

    public GirisModel(HesapServisi hesap)
    {
        _hesap = hesap;
    }

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    [BindProperty, Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta yazın.")]
    public string Eposta { get; set; } = string.Empty;

    [BindProperty, Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre yazın.")]
    public string Sifre { get; set; } = string.Empty;

    // Giriş yapmış ama yönetici olmayan biri Yönetim sayfasını açarsa buraya gelir.
    public bool YetkiYok => User.Identity?.IsAuthenticated == true && !string.IsNullOrEmpty(ReturnUrl);

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return Page();

        var (kullanici, mesaj) = await _hesap.GirisYapAsync(Eposta, Sifre, ct);
        if (kullanici is null)
        {
            ModelState.AddModelError(string.Empty, mesaj);
            return Page();
        }

        await HttpContext.SignInAsync(_hesap.KimlikOlustur(kullanici));
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl! : "/");
    }

    public async Task<IActionResult> OnPostCikisAsync()
    {
        await HttpContext.SignOutAsync();
        return RedirectToPage("/Index");
    }
}