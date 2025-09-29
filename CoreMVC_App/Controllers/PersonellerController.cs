using CoreMVC_App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoreMVC_App.Controllers
{
    public class PersonellerController : Controller
    {
        Context c =new Context();

        [Authorize]
        public IActionResult Index()
        {
            var degerler = c.Personels.Include(x=>x.Birim).ToList();
            return View(degerler);
        }

        [HttpGet]//sayfa yuklendığı zaman çalışacak olan kod 
        public IActionResult YeniPersonel()
        {
            List<SelectListItem> degerler = (from x in c.Birims.ToList()
                                             select new SelectListItem
                                             {
                                                 Text = x.BirimAd,//GÖRUNECEK ALAN 
                                                 Value = x.BirimID.ToString()//ARKADA EŞLEŞECEK ALAN 


                                             }).ToList();
            ViewBag.dgr = degerler;//uste kaydedilen verileri bu şekilde taşıyabılırız 
            return View();
        }

        
        public IActionResult Yenipersonel(Personel p)//personel eklemesi yapıldığından personel classından nesne türettik 
        {
           var per = c.Birims.Where(x => x.BirimID == p.Birim.BirimID).FirstOrDefault();//personel tablosundaki birim id si
                                                                                        //ile birim tablosundaki birim id si eşit olan kaydı getir
            p.Birim = per;//personel tablosundaki birim alanına kendi değerimiz atama yapıldı 
            c.Personels.Add(p);//personel tablosuna ekleme yapıldı
            c.SaveChanges();//değişiklikler kaydedildi c yanı context te değişiklikler kaydedildi
            return RedirectToAction("Index");//ekleme yapıldıktan sonra index sayfasına yönlendirme yapıldı
        }
        
    }
}
