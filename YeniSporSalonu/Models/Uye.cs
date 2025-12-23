using System.ComponentModel.DataAnnotations; // 1. BU SATIRI EN ÜSTE EKLEMELİSİN

namespace YeniSporSalonu.Models
{
    public class Uye
    {
        public int Id { get; set; }

        public string AdSoyad { get; set; }

        public string Telefon { get; set; }

        public string Email { get; set; }

        // 2. TARİH KISIMLARINI ŞÖYLE DÜZENLE:

        [Display(Name = "Başlangıç Tarihi")]
        [DataType(DataType.Date)]
        public DateTime BaslangicTarihi { get; set; } = DateTime.Now;

        [Display(Name = "Bitiş Tarihi")]
        [DataType(DataType.Date)]
        public DateTime BitisTarihi { get; set; }
    }
}