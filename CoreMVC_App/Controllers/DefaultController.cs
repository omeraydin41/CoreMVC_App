using CoreMVC_App.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreMVC_App.Controllers
{
    public class DefaultController : Controller
    {
        Context c =new Context();//bağlantı için veri tabanı ile 
        public IActionResult Index()
        {
            var degerler = c.Birims.ToList();//class değil veritabanındakı tabloyu 
            return View(degerler);
        }

        [HttpGet]
        public IActionResult YeniBirim()
        {
            return View();
        }


        [HttpPost]
        public IActionResult YeniBirim(Birim b)//birim den nesne aldık 
        {
            c.Birims.Add(b);//yeni departman ekleme işlemi
            c.SaveChanges();//değişiklikleri kaydet
            return RedirectToAction("Index");//yeni departman eklendikten sonra index sayfasına yönlendir

        }

        public IActionResult BirimSil(int id)
        {
            var dep = c.Birims.Find(id);//departmanlars tablosunda id ye göre arama yap
            c.Birims.Remove(dep);//bulunan departmanı sil
            c.SaveChanges();//değişiklikleri kaydet
            return RedirectToAction("Index");//silme işlemi sonrası index sayfasına yönlendir
        }


        public IActionResult BirimGetir(int id)//departman getirme işlemi
        {
            var dep = c.Birims.Find(id);//departmanlars tablosunda id ye göre arama yap
            return View("BirimGetir", dep);//bulunan departmanı DepartmanGetir view'ına gönder
        }



        public IActionResult BirimGüncelle(Birim d)//departman güncelleme işlemi departman classından nesne aldık 
        {
            var dep = c.Birims.Find(d.BirimID);//d den gelen arama değeri dep e atanır  .departmanlars tablosundan
            dep.BirimAd = d.BirimAd;//tablodakı değer  depten alınan değere yazılarak güncellenir
            c.SaveChanges();//değişiklikleri kaydet
            return RedirectToAction("Index");//güncelleme işlemi sonrası index sayfasına yönlendir
        }

        public IActionResult BirimDetay(int id)//oncr personellerın lıstelenmesı gerekır ve bunların taşınması 
        {
            var degerler =c.Personels.Where(x=>x.BirimID==id).ToList();//bizim diasrıdan id değerine içeriden BİRİM ID eşitle ve listele
            var brmad = c.Birims.Where(x => x.BirimID == id).Select(y=>y.BirimAd).FirstOrDefault();
            // ıd değerını bızım gonderdığımızle eşitle ve sonra ilk gelen veya default olanı seç birimadı bölümünden 
            ViewBag.brm = brmad;//viewbag ile brmad ı taşıdık
            return View(degerler);
        }

    }
}
