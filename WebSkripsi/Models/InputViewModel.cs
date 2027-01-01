using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using WebSkripsi.Entitas;

namespace WebSkripsi.Models
{
    public class InputViewModel
    {
        public Klien klien {  get; set; }
        [Required(ErrorMessage = "Aktivitas wajib pilih")]
        public string aktivitas { get; set; }
        [Required(ErrorMessage = "Menu wajib pilih")]
        public int Menumakan { get; set; }

        [Required(ErrorMessage = "Pilih minimal satu makanan pokok")]
        public string[] Pokok { get; set; }

        [Required(ErrorMessage = "Pilih minimal satu lauk")]
        public string[] Lauk { get; set; }

        [Required(ErrorMessage = "Pilih minimal satu sayur")]
        public string[] Sayur { get; set; }

        // Buah tidak wajib
        public string[] Buah { get; set; }

        public IEnumerable<MakananPokok> DaftarPokok { get; set; }
        public IEnumerable<LaukPauk> DaftarLauk { get; set; }
        public IEnumerable<Sayuran> DaftarSayur { get; set; }
        public IEnumerable<Buah> DaftarBuah { get; set; }

    }
}