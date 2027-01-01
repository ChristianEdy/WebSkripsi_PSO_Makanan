using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSkripsi.Models
{
    public class ProfilViewModel
    {
        public string Nama { get; set; }

        [Required]
        [Range(30, 200, ErrorMessage = "Berat badan tidak valid")]
        public double Berat { get; set; }

        public double Tinggi { get; set; }
        public double umur { get; set; }
        public string FotoProfil { get; set; }

        public HttpPostedFileBase uploadfoto { get; set; }
    }
}