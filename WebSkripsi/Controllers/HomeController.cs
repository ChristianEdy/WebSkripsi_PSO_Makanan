using Microsoft.Ajax.Utilities;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Parser.SyntaxTree;
using System.Web.UI.WebControls;
using System.Web.WebPages;
using WebSkripsi.Entitas;
using WebSkripsi.Models;

namespace WebSkripsi.Controllers
{
    public class HomeController : Controller
    {
        private static ApplicationDbContext db = new ApplicationDbContext();
        public (double bmrMin, double bmrMax) HitungBMR(string jenisKelamin, double tinggiCm, int usia, double bbiMin, double bbiMax)
        {
            double bmrMin = 0;
            double bmrMax = 0;

            if (jenisKelamin == "laki-laki")
            {
                bmrMin = 66.5 + (13.75 * bbiMin) + (5.003 * tinggiCm) - (6.755 * usia);
                bmrMax = 66.5 + (13.75 * bbiMax) + (5.003 * tinggiCm) - (6.755 * usia);
            }
            else if (jenisKelamin == "perempuan")
            {
                bmrMin = 655.1 + (9.563 * bbiMin) + (1.850 * tinggiCm) - (4.676 * usia);
                bmrMax = 655.1 + (9.563 * bbiMax) + (1.850 * tinggiCm) - (4.676 * usia);
            }
            else
            {
                throw new ArgumentException("Jenis kelamin harus 'laki-laki' atau 'perempuan'");
            }

            return (bmrMin, bmrMax);
        }
        public (double bbiMin, double bbiMax) HitungBBI(double tinggi, double imtTarget)
        {
            double bbiMin = 0, bbiMax = 0;

            tinggi = tinggi / 100;
            if (imtTarget > 25)
            {
                bbiMax = 27.68 * tinggi * tinggi;
                bbiMin = 25.1 * tinggi * tinggi;
            }
            else if (imtTarget > 18.5 && imtTarget < 25.1)
            {
                bbiMax = 25 * tinggi * tinggi;
                bbiMin = 18.6 * tinggi * tinggi;
            }
            else if (imtTarget < 18.6)
            {
                bbiMax = 18.5 * tinggi * tinggi;
                bbiMin = 17 * tinggi * tinggi;
            }

            return (bbiMin, bbiMax);
        }
        public class Evaluasi
        {
            public double Fitness { get; set; }
            public double Penalti { get; set; }
        }
        public static double[] JalankanPSO(double[][] menu, double[][] batasNutrisi, List<string> kategori, out double penalti, out double fitnes, int iterasi = 1000, int partikel = 30, double scaleBerat = 1.0)
        {

            int dim = menu.Length;
            var rand = new Random();



            var batas = db.TblBatasAsupan.FirstOrDefault(x => x.id == "1");



            Func<int, (double, double)> getBatasBerat = index =>
            {
                var kategoriItem = kategori[index].ToLower();
                if (kategoriItem == "pokok") return (batas.PokokMin * scaleBerat, batas.PokokMax * scaleBerat);
                if (kategoriItem == "lauk") return (batas.LaukMin * scaleBerat, batas.LaukMax * scaleBerat);
                if (kategoriItem == "sayur") return (batas.SayurMin * scaleBerat, batas.SayurMax * scaleBerat);
                if (kategoriItem == "buah") return (batas.BuahMin * scaleBerat, batas.BuahMax * scaleBerat);
                return (10, 200);
            };

            Func<double[], Evaluasi> evaluasi = berat =>
            {
                double[] total = new double[7];
                double penalty = 0;
                double fitness = 0;


                for (int i = 0; i < dim; i++)
                {
                    for (int j = 0; j < 7; j++)
                        total[j] += menu[i][j] * berat[i] / 100.0;
                }


                for (int j = 0; j < 7; j++)
                {
                    if (total[j] < batasNutrisi[j][0])
                    {
                        penalty += 1;
                        fitness += batasNutrisi[j][0] - total[j];
                    }
                    else if (total[j] > batasNutrisi[j][1])
                    {
                        penalty += 1;
                        fitness += total[j] - batasNutrisi[j][1];
                    }
                }

                return new Evaluasi { Fitness = fitness, Penalti = penalty };
            };



            Func<Evaluasi, Evaluasi, bool> lebihBaik = (a, b) =>
            {
                if (a.Penalti < b.Penalti) return true;
                if (a.Penalti > b.Penalti) return false;
                return a.Fitness > b.Fitness;
            };


            double[][] posisi = new double[partikel][];
            double[][] kecepatan = new double[partikel][];
            double[][] pBest = new double[partikel][];
            Evaluasi[] pBestScore = new Evaluasi[partikel];
            double[] gBest = null;
            Evaluasi gBestScore = null;


            for (int i = 0; i < partikel; i++)
            {
                posisi[i] = new double[dim];
                kecepatan[i] = new double[dim];
                for (int j = 0; j < dim; j++)
                {
                    var (bmin, bmax) = getBatasBerat(j);
                    posisi[i][j] = bmin + rand.NextDouble() * (bmax - bmin);
                    kecepatan[i][j] = rand.NextDouble() * 2 - 1;
                }
                pBest[i] = (double[])posisi[i].Clone();
                pBestScore[i] = evaluasi(pBest[i]);
                if (gBestScore == null || lebihBaik(pBestScore[i], gBestScore))
                {
                    gBest = (double[])pBest[i].Clone();
                    gBestScore = pBestScore[i];
                }
            }

            for (int iter = 0; iter < iterasi; iter++)
            {
                for (int i = 0; i < partikel; i++)
                {
                    for (int j = 0; j < dim; j++)
                    {
                        double r1 = rand.NextDouble(), r2 = rand.NextDouble();
                        kecepatan[i][j] = 0.5 * kecepatan[i][j]
                                          + 1.5 * r1 * (pBest[i][j] - posisi[i][j])
                                          + 1.5 * r2 * (gBest[j] - posisi[i][j]);
                        posisi[i][j] += kecepatan[i][j];
                        var (bmin, bmax) = getBatasBerat(j);
                        posisi[i][j] = Math.Max(bmin, Math.Min(bmax, posisi[i][j]));
                    }
                    var score = evaluasi(posisi[i]);
                    if (lebihBaik(score, pBestScore[i]))
                    {
                        pBest[i] = (double[])posisi[i].Clone();
                        pBestScore[i] = score;
                        if (lebihBaik(score, gBestScore))
                        {
                            gBest = (double[])pBest[i].Clone();
                            gBestScore = score;
                        }
                    }
                }
            }
            penalti = gBestScore.Penalti;
            fitnes = gBestScore.Fitness;
            return gBest;

        }

