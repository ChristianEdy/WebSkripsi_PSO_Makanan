using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSkripsi.Entitas
{
    public class BahanFavorit
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public string BahanId { get; set; }
        public string kategori { get; set; }
        public int JumlahDipilih { get; set; }

    }
}