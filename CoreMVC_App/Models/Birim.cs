using System.ComponentModel.DataAnnotations;

namespace CoreMVC_App.Models
{
    public class Birim
    {
        [Key]
        public int BirimID { get; set; }
        public string BirimAd { get; set; }
        public IList<Personel> Personels { get; set; }//BİRİMİN ÇOKLU PERSONEL İLİŞKİSİ

    }
}
