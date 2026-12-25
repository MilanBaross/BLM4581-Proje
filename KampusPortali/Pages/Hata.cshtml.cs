using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KampusPortali.Pages
{
    // 404, 500 gibi durumlarda gösterilen ortak hata sayfası.
    // Program.cs'de UseStatusCodePagesWithReExecute ve UseExceptionHandler buraya yönlendirir.
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    public class HataModel : PageModel
    {
        public int Kod { get; private set; }

        public string Baslik { get; private set; } = string.Empty;

        public string Aciklama { get; private set; } = string.Empty;

        public string Ikon { get; private set; } = string.Empty;

        public string? IstekNo { get; private set; }

        public void OnGet(int? kod) => Doldur(kod);

        // Form gönderirken hata olursa da aynı sayfa açılır.
        public void OnPost(int? kod) => Doldur(kod);

        private void Doldur(int? kod)
        {
            Kod = kod ?? StatusCodes.Status500InternalServerError;

            (Baslik, Aciklama, Ikon) = Kod switch
            {
                404 => ("Sayfa Bulunamadı", "Aradığınız sayfa taşınmış, silinmiş ya da hiç var olmamış olabilir.", "bi-signpost-split"),
                403 => ("Erişim Engellendi", "Bu sayfayı görüntülemek için yetkiniz bulunmuyor.", "bi-shield-lock"),
                429 => ("Çok Fazla Deneme", "Kısa sürede çok fazla deneme yapıldı. Bir dakika bekleyip tekrar deneyin.", "bi-hourglass-split"),
                400 => ("Geçersiz İstek", "Gönderilen bilgiler anlaşılamadı. Sayfayı yenileyip tekrar deneyin.", "bi-exclamation-circle"),
                _ when Kod >= 500 => ("Bir Hata Oluştu", "İsteğiniz işlenirken beklenmeyen bir sorun çıktı. Biraz sonra tekrar deneyin.", "bi-bug"),
                _ => ("Bir Sorun Var", "İsteğiniz tamamlanamadı.", "bi-exclamation-triangle")
            };

            // Sadece sunucu hatalarında istek numarası gösterilir; kayıtlarda bu numarayla aranır.
            if (Kod >= 500)
            {
                IstekNo = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            }

            Response.StatusCode = Kod;
        }
    }
}