        public static int HitungUmurTahun(DateTime? tanggalLahir)
        {
            if (!tanggalLahir.HasValue)
                return 0; // atau throw error kalau wajib

            var today = DateTime.Today;
            int umur = today.Year - tanggalLahir.Value.Year;

            if (tanggalLahir.Value.Date > today.AddYears(-umur))
                umur--;

            return umur;
        }




        void UpdateBahan(string userid, string bahanid, string kategori)
        {
            var Fav = db.TblBahanFavorit.FirstOrDefault(x => x.UserId == userid && x.BahanId == bahanid && x.kategori == kategori);

            if (Fav == null)
            {
                db.TblBahanFavorit.Add(new BahanFavorit
                {
                    UserId = userid,
                    BahanId = bahanid,
                    kategori = kategori,
                    JumlahDipilih = 1
                });

            }
            else
            {
                Fav.JumlahDipilih++;
            }
            db.SaveChanges();
        }

        public ActionResult Form()
        {
            var userId = User.Identity.GetUserId();

            using (var db = new ApplicationDbContext())
            {
                var user = db.Users.Find(userId);
                if (user == null)
                    return RedirectToAction("Login", "Account");

                var model = new InputViewModel
                {
                    klien = new Klien
                    {
                        nama = user.Nama,
                        berat = user.Berat,
                        tinggi = user.Tinggi,
                        //umur = user.Umur,
                        Jk = user.JenisKelamin
                    },

                    
                    // pokok
                   
                    DaftarPokok = db.TblMakananPokok
                        .GroupJoin(
                            db.TblBahanFavorit
                                .Where(f => f.UserId == userId && f.kategori == "Pokok"),
                            m => m.Id,
                            f => f.BahanId,
                            (m, f) => new
                            {
                                Makanan = m,
                                Jumlah = f.Sum(x => (int?)x.JumlahDipilih) ?? 0
                            }
                        )
                        .OrderByDescending(x => x.Jumlah)
                        .ThenBy(x => x.Makanan.Nama)
                        .Select(x => x.Makanan)
                        .ToList(),

                    
                    // lauk
                    
                    DaftarLauk = db.TblLaukPauk
                        .GroupJoin(
                            db.TblBahanFavorit.Where(f => f.UserId == userId && f.kategori == "Lauk"),
                            m => m.Id,
                            f => f.BahanId,
                            (m, f) => new
                            {
                                Makanan = m,
                                Jumlah = f.Sum(x => (int?)x.JumlahDipilih) ?? 0
                            }
                        )
                        .OrderByDescending(x => x.Jumlah)
                        .ThenBy(x => x.Makanan.Nama)
                        .Select(x => x.Makanan)
                        .ToList(),

                   
                    // sayur
                    
                    DaftarSayur = db.TblSayuran
                        .GroupJoin(
                            db.TblBahanFavorit.Where(f => f.UserId == userId && f.kategori == "Sayur"),
                            m => m.Id,
                            f => f.BahanId,
                            (m, f) => new
                            {
                                Makanan = m,
                                Jumlah = f.Sum(x => (int?)x.JumlahDipilih) ?? 0
                            }
                        )
                        .OrderByDescending(x => x.Jumlah)
                        .ThenBy(x => x.Makanan.Nama)
                        .Select(x => x.Makanan)
                        .ToList(),

                   
                    // buah
                    
                    DaftarBuah = db.TblBuah
                        .GroupJoin(
                            db.TblBahanFavorit.Where(f => f.UserId == userId && f.kategori == "Buah"),
                            m => m.Id,
                            f => f.BahanId,
                            (m, f) => new
                            {
                                Makanan = m,
                                Jumlah = f.Sum(x => (int?)x.JumlahDipilih) ?? 0
                            }
                        )
                        .OrderByDescending(x => x.Jumlah)
                        .ThenBy(x => x.Makanan.Nama)
                        .Select(x => x.Makanan)
                        .ToList()
                };

                return View("Form", model);
            }
        }

