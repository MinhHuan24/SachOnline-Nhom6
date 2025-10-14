using NguyenPhucMinhHuan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NguyenPhucMinhHuan.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        // GET: Admin/Home
        SachOnlineEntities1 db = new SachOnlineEntities1();
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(FormCollection f)
        {
            //Gán các giá trị người dùng nhập liệu cho các biến
            var sTenDN = f["UserName"];
            var sMatKhau = f["Password"];
            
            //Gán giá trị cho đối tượng được tạo mới (ad)
            ADMIN ad = db.ADMINs.SingleOrDefault(n => n.TenDN == sTenDN && n.MatKhau== sMatKhau );
            if (ad != null)
            {
                Session["Admin"] = ad;
                Session["UserName"] = ad.TenDN;
                
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
            }
            return View();
        }
        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        public ActionResult Register(ADMIN newAdmin)
        {
            if (ModelState.IsValid)
            {
                var existingAdmin = db.ADMINs.SingleOrDefault(a => a.TenDN == newAdmin.TenDN);
                if (existingAdmin == null)
                {
                    db.ADMINs.Add(newAdmin);
                    db.SaveChanges();
                    ViewBag.Message = "Đăng kí thành công!";
                    return RedirectToAction("Login", "Home"); // Redirect to login page after successful registration
                }
                else
                {
                    ViewBag.Message = "Tên đăng nhập đã tồn tại!";
                }
            }
            return View(newAdmin);
        }
        public ActionResult Logout()
        {
            Session["Admin"] = null; // Xóa thông tin admin khỏi session
            return RedirectToAction("Login", "Home"); // Điều hướng đến trang đăng nhập
        }
    }
}