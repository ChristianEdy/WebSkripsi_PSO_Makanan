using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSkripsi.Entitas
{
    public class BatasAsupan
    {

        [Key]
        public string id { get; set; }
        public double PokokMin { get; set; }
        public double PokokMax { get; set; }
        public double LaukMin { get; set; }
        public double LaukMax { get; set; }
        public double SayurMin { get; set; }
        public double SayurMax { get; set; }
        public double BuahMin { get; set; }
        public double BuahMax { get; set; }
    }
}