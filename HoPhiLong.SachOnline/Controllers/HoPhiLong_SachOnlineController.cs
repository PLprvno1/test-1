using HoPhiLong.SachOnline.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
namespace HoPhiLong.SachOnline.Controllers
{
    public class HoPhiLong_SachOnlineController : Controller
    {
       HoPhiLong_SachOnlineEntities long_bd=new HoPhiLong_SachOnlineEntities();
        private List<SACH> LaySachMoi(int count)
        {
            return long_bd.SACHes.OrderBy(a => a.MaSach).Take(count).ToList();
        }
        private List<SACH> LaySachBN(int count)
        {
            return long_bd.SACHes.OrderByDescending(a => a.SoLuongBan).Take(count).ToList();
        }
        public ActionResult Index()
        {
            
            var listSachMoi = LaySachMoi(6);
            return View(listSachMoi);
        }
   
        public ActionResult ChuDePartial()
        {
            var kq = long_bd.CHUDEs;
            return PartialView(kq);
        }
        public ActionResult NhaXuatBanPartial()
        {
            var kq = long_bd.NHAXUATBANs;
            return PartialView(kq);
        }
        public ActionResult SachBanNhieuPartial()
        {
            var listSachMoi = LaySachBN(6);
            return PartialView(listSachMoi);
        }
        public ActionResult SliderPartial()
        {
            return PartialView();
        }
        public ActionResult NavPartial()
        {
            return PartialView();
        }
        public ActionResult FooterPartial()
        {
            return PartialView();
        }
        public ActionResult BookDetailPartial(int? id)
        {
        
            return PartialView(long_bd.SACHes.Where(nxb=>nxb.MaSach==id).SingleOrDefault());
        }


    }
}