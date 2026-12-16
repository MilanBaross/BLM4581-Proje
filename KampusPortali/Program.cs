using KampusPortali.Data;
using KampusPortali.Dtos;
using KampusPortali.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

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

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SadeceYonetici", policy => policy.RequireRole(Roller.Yonetici));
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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "AÜ Hub Web API v1");
        options.DocumentTitle = "AÜ Hub Web API";
    });
}
else
{
    app.UseExceptionHandler("/Hata/500");
    app.UseHsts();
}

// Sayfa isteklerinde 404, 403 gibi boş yanıtlar yerine kendi hata sayfamız gösterilir.
// API istekleri JSON yanıtını korur.
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api"),
    sayfalar => sayfalar.UseStatusCodePagesWithReExecute("/Hata/{0}"));

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.MapControllers();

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
