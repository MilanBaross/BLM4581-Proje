using System.Security.Claims;
using KampusPortali.Data;
using KampusPortali.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Tests
{
    // Testlerde ortak kullanılan veritabanı ve kullanıcı hazırlıkları.
    public static class TestYardimcisi
    {
        // Her test kendi boş veritabanıyla çalışır, testler birbirini etkilemez.
        public static ApplicationDbContext YeniVeritabani() =>
            new(new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

        public static ClaimsPrincipal Kullanici(int id, bool yoneticiMi = false)
        {
            var bilgiler = new List<Claim> { new(ClaimTypes.NameIdentifier, id.ToString()) };

            if (yoneticiMi)
            {
                bilgiler.Add(new Claim(ClaimTypes.Role, Roller.Yonetici));
            }

            return new ClaimsPrincipal(new ClaimsIdentity(bilgiler, "Test"));
        }

        public static ClaimsPrincipal GirisYapmamis() => new(new ClaimsIdentity());

        // Sayfa modeline giriş yapmış kullanıcıyı ve TempData'yı bağlar.
        public static T Hazirla<T>(T sayfa, ClaimsPrincipal kullanici) where T : PageModel
        {
            var httpContext = new DefaultHttpContext { User = kullanici };
            sayfa.PageContext = new PageContext { HttpContext = httpContext };
            sayfa.TempData = new TempDataDictionary(httpContext, new BosTempDataSaglayici());
            return sayfa;
        }

        private sealed class BosTempDataSaglayici : ITempDataProvider
        {
            public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

            public void SaveTempData(HttpContext context, IDictionary<string, object> values)
            {
            }
        }
    }
}
