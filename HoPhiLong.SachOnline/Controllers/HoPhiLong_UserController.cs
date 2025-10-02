using HoPhiLong.SachOnline.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HoPhiLong.SachOnline.Controllers
{
    public class HoPhiLong_UserController : Controller
    {
        HoPhiLong_SachOnlineEntities long_db = new HoPhiLong_SachOnlineEntities();
        // GET: HoPhiLong_User
        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }
        public ActionResult DangXuat()
        {
            Session["TaiKhoan"] = null;
            return RedirectToAction("Index", "HoPhiLong_SachOnline");
        }
        [HttpPost]
        public ActionResult DangNhap(string userName, string password, bool remember)
        {




            if (String.IsNullOrEmpty(userName))
            {
                ViewBag.userName = userName;
                ViewBag.password = password;
                ViewData["ThongBao"] = "Bạn chưa nhập tên đăng nhập";
                return View();
            }

            else if (String.IsNullOrEmpty(password))
            {
                ViewBag.userName = userName;
                ViewBag.password = password;
                ViewData["ThongBao"] = "Phải nhập mật khẩu";
                return View();
            }

            else
            {
                // Giả sử 'db' là context của database
                KHACHHANG kh = long_db.KHACHHANGs.SingleOrDefault(n => n.TaiKhoan == userName && n.MatKhau == password);

                // Kiểm tra kết quả
                if (kh != null)
                {
                    // Đăng nhập thành công
                    ViewBag.ThongBao = "Chúc mừng đăng nhập thành công";
                    // Lưu thông tin khách hàng vào Session
                    Session["TaiKhoan"] = kh;
                    if (remember == true)
                    {
                        // LƯU COOKIE

                        // Lưu Tên đăng nhập vào Cookie
                        Response.Cookies["userName"].Value = userName;
                        // Lưu Mật khẩu vào Cookie (LƯU Ý: Không nên lưu Mật khẩu vào Cookie vì lý do bảo mật)
                        Response.Cookies["password"].Value = password;

                        // Thiết lập thời gian hết hạn cho Cookie (1 ngày kể từ bây giờ)
                        Response.Cookies["userName"].Expires = DateTime.Now.AddDays(1);
                        Response.Cookies["password"].Expires = DateTime.Now.AddDays(1);
                    }
                    else
                    {
                        // XÓA COOKIE (nếu có)

                        // Đặt thời gian hết hạn trong quá khứ (-1 ngày) để trình duyệt xóa Cookie
                        Response.Cookies["userName"].Expires = DateTime.Now.AddDays(-1);
                        Response.Cookies["password"].Expires = DateTime.Now.AddDays(-1);
                    }
                    return RedirectToAction("Index", "HoPhiLong_SachOnline");

                }
                else
                {
                    // Đăng nhập thất bại
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
                }
            }

            return View();

        }
    }
}