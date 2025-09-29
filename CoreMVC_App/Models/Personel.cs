using System.ComponentModel.DataAnnotations;

namespace CoreMVC_App.Models
{
    public class Personel
    {
        [Key]
        public int PersonelID { get; set; }
        public string Ad { get; set; }
        public string SoyadAd { get; set; }
        public string Sehir { get; set; }
        public int BirimID { get; set; }//BU SATIR ESKİ PROJEDE YOKTU 
        public Birim Birim { get; set; }//FOREIGN KEY İLİŞKİSİ OLUŞTURDUK



    }
}
