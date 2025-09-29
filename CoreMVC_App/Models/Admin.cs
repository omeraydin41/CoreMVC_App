using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreMVC_App.Models
{
    public class Admin
    {
        [Key]
        public int AdminID { get; set; }

        [Column(TypeName = "nvarchar(20)")]
        public string Kullanici { get; set; }

        [Column(TypeName = "nvarchar(10)")]
        public string Sifre { get; set; }
    }
}