        [HttpPost]
        public ActionResult Hitung(InputViewModel model)
        {

            if (!ModelState.IsValid)
            {
              
                using (var db = new ApplicationDbContext())
                {
                    model.DaftarPokok = db.TblMakananPokok.ToList();
                    model.DaftarLauk = db.TblLaukPauk.ToList();
                    model.DaftarSayur = db.TblSayuran.ToList();
                    model.DaftarBuah = db.TblBuah.ToList();
                }
                return View("Form", model);
            }

            double[][] ScaleBatasNutrisi(double[][] batasNutrisi, double factor)
            {
                return batasNutrisi
                    .Select(arr => new double[] { arr[0] * factor, arr[1] * factor })
                    .ToArray();
            }
            Klien klien;
            string[] pokok = model.Pokok;
            string[] lauk = model.Lauk;
            string[] sayur = model.Sayur;
            string[] buah = model.Buah;

            using (var db = new ApplicationDbContext())
            {
                foreach (string item in model.Pokok)
                {
                    var bahan = db.TblMakananPokok.Find(item);
                    // bahan.JumlahTerpilih++;
                }
                db.SaveChanges();
            }

            if (pokok != null)
            {
                foreach (var item in pokok)
                {
                    Console.WriteLine("Pokok dipilih: " + item);
                }
            }
            if (lauk != null)
            {
                foreach (var item in lauk)
                {
                    Console.WriteLine("Lauk dipilih: " + item);
                }
            }
            if (sayur != null)
            {
                foreach (var item in sayur)
                {
                    Console.WriteLine("Sayur dipilih: " + item);
                }
            }
            if (buah != null)
            {
                foreach (var item in buah)
                {
                    Console.WriteLine("Buah dipilih: " + item);
                }
            }
            var userId = User.Identity.GetUserId();
            

            using (var db = new ApplicationDbContext())
            {
                var user = db.Users.Find(userId);
                var umur = HitungUmurTahun(user.TanggalLahir);

                klien = new Klien
                {
                    nama = user.Nama,
                    berat = user.Berat,
                    tinggi = user.Tinggi,
                    umur = umur,
                    Jk = user.JenisKelamin,
                    aktivitas = model.aktivitas,
                    Menumakan = model.Menumakan
                };
            }
            System.Diagnostics.Debug.WriteLine($"Berat: {klien.berat}");
            System.Diagnostics.Debug.WriteLine($"Tinggi: {klien.tinggi}");
            //return View();



            double aktivitasMultiplier = klien.aktivitas == "aktivitas fisik berat" ? 1.725 : klien.aktivitas == "aktivitas fisik sedang" ? 1.55 : klien.aktivitas == "aktivitas fisik ringan" ? 1.375 : 1.2;
            double Tinggimeter = klien.tinggi / 100;
            double imt = klien.berat / (Tinggimeter * Tinggimeter);
            var hasilBbi = HitungBBI(klien.tinggi, imt);

            var hasilBMR = HitungBMR(klien.Jk, klien.tinggi, klien.umur, hasilBbi.bbiMin, hasilBbi.bbiMax);

            double kebutuhanEnergiMin = aktivitasMultiplier * hasilBMR.bmrMin;
            double kebutuhanEnergiMax = aktivitasMultiplier * hasilBMR.bmrMax;

            var kebutuhanGiziDict = new Dictionary<string, Tuple<double, double>> { };

            List<KombinasiMenuViewModel> listhasil = new List<KombinasiMenuViewModel>();
            var hasilKombinasi = new List<KombinasiMenuViewModel>();
            using (var db = new ApplicationDbContext())
            {
                string[] buahIds = buah ?? new string[0];

                var pokokData = db.TblMakananPokok.Where(m => pokok.Contains(m.Id)).ToList();
                var laukData = db.TblLaukPauk.Where(m => lauk.Contains(m.Id)).ToList();
                var sayurData = db.TblSayuran.Where(m => sayur.Contains(m.Id)).ToList();
                var buahData = db.TblBuah.Where(m => buahIds.Contains(m.Id)).ToList();


                double[][] batasNutrisi = new double[][] {
                    new double[] { 0.95 * kebutuhanEnergiMin ,1.05 * kebutuhanEnergiMax },
                    new double[] { 0.60 * kebutuhanEnergiMin / 4, 0.75 * kebutuhanEnergiMax / 4 },
                    new double[] { 0.10 * kebutuhanEnergiMin / 4, 0.15 * kebutuhanEnergiMax / 4 },
                    new double[] { 0.10 * kebutuhanEnergiMin / 9, 0.25 * kebutuhanEnergiMax / 9 },
                    new double[] { 50, 150 },
                    new double[] { 2000, 4000 },
                    new double[] { 700, 1000 }
                };
                double[][] batasNutrisiDipakai = klien.Menumakan > 1
    ? ScaleBatasNutrisi(batasNutrisi, 1.0 / klien.Menumakan)
    : batasNutrisi;


                foreach (var p in pokokData)
                {
                    UpdateBahan(userId,p.Id,"Pokok");
                    foreach (var l in laukData)
                    {
                        UpdateBahan(userId, l.Id, "Lauk");
                        foreach (var s in sayurData)
                        {
                            UpdateBahan(userId, s.Id, "Sayur");
                            var buahOpsi = (buahData.Count > 0) ? buahData : new List<Buah> { null };
                            foreach (var b in buahOpsi)
                            {
                                UpdateBahan(userId, b.Id, "Buah");
                                db.SaveChanges();
                                var kombinasiMenu = new List<double[]>();
                                var kategori = new List<string>();

                                kombinasiMenu.Add(new double[] { p.Energi, p.Karbohidrat, p.Protein, p.Lemak, p.Purin, p.Kalium, p.Fosfor }); kategori.Add("pokok");
                                kombinasiMenu.Add(new double[] { l.Energi, l.Karbohidrat, l.Protein, l.Lemak, l.Purin, l.Kalium, l.Fosfor }); kategori.Add("lauk");
                                kombinasiMenu.Add(new double[] { s.Energi, s.Karbohidrat, s.Protein, s.Lemak, s.Purin, s.Kalium, s.Fosfor }); kategori.Add("sayur");
                                if (b != null)
                                {
                                    kombinasiMenu.Add(new double[] { b.Energi, b.Karbohidrat, b.Protein, b.Lemak, b.Purin, b.Kalium, b.Fosfor });
                                    kategori.Add("buah");
                                }





                                var menu = kombinasiMenu.ToArray();
                                double Penalti = 0;
                                double Fitnes = 0;
                                double scale = klien.Menumakan > 1 ? 1.0 / klien.Menumakan : 1.0;
                                var beratOptimum = JalankanPSO(menu, batasNutrisiDipakai, kategori, out Penalti, out Fitnes, scaleBerat: scale);

                                int[] BeratOptimumint = new int[beratOptimum.Length];
                                for (int k = 0; k < beratOptimum.Length; k++)
                                {
                                    BeratOptimumint[k] = (int)Math.Round(beratOptimum[k]);
                                }
                                double[] totalGizi = new double[7];
                                for (int k = 0; k < menu.Length; k++)
                                    for (int j = 0; j < 7; j++)
                                        totalGizi[j] += menu[k][j] * BeratOptimumint[k] / 100.0;


                                int beratPokok = 0, beratLauk = 0, beratSayur = 0, beratBuah = 0;




                                for (int k = 0; k < BeratOptimumint.Length; k++)
                                {
                                    switch (kategori[k])
                                    {
                                        case "pokok": beratPokok += BeratOptimumint[k]; break;
                                        case "lauk": beratLauk += BeratOptimumint[k]; break;
                                        case "sayur": beratSayur += BeratOptimumint[k]; break;
                                        case "buah": beratBuah += BeratOptimumint[k]; break;
                                    }
                                }

                                System.Diagnostics.Debug.WriteLine($"{p.Nama}: {p.Purin}");
                                System.Diagnostics.Debug.WriteLine($"{l.Nama}: {l.Purin}");
                                System.Diagnostics.Debug.WriteLine($"{s.Nama}: {s.Purin}");
                                System.Diagnostics.Debug.WriteLine($"{b.Nama}: {b.Purin}");

                                listhasil.Add(new KombinasiMenuViewModel
                                {

                                    Pokok = p.Nama,
                                    Lauk = l.Nama,
                                    Sayur = s.Nama,
                                    Buah = b?.Nama ?? "-",
                                    Berat = beratOptimum,
                                    BeratPokok = beratPokok,
                                    BeratLauk = beratLauk,
                                    BeratSayur = beratSayur,
                                    BeratBuah = beratBuah,
                                    Gizi = totalGizi,
                                    Penalty = Penalti,
                                    Fitness = Fitnes,


                                });

                                System.Diagnostics.Debug.WriteLine($"Pokok: {pokok?.Length}");
                                System.Diagnostics.Debug.WriteLine($"Lauk: {lauk?.Length}");
                                System.Diagnostics.Debug.WriteLine($"Sayur: {sayur?.Length}");
                                System.Diagnostics.Debug.WriteLine($"Buah: {buah?.Length}");


                            }
                        }
                    }
                }
                listhasil = listhasil.OrderBy(x => x.Penalty).ThenByDescending(x => x.Fitness).ToList();

                kebutuhanGiziDict = new Dictionary<string, Tuple<double, double>>
{
    { "Energi", Tuple.Create(batasNutrisiDipakai[0][0], batasNutrisiDipakai[0][1]) },
    { "Karbo", Tuple.Create(batasNutrisiDipakai[1][0], batasNutrisiDipakai[1][1]) },
    { "Protein", Tuple.Create(batasNutrisiDipakai[2][0], batasNutrisiDipakai[2][1]) },
    { "Lemak", Tuple.Create(batasNutrisiDipakai[3][0], batasNutrisiDipakai[3][1]) },
    { "Purin", Tuple.Create(batasNutrisiDipakai[4][0], batasNutrisiDipakai[4][1]) },
    { "Kalium", Tuple.Create(batasNutrisiDipakai[5][0], batasNutrisiDipakai[5][1]) },
    { "Fosfor", Tuple.Create(batasNutrisiDipakai[6][0], batasNutrisiDipakai[6][1]) }
};

                ViewBag.KebutuhanGizi = kebutuhanGiziDict;



            }
            int page = 1;
            int pageSize = 10;
            int totalItems = listhasil.Count;
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            Session["KebutuhanGizi"] = kebutuhanGiziDict;
            ViewBag.KebutuhanGizi = kebutuhanGiziDict;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalItems;
            ViewBag.TotalPages = totalPages;
            ViewBag.Keyword = "";
            Session["Klien"] = klien;


            Session["HasilKombinasi"] = listhasil;
            Session["HasilOriginal"] = listhasil;
            var pagedData = listhasil.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            pagedData.ForEach(x => x.klien = klien);

            return View("Saran", pagedData);

        }
       
