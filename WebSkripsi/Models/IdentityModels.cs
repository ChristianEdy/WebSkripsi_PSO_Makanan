using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using WebSkripsi.Entitas;

namespace WebSkripsi.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit https://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        public string Nama { get; set; }
        public double Berat { get; set; }
        public double Tinggi { get; set; }

        public DateTime? TanggalLahir { get; set; } 

        public string JenisKelamin { get; set; }

        public string fotoprofil { get; set; }

        [NotMapped]
        public double Umur
        {
            get
            {
                if (!TanggalLahir.HasValue)
                    return 0;

                var today = DateTime.Today;
                int tahun = today.Year - TanggalLahir.Value.Year;
                int bulan = today.Month - TanggalLahir.Value.Month;

                if (today.Day < TanggalLahir.Value.Day)
                    bulan--;

                if (bulan < 0)
                {
                    tahun--;
                    bulan += 12;
                }

                return tahun + (bulan / 12.0); // contoh: 45.25
            }
        }
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        public DbSet<MakananPokok> TblMakananPokok { get; set; }
        public DbSet<LaukPauk> TblLaukPauk { get; set; }
        public DbSet<Sayuran> TblSayuran { get; set; }
        public DbSet<Buah> TblBuah { get; set; }
        public DbSet<BatasAsupan> TblBatasAsupan { get; set; }
        public DbSet<BahanFavorit> TblBahanFavorit { get; set; }
    }
}