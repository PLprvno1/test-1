using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HoPhiLong.SachOnline.Models;

namespace HoPhiLong.SachOnline.Areas.HPL_Admin.Controllers
{
    public class NXBController : Controller
    {
        // GET: HPL_Admin/NXB
        HoPhiLong_SachOnlineEntities long_bd = new HoPhiLong_SachOnlineEntities();

        public ActionResult Index()
        {
            return View(long_bd.NHAXUATBANs);
        }
        public ActionResult CTNXB()
        {
            int id = int.Parse(Request["maNXB"]);

            return View(long_bd.NHAXUATBANs.Where(nxb => nxb.MaNXB == id).SingleOrDefault());
        }
        [HttpGet]
        public ActionResult ThemNXB()
        {

            return View();
        }
        [HttpPost]
        public ActionResult ThemNXB(FormCollection F)
        {
            NHAXUATBAN nHAXUATBAN = new NHAXUATBAN();
            nHAXUATBAN.TenNXB = F["tenNXB"];
            nHAXUATBAN.DiaChi = F["dcNXB"];
            nHAXUATBAN.DienThoai = F["dtNXB"];

            long_bd.NHAXUATBANs.Add(nHAXUATBAN);
            long_bd.SaveChanges();
            return View();
        }
        public NHAXUATBAN getNXB(int id)
        {
            return long_bd.NHAXUATBANs.SingleOrDefault(nxb => nxb.MaNXB == id);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            return View(getNXB(id));
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit()
        {
            if (ModelState.IsValid)
            {
                var nxb = getNXB(int.Parse(Request.Form["MaNXB"]));
                nxb.TenNXB = Request.Form["TenNXB"];
                nxb.DiaChi = Request.Form["DiaChi"];
                nxb.DienThoai = Request.Form["DienThoai"];
                long_bd.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return RedirectToAction("Edit");
            }
        }


    } 
}