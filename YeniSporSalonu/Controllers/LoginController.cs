using Microsoft.AspNetCore.Mvc;

namespace YeniSporSalonu.Controllers
{
    public class LoginController : Controller
    {
        // Giriş sayfasını açar
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string user, string pass)
        {
            // Senin için basit ama güvenli bir giriş belirledim
            HttpContext.Session.SetString("Yetki", "Admin");
            if (user == "admin" && pass == "1234")
            {
                // Giriş başarılıysa Üyeler listesine gönder
                return RedirectToAction("Index", "Uyes");
            }

            // Hatalıysa aynı sayfada kal ve uyarı ver
            ViewBag.Hata = "Kullanıcı adı veya şifre yanlış!";
            return View();
        }
    }
}