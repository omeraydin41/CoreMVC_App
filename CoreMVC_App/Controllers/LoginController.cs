using CoreMVC_App.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CoreMVC_App.Controllers
{
    public class LoginController : Controller
    {
        Context c = new Context();
        [HttpGet]
        public IActionResult GirişYap()
        {
            return View();
        }
        public async Task<IActionResult> GirişYap(Admin p)//identity kullanabilmek için asenkron yapıda olmalı async varssa methodun task içine yazılmalı
        {//context var . admın sınıfına bağlanarak nesne aldık 
            var bilgiler =c.
                Admins.FirstOrDefault(x => x.Kullanici == p.Kullanici && x.Sifre == p.Sifre);//kullanıcı adı ve şifre eşleşirse bilgileri getir
            //kullanıcıdan gelen bilgiler p ile karşılaştırıldı
            if (bilgiler != null)
            {
                //cookie oluşturma işlemi
                var claims = new List<Claim>//calims= talepler
                {
                    new Claim(ClaimTypes.Name,p.Kullanici)//claim 2 parametre alır 1. parametre türü 2.parametre değeri
                };
                var useridentity = new ClaimsIdentity(claims, "Login");//claimleri sisteme dahil etme işlemi
                ClaimsPrincipal principal = new ClaimsPrincipal(useridentity);
                await HttpContext.SignInAsync(principal);//kullanıcıyı sisteme dahil etme işlemi 
                return RedirectToAction("Index", "Personeller");//giriş başarılı ise personeller controller ın index action ına git
            }       
            return View();
        }
    }
}
