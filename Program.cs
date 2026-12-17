// ===========================================================================
// PROGRAM.CS - UYGULAMANIN BAŞLANGIÇ NOKTASI
// Uygulama çalıştırıldığında ilk bu dosya çalışır. İki bölümü var:
//   1) builder.Services...  -> Uygulamanın kullanacağı "hizmetleri" kaydederiz
//                              (MVC, veritabanı, kimlik doğrulama...).
//   2) app.Use...           -> Gelen her isteğin sırayla geçeceği adımları
//                              (middleware / ara katman) tanımlarız.
// ===========================================================================
using BarinakSistemi.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1) HİZMETLER
// ---------------------------------------------------------------------------

// MVC'yi (Model-View-Controller) etkinleştirir: Controller sınıfları ve Razor View'lar.
builder.Services.AddControllersWithViews();

// Veritabanı bağlantısı: appsettings.json içindeki "BarinakDB" bağlantı cümlesini
// okuyup BarinakDbContext'e veriyoruz. Böylece controller'lar constructor'da
// BarinakDbContext isteyince hazır bir nesne alır (buna Dependency Injection denir).
builder.Services.AddDbContext<BarinakDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BarinakDB")));

// KİMLİK DOĞRULAMA (Authentication) = "Sen kimsin?"
// Cookie tabanlı giriş kullanıyoruz: Kullanıcı doğru şifreyle giriş yapınca
// tarayıcısına şifreli bir çerez (cookie) bırakılır. Sonraki her istekte tarayıcı
// bu çerezi gönderir, sunucu da kişinin kim olduğunu ve rolünü buradan anlar.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Hesap/Giris";                  // Giriş yapmamış biri korumalı sayfaya girerse buraya yönlenir
        options.AccessDeniedPath = "/Hesap/ErisimEngellendi"; // Giriş yapmış ama YETKİSİ olmayan biri buraya yönlenir
        options.LogoutPath = "/Hesap/Cikis";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);       // 2 saat işlem yapılmazsa oturum düşer
        options.SlidingExpiration = true;                     // Her işlemde süre yeniden başlar
        options.Cookie.HttpOnly = true;                       // JavaScript çerezi okuyamaz (güvenlik)
    });

// YETKİLENDİRME (Authorization) = "Bunu yapmaya iznin var mı?"
// [Authorize(Roles = "Admin")] gibi etiketlerin çalışması için gerekli.
builder.Services.AddAuthorization();

// CSRF koruması: AJAX ile yapılan POST isteklerinde güvenlik anahtarını
// "RequestVerificationToken" adlı başlıkta (header) göndereceğiz (bkz. wwwroot/js/site.js).
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

var app = builder.Build();

// ---------------------------------------------------------------------------
// 2) İSTEK HATTI (Middleware) - SIRASI ÖNEMLİDİR
// ---------------------------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Hata"); // Canlı ortamda hata olursa kullanıcıya düzgün bir sayfa göster
    app.UseHsts();
}

app.UseHttpsRedirection(); // http -> https yönlendirmesi
app.UseStaticFiles();      // wwwroot klasöründeki css/js dosyalarını sunar

app.UseRouting();          // Gelen adresin hangi Controller/Action'a gideceğini bulur

app.UseAuthentication();   // ÖNCE kim olduğunu anla (çerezi oku)
app.UseAuthorization();    // SONRA yetkisi var mı kontrol et

// Varsayılan adres kalıbı: /Controller/Action/id
// Örnek: /Hayvan/Detay/3  -> HayvanController içindeki Detay(3) metodu çalışır
// Hiçbir şey yazılmazsa  -> HomeController.Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
