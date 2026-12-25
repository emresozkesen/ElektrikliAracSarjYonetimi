using System.ComponentModel.DataAnnotations;
using ElektrikliAracSarjYonetimi.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ElektrikliAracSarjYonetimi.Pages;

public class KayitModel : PageModel
{
    private readonly HesapServisi _hesap;

    public KayitModel(HesapServisi hesap)
    {
        _hesap = hesap;
    }

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Ad yazın.")]
    [StringLength(80, ErrorMessage = "Ad en fazla 80 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Soyad yazın.")]
    [StringLength(80, ErrorMessage = "Soyad en fazla 80 karakter olabilir.")]
    public string Soyad { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Telefon yazın.")]
    [RegularExpression(@"^0\d{10}$", ErrorMessage = "Telefon 0 ile başlayan 11 rakam olmalı.")]
    public string Telefon { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "E-posta yazın.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta yazın.")]
    [StringLength(150, ErrorMessage = "E-posta en fazla 150 karakter olabilir.")]
    public string Eposta { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Şifre yazın.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalı.")]
    public string Sifre { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Şifreyi tekrar yazın.")]
    [Compare(nameof(Sifre), ErrorMessage = "Şifreler aynı değil.")]
    public string SifreTekrar { get; set; } = string.Empty;

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return Page();

        var (kullanici, mesaj) = await _hesap.KayitOlAsync(Ad, Soyad, Telefon, Eposta, Sifre, ct);
        if (kullanici is null)
        {
            ModelState.AddModelError(string.Empty, mesaj);
            return Page();
        }

        await HttpContext.SignInAsync(_hesap.KimlikOlustur(kullanici));
        return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl! : "/");
    }
}