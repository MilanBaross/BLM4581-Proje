using KampusPortali.Data;
using KampusPortali.Dtos;
using KampusPortali.Models;
using KampusPortali.Yardimcilar;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(BaglantiDizesi.Bul(builder.Configuration)));

builder.Services.AddIdentity<Kullanici, IdentityRole<int>>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;

        options.User.RequireUniqueEmail = true;

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<TurkceIdentityHatalari>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Giris";
    options.LogoutPath = "/Cikis";
    options.AccessDeniedPath = "/ErisimEngellendi";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
    options.SlidingExpiration = true;

    // API isteklerinde giriş sayfasına yönlendirmek yerine 401/403 döndürülür.
    options.Events.OnRedirectToLogin = context => ApiYanitiVeyaYonlendir(context, StatusCodes.Status401Unauthorized, "Bu işlem için giriş yapmalısınız.");
    options.Events.OnRedirectToAccessDenied = context => ApiYanitiVeyaYonlendir(context, StatusCodes.Status403Forbidden, "Bu işlem için yetkiniz yok.");
});

// Form güvenlik çerezi de HTTPS ile gelen isteklerde sadece HTTPS üzerinden gönderilir (giriş çerezi zaten böyle).
builder.Services.AddAntiforgery(options => options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SadeceYonetici", policy => policy.RequireRole(Roller.Yonetici));
});

// Giriş ve kayıt formu aynı IP adresinden dakikada en fazla 10 kez gönderilebilir.
// Sayfayı açmak (GET) sınırsızdır; sınır aşılınca 429 hata sayfası gösterilir.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy(FormDenemesi.Politika, context =>
        HttpMethods.IsPost(context.Request.Method)
            ? RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = FormDenemesi.DakikadaEnFazla,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                })
            : RateLimitPartition.GetNoLimiter("sayfa"));
});

builder.Services.AddRazorPages(options =>
{
    // Yonetim alanındaki tüm sayfalar sadece yöneticilere açık.
    options.Conventions.AuthorizeAreaFolder("Yonetim", "/", "SadeceYonetici");
    options.Conventions.AuthorizeFolder("/Kampus");
});

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Data Annotations hataları tek biçimde döner: genel mesaj + alan bazlı hatalar.
        options.InvalidModelStateResponseFactory = context =>
        {
            var hatalar = context.ModelState
                .Where(alan => alan.Value!.Errors.Count > 0)
                .ToDictionary(
                    alan => string.IsNullOrEmpty(alan.Key) ? alan.Key : char.ToLowerInvariant(alan.Key[0]) + alan.Key[1..],
                    alan => alan.Value!.Errors.Select(h => h.ErrorMessage).ToArray());

            return new BadRequestObjectResult(new HataYaniti("Gönderilen bilgiler geçersiz.", hatalar));
        };
    });

// Swagger sitedeki oturum çerezini kullanır: önce siteye giriş yapılır, sonra /swagger açılır.
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "AÜ Hub Web API", Version = "v1" });
});

// Bulut sunucusu siteyi bu adresle yoklar: 200 dönerse site ayakta demektir.
builder.Services.AddHealthChecks();

var app = builder.Build();

// Swagger geliştirmede her zaman, yayındaki sitede sadece SwaggerAcik=true ise açılır (demo için).
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("SwaggerAcik"))
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "AÜ Hub Web API v1");
        options.DocumentTitle = "AÜ Hub Web API";
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Hata/500");
    app.UseHsts();
}

// Tarayıcıya güvenlik başlıkları: dosya türü tahmini yok, site başka sitelerde çerçeve içinde açılamaz,
// başka sitelere giderken adresin tamamı gönderilmez.
app.Use(async (context, next) =>
{
    var basliklar = context.Response.Headers;
    basliklar.XContentTypeOptions = "nosniff";
    basliklar.XFrameOptions = "SAMEORIGIN";
    basliklar["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

// Sayfa isteklerinde 404, 403 gibi boş yanıtlar yerine kendi hata sayfamız gösterilir.
// API istekleri JSON yanıtını korur.
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    sayfalar => sayfalar.UseStatusCodePagesWithReExecute("/Hata/{0}"));

app.UseHttpsRedirection();

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.MapControllers();
app.MapHealthChecks("/saglik");

// Docker ve bulutta migration'lar uygulama açılırken uygulanır (VeritabaniniGuncelle=true).
// Kendi bilgisayarımızda yine "dotnet ef database update" kullanıyoruz.
if (app.Configuration.GetValue<bool>("VeritabaniniGuncelle"))
{
    using var kapsam = app.Services.CreateScope();
    await kapsam.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
}

await RolVeYoneticiTohumlama.CalistirAsync(app.Services);

app.Run();

static Task ApiYanitiVeyaYonlendir(RedirectContext<CookieAuthenticationOptions> context, int durumKodu, string mesaj)
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.StatusCode = durumKodu;
        return context.Response.WriteAsJsonAsync(new HataYaniti(mesaj));
    }

    context.Response.Redirect(context.RedirectUri);
    return Task.CompletedTask;
}
