using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using WebSkripsi.Controllers;
using WebSkripsi.Models;

namespace WebSkripsi
{
    public class MvcApplication : System.Web.HttpApplication
    {
        //private void seeddata()
        //{
        //    using (var _context = new ApplicationDbContext())
        //    {
        //        //makanan pokok
        //        var listbahanpokok = InputDataPasienController.GetListMakananPokok();
        //        _context.TblBatasAsupan.RemoveRange(_context.TblBatasAsupan);
        //        _context.TblBatasAsupan.AddRange(listbahanpokok);

        //        ////lauk pauk
        //        //var listlauk = InputDataPasienController.GetListLaukPauk();
        //        //_context.TblLaukPauk.RemoveRange(_context.TblLaukPauk);
        //        //_context.TblLaukPauk.AddRange(listlauk);

        //        ////sayuran
        //        //var listsayur = InputDataPasienController.GetListSayuran();
        //        //_context.TblSayuran.RemoveRange(_context.TblSayuran);
        //        //_context.TblSayuran.AddRange(listsayur);

        //        ////buah
        //        //var listbuah = InputDataPasienController.GetListBuah();
        //        //_context.TblBuah.RemoveRange(_context.TblBuah);
        //        //_context.TblBuah.AddRange(listbuah);

        //        _context.SaveChanges();
        //    }
        //}

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            //seeddata();
        }
    }
}
