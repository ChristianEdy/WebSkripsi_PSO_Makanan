using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSkripsi.Entitas
{
    public class MakananPokok
    {
        [Key]
        public string Id { get; set; }
        public string Nama { get; set; }
        public double Energi { get; set; }
        public double Karbohidrat { get; set; }
        public double Protein { get; set; }
        public double Lemak { get; set; }
        public double Purin { get; set; }
        public double Fosfor { get; set; }
        public double Kalium { get; set; }
    }
}