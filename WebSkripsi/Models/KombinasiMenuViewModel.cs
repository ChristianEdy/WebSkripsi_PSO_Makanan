using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebSkripsi.Entitas;

namespace WebSkripsi.Models
{
    public class KombinasiMenuViewModel
    {
        public Klien klien { get; set; }
        public string Pokok { get; set; }
        public string Lauk { get; set; }
        public string Sayur { get; set; }
        public string Buah { get; set; }
        public double[] Berat { get; set; }
        public int BeratPokok { get; set; }
        public int BeratLauk { get; set; }
        public int BeratSayur { get; set; }
        public int BeratBuah  { get; set; }
        public double[] Gizi { get; set; }
        public double Penalty { get; set; }
        public double Fitness { get; set; }

    
    }
    
}