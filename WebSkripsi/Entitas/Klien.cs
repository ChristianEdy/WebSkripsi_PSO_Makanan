using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSkripsi.Entitas
{
    public class Klien
    {
        public string nama { get; set; }
        public int umur { get; set; }
        public double berat { get; set; }
        public double tinggi { get; set; }
        public string aktivitas { get; set; }
        public string Jk { get; set; }
        public int Menumakan { get; set; }
    }

}