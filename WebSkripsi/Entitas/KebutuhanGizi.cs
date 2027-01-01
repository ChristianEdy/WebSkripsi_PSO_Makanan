using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSkripsi.Entitas
{
    public class KebutuhanGizi
    {
        [Key]
       public int id { get; set; }
        public double EnergiMin { get; set; }
        public double EnergiMax { get; set; }
        public double KarbohidratMin { get; set; }
        public double KarbohidratMax { get; set; }
        public double ProteinMin { get; set; }
        public double ProteinMax { get; set; }
        public double LemakMin { get; set; }
        public double LemakMax { get; set; }
        public double PurinMin { get; set; }
        public double PurinMax { get; set; }
        public double FosforMin { get; set; }
        public double FosforMax { get; set; }
        public double KaliumMn { get; set; }
        public double KaliumMax { get; set; }
    }
}