        [HttpGet]
        public ActionResult Pencarian(string keyword = "", int page = 1, int pageSize = 10)
        {
           
            var kombinasi = Session["HasilKombinasi"] as List<KombinasiMenuViewModel>;
            var kebutuhanGizi = Session["KebutuhanGizi"] as Dictionary<string, Tuple<double, double>>;

            if (kombinasi == null || !kombinasi.Any() || kebutuhanGizi == null)
                return RedirectToAction("Hitung");

            ViewBag.KebutuhanGizi = kebutuhanGizi;

          
            keyword = (keyword ?? "").Trim().ToLower();

         
            if (!string.IsNullOrEmpty(keyword))
            {
                kombinasi = kombinasi
                    .Where(x =>
                        $"{x.Pokok ?? ""} {x.Lauk ?? ""} {x.Sayur ?? ""} {x.Buah ?? ""}"
                        .ToLower()
                        .Contains(keyword)
                    )
                    .ToList();
            }

            int totalItems = kombinasi.Count;
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            if (totalPages == 0)
                totalPages = 1;

            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            var pagedData = kombinasi
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var klien = Session["Klien"] as Klien;
            foreach (var item in pagedData)
            {
                item.klien = klien;
            }

          
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalItems = totalItems;
            ViewBag.TotalPages = totalPages;
            ViewBag.Keyword = keyword;

            return View("Saran", pagedData);
        }

        [Authorize]
        public ActionResult Profil()
        {
            var userID = User.Identity.GetUserId();
            using (var db = new ApplicationDbContext())
            {
                var user = db.Users.Find(userID);
                if (user == null)
                    return RedirectToAction("Index");

                var model = new ProfilViewModel
                {
                    Nama = user.Nama,
                    Berat = user.Berat,
                    Tinggi = user.Tinggi,
                    umur = user.Umur,
                    FotoProfil = user.fotoprofil ?? "images.jpg"
                };
                return View(model);
            }
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult Profil(ProfilViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = User.Identity.GetUserId();

            bool beratBerubah = false;
            bool fotoBerubah = false;

            using (var db = new ApplicationDbContext())
            {
                var user = db.Users.Find(userId);
                if (user == null)
                    return RedirectToAction("Login", "Account");

                // === BERAT ===
                if (user.Berat != model.Berat)
                {
                    user.Berat = model.Berat;
                    beratBerubah = true;
                }

                // === FOTO ===
                if (model.uploadfoto != null && model.uploadfoto.ContentLength > 0)
                {
                    var ext = Path.GetExtension(model.uploadfoto.FileName).ToLower();

                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                    {
                        var fileName = $"user_{userId}{ext}";
                        var folder = Server.MapPath("~/Content/image");

                        if (!Directory.Exists(folder))
                            Directory.CreateDirectory(folder);

                        var path = Path.Combine(folder, fileName);
                        model.uploadfoto.SaveAs(path);

                        user.fotoprofil = fileName;
                        fotoBerubah = true;
                    }
                    else
                    {
                        ModelState.AddModelError("", "Foto harus JPG atau PNG");
                        return View(model);
                    }
                }

                if (beratBerubah || fotoBerubah)
                    db.SaveChanges();
            }

            // === PESAN DINAMIS ===
            if (beratBerubah && fotoBerubah)
                TempData["Pesan"] = "Berat badan dan foto profil berhasil diperbarui.";
            else if (beratBerubah)
                TempData["Pesan"] = "Berat badan berhasil diperbarui.";
            else if (fotoBerubah)
                TempData["Pesan"] = "Foto profil berhasil diperbarui.";
            else
                TempData["Pesan"] = "Tidak ada perubahan pada profil.";

            return RedirectToAction("Profil");
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public class JumlahMuncul
        {
            public Dictionary<string, int> JumlahPokok { get; set; }
            public Dictionary<string, int> JumlahLauk { get; set; }
            public Dictionary<string, int> JumlahSayur { get; set; }
            public Dictionary<string, int> JumlahBuah { get; set; }
        }

        [HttpPost]
        public ActionResult Pengujian(InputViewModel model)
        {

            if (!ModelState.IsValid)
            {

                using (var db = new ApplicationDbContext())
                {
                    model.DaftarPokok = db.TblMakananPokok.ToList();
                    model.DaftarLauk = db.TblLaukPauk.ToList();
                    model.DaftarSayur = db.TblSayuran.ToList();
                    model.DaftarBuah = db.TblBuah.ToList();
                }
                return View("Form", model);
            }

            double[][] ScaleBatasNutrisi(double[][] batasNutrisi, double factor)
            {
                return batasNutrisi
                    .Select(arr => new double[] { arr[0] * factor, arr[1] * factor })
                    .ToArray();
            }
            Klien klien;
            string[] pokok = model.Pokok;
            string[] lauk = model.Lauk;
            string[] sayur = model.Sayur;
            string[] buah = model.Buah;

            using (var db = new ApplicationDbContext())
            {
                foreach (string item in model.Pokok)
                {
                    var bahan = db.TblMakananPokok.Find(item);
                    // bahan.JumlahTerpilih++;
                }
                db.SaveChanges();
            }

            if (pokok != null)
            {
                foreach (var item in pokok)
                {
                    Console.WriteLine("Pokok dipilih: " + item);
                }
            }
            if (lauk != null)
            {
                foreach (var item in lauk)
                {
                    Console.WriteLine("Lauk dipilih: " + item);
                }
            }
            if (sayur != null)
            {
                foreach (var item in sayur)
                {
                    Console.WriteLine("Sayur dipilih: " + item);
                }
            }
            if (buah != null)
            {
                foreach (var item in buah)
                {
                    Console.WriteLine("Buah dipilih: " + item);
                }
            }
            var userId = User.Identity.GetUserId();


            using (var db = new ApplicationDbContext())
            {
                var user = db.Users.Find(userId);
                var umur = HitungUmurTahun(user.TanggalLahir);

                klien = new Klien
                {
                    nama = user.Nama,
                    berat = user.Berat,
                    tinggi = user.Tinggi,
                    umur = umur,
                    Jk = user.JenisKelamin,
                    aktivitas = model.aktivitas,
                    Menumakan = model.Menumakan
                };
            }
            System.Diagnostics.Debug.WriteLine($"Berat: {klien.berat}");
            System.Diagnostics.Debug.WriteLine($"Tinggi: {klien.tinggi}");
            //return View();



            double aktivitasMultiplier = klien.aktivitas == "aktivitas fisik berat" ? 1.725 : klien.aktivitas == "aktivitas fisik sedang" ? 1.55 : klien.aktivitas == "aktivitas fisik ringan" ? 1.375 : 1.2;
            double Tinggimeter = klien.tinggi / 100;
            double imt = klien.berat / (Tinggimeter * Tinggimeter);
            var hasilBbi = HitungBBI(klien.tinggi, imt);

            var hasilBMR = HitungBMR(klien.Jk, klien.tinggi, klien.umur, hasilBbi.bbiMin, hasilBbi.bbiMax);

            double kebutuhanEnergiMin = aktivitasMultiplier * hasilBMR.bmrMin;
            double kebutuhanEnergiMax = aktivitasMultiplier * hasilBMR.bmrMax;

            var kebutuhanGiziDict = new Dictionary<string, Tuple<double, double>> { };

            var hasilKombinasi = new List<KombinasiMenuViewModel>();
            using (var db = new ApplicationDbContext())
            {
                string[] buahIds = buah ?? new string[0];

                var pokokData = db.TblMakananPokok.Where(m => pokok.Contains(m.Id)).ToList();
                var laukData = db.TblLaukPauk.Where(m => lauk.Contains(m.Id)).ToList();
                var sayurData = db.TblSayuran.Where(m => sayur.Contains(m.Id)).ToList();
                var buahData = db.TblBuah.Where(m => buahIds.Contains(m.Id)).ToList();

                System.Diagnostics.Debug.WriteLine($"[DEBUG] Pokok ditemukan: {pokokData.Count}");
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Lauk ditemukan: {laukData.Count}");
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Sayur ditemukan: {sayurData.Count}");
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Buah ditemukan: {buahData.Count}");

                double[][] batasNutrisi = new double[][] {
                    new double[] { 0.95 * kebutuhanEnergiMin ,1.05 * kebutuhanEnergiMax },
                    new double[] { 0.60 * kebutuhanEnergiMin / 4, 0.75 * kebutuhanEnergiMax / 4 },
                    new double[] { 0.10 * kebutuhanEnergiMin / 4, 0.15 * kebutuhanEnergiMax / 4 },
                    new double[] { 0.10 * kebutuhanEnergiMin / 9, 0.25 * kebutuhanEnergiMax / 9 },
                    new double[] { 100, 150 },
                    new double[] { 2000, 4000 },
                    new double[] { 700, 1000 }
                };
                double[][] batasNutrisiDipakai = klien.Menumakan > 1
    ? ScaleBatasNutrisi(batasNutrisi, 1.0 / klien.Menumakan)
    : batasNutrisi;



                List<double> semuaRataRata = new List<double>();
                List<JumlahMuncul> listKemunculan = new List<JumlahMuncul>();
                List<int> arrJumlahMenu = new List<int>();

                Dictionary<string, int>[] arrJumlahPokok = new Dictionary<string, int>[20];
                Dictionary<string, int>[] arrJumlahLauk = new Dictionary<string, int>[20];
                Dictionary<string, int>[] arrJumlahSayur = new Dictionary<string, int>[20];
                Dictionary<string, int>[] arrJumlahBuah = new Dictionary<string, int>[20];


                List<int> jumlahMenuValidPerIterasi = new List<int>();


                // Dictionary untuk jumlah kemunculan

                for (int i = 0; i < 20; i++)
                {
                    var stopwatch = Stopwatch.StartNew();
                    int jumlahValidIterasi = 0;
                    Dictionary<string, int> kemunculanPokok = new Dictionary<string, int>();
                    Dictionary<string, int> kemunculanLauk = new Dictionary<string, int>();
                    Dictionary<string, int> kemunculanSayur = new Dictionary<string, int>();
                    Dictionary<string, int> kemunculanBuah = new Dictionary<string, int>();



                    foreach (var p in pokokData)
                    {
                        foreach (var l in laukData)
                        {
                            foreach (var s in sayurData)
                            {
                                var buahOpsi = (buahData.Count > 0) ? buahData : new List<Buah> { null };
                                foreach (var b in buahOpsi)
                                {
                                    var kombinasiMenu = new List<double[]>();
                                    var kategori = new List<string>();

                                    kombinasiMenu.Add(new double[] { p.Energi, p.Karbohidrat, p.Protein, p.Lemak, p.Purin, p.Kalium, p.Fosfor }); kategori.Add("pokok");
                                    kombinasiMenu.Add(new double[] { l.Energi, l.Karbohidrat, l.Protein, l.Lemak, l.Purin, l.Kalium, l.Fosfor }); kategori.Add("lauk");
                                    kombinasiMenu.Add(new double[] { s.Energi, s.Karbohidrat, s.Protein, s.Lemak, s.Purin, s.Kalium, s.Fosfor }); kategori.Add("sayur");
                                    if (b != null)
                                    {
                                        kombinasiMenu.Add(new double[] { b.Energi, b.Karbohidrat, b.Protein, b.Lemak, b.Purin, b.Kalium, b.Fosfor });
                                        kategori.Add("buah");
                                    }





                                    var menu = kombinasiMenu.ToArray();
                                    double Penalti = 0;
                                    double Fitnes = 0;
                                    double scale = klien.Menumakan > 1 ? 1.0 / klien.Menumakan : 1.0;
                                    var beratOptimum = JalankanPSO(menu, batasNutrisiDipakai, kategori, out Penalti, out Fitnes, scaleBerat: scale);

                                    int[] BeratOptimumint = new int[beratOptimum.Length];
                                    for (int k = 0; k < beratOptimum.Length; k++)
                                    {
                                        BeratOptimumint[k] = (int)Math.Round(beratOptimum[k]);
                                    }
                                    double[] totalGizi = new double[7];
                                    for (int k = 0; k < menu.Length; k++)
                                        for (int j = 0; j < 7; j++)
                                            totalGizi[j] += menu[k][j] * BeratOptimumint[k] / 100.0;


                                    int beratPokok = 0, beratLauk = 0, beratSayur = 0, beratBuah = 0;




                                    for (int k = 0; k < BeratOptimumint.Length; k++)
                                    {
                                        switch (kategori[k])
                                        {
                                            case "pokok": beratPokok += BeratOptimumint[k]; break;
                                            case "lauk": beratLauk += BeratOptimumint[k]; break;
                                            case "sayur": beratSayur += BeratOptimumint[k]; break;
                                            case "buah": beratBuah += BeratOptimumint[k]; break;
                                        }
                                    }



                                    // Tambahan list untuk menampung statistik



                                    //System.Diagnostics.Debug.WriteLine($"[DEBUG] Total Gizi: {string.Join(", ", totalGizi.Select(g => g.ToString("0.##")))}");



                                    hasilKombinasi.Add(new KombinasiMenuViewModel
                                    {

                                        Pokok = p.Nama,
                                        Lauk = l.Nama,
                                        Sayur = s.Nama,
                                        Buah = b?.Nama ?? "-",
                                        Berat = beratOptimum,
                                        BeratPokok = beratPokok,
                                        BeratLauk = beratLauk,
                                        BeratSayur = beratSayur,
                                        BeratBuah = beratBuah,
                                        Gizi = totalGizi,
                                        Penalty = Penalti,
                                        Fitness = Fitnes,


                                    });

                                    if (Penalti == 0)
                                    {
                                        jumlahValidIterasi++;

                                        int countPokok = kemunculanPokok.ContainsKey(p.Nama) ? kemunculanPokok[p.Nama] : 0;
                                        kemunculanPokok[p.Nama] = countPokok + 1;

                                        int countLauk = kemunculanLauk.ContainsKey(l.Nama) ? kemunculanLauk[l.Nama] : 0;
                                        kemunculanLauk[l.Nama] = countLauk + 1;

                                        int countSayur = kemunculanSayur.ContainsKey(s.Nama) ? kemunculanSayur[s.Nama] : 0;
                                        kemunculanSayur[s.Nama] = countSayur + 1;

                                        if (b != null)
                                        {
                                            int countBuah = kemunculanBuah.ContainsKey(b.Nama) ? kemunculanBuah[b.Nama] : 0;
                                            kemunculanBuah[b.Nama] = countBuah + 1;
                                        }
                                    }


                                }
                            }
                        }
                    }
                    arrJumlahPokok[i] = new Dictionary<string, int>(kemunculanPokok);
                    arrJumlahLauk[i] = new Dictionary<string, int>(kemunculanLauk);
                    arrJumlahSayur[i] = new Dictionary<string, int>(kemunculanSayur);
                    arrJumlahBuah[i] = new Dictionary<string, int>(kemunculanBuah);


                    stopwatch.Stop();
                    double totalWaktuIterasi = stopwatch.Elapsed.TotalSeconds;
                    jumlahMenuValidPerIterasi.Add(jumlahValidIterasi);

                    double rataWaktu = totalWaktuIterasi;
                    semuaRataRata.Add(rataWaktu);
                    System.Diagnostics.Debug.WriteLine($"Iterasi ke-{i + 1}:waktu = {rataWaktu:0.##} s");


                    listKemunculan.Add(new JumlahMuncul()
                    {
                        JumlahPokok = kemunculanPokok,
                        JumlahLauk = kemunculanLauk,
                        JumlahSayur = kemunculanSayur,
                        JumlahBuah = kemunculanBuah
                    });

                }




                // Pokok
                Dictionary<string, double> avgPokokPSO = new Dictionary<string, double>();

                // Ambil semua id unik dari seluruh percobaan
                foreach (var arr in arrJumlahPokok)
                {
                    foreach (var dict in arr)
                    {
                        string id = dict.Key;
                        double avg = arrJumlahPokok
                            .Where(x => x.Keys.Contains(id))
                            .Select(x => x[id])
                            .Average();
                        if (!avgPokokPSO.ContainsKey(id))
                            avgPokokPSO.Add(id, avg);
                        else
                            avgPokokPSO[id] = avg;
                    }
                }

                // Lauk
                Dictionary<string, double> avgLaukPSO = new Dictionary<string, double>();
                foreach (var arr in arrJumlahLauk)
                {
                    foreach (var dict in arr)
                    {
                        string id = dict.Key;
                        double avg = arrJumlahLauk
                            .Where(x => x.Keys.Contains(id))
                            .Select(x => x[id])
                            .Average();
                        if (!avgLaukPSO.ContainsKey(id))
                            avgLaukPSO.Add(id, avg);
                        else
                            avgLaukPSO[id] = avg;
                    }
                }

                // Sayur
                Dictionary<string, double> avgSayurPSO = new Dictionary<string, double>();
                foreach (var arr in arrJumlahSayur)
                {
                    foreach (var dict in arr)
                    {
                        string id = dict.Key;
                        double avg = arrJumlahSayur
                            .Where(x => x.Keys.Contains(id))
                            .Select(x => x[id])
                            .Average();
                        if (!avgSayurPSO.ContainsKey(id))
                            avgSayurPSO.Add(id, avg);
                        else
                            avgSayurPSO[id] = avg;
                    }
                }

                // Buah
                Dictionary<string, double> avgBuahPSO = new Dictionary<string, double>();
                foreach (var arr in arrJumlahBuah)
                {
                    foreach (var dict in arr)
                    {
                        string id = dict.Key;
                        double avg = arrJumlahBuah
                            .Where(x => x.Keys.Contains(id))
                            .Select(x => x[id])
                            .Average();
                        if (!avgBuahPSO.ContainsKey(id))
                            avgBuahPSO.Add(id, avg);
                        else
                            avgBuahPSO[id] = avg;
                    }
                }

                Dictionary<string, double>[] arrKemunculanPSO = new Dictionary<string, double>[]
{
    avgPokokPSO,
    avgLaukPSO,
    avgSayurPSO,
    avgBuahPSO
};


                ViewBag.ArrKemunculanPSO = arrKemunculanPSO;

                ViewBag.ListJumlahMuncul = listKemunculan;
                //            ViewBag.JumlahMuncul = new Dictionary<string, double>[]
                //            {
                //kemunculanPokok.ToDictionary(x => x.Key, x => (double)x.Value),
                //kemunculanLauk.ToDictionary(x => x.Key, x => (double)x.Value),
                //kemunculanSayur.ToDictionary(x => x.Key, x => (double)x.Value),
                //kemunculanBuah.ToDictionary(x => x.Key, x => (double)x.Value)
                //            };
                ViewBag.Waktu = semuaRataRata;
                ViewBag.wakturata2 = semuaRataRata.Average();

                ViewBag.MenuValidPerIterasi = jumlahMenuValidPerIterasi;
                ViewBag.Rata2Menu = jumlahMenuValidPerIterasi.Average();
                ViewBag.JumlahMenu = hasilKombinasi.Count;

                int menuoptimal = hasilKombinasi.Where(x => x.Penalty == 0).Count();


                double totalRataRata = semuaRataRata.Average();
                System.Diagnostics.Debug.WriteLine($"Rata-rata keseluruhan: {totalRataRata:0.##} s");



                ViewBag.HasilKombinasi = hasilKombinasi;


                ViewBag.KebutuhanGizi = new Dictionary<string, Tuple<double, double>>
{
    { "Energi", Tuple.Create(batasNutrisiDipakai[0][0], batasNutrisiDipakai[0][1]) },
    { "Karbo", Tuple.Create(batasNutrisiDipakai[1][0], batasNutrisiDipakai[1][1]) },
    { "Protein", Tuple.Create(batasNutrisiDipakai[2][0], batasNutrisiDipakai[2][1]) },
    { "Lemak", Tuple.Create(batasNutrisiDipakai[3][0], batasNutrisiDipakai[3][1]) },
    { "Purin", Tuple.Create(batasNutrisiDipakai[4][0], batasNutrisiDipakai[4][1]) },
    { "Kalium", Tuple.Create(batasNutrisiDipakai[5][0], batasNutrisiDipakai[5][1]) },
    { "Fosfor", Tuple.Create(batasNutrisiDipakai[6][0], batasNutrisiDipakai[6][1]) },
};


            }



            return View("Pengujian");

        }


    }
}