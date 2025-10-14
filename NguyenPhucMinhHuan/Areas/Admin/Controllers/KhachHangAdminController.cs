using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using PagedList.Mvc;
using System.Data.Entity.Validation;
using System.IO;
using NguyenPhucMinhHuan.Models;
using System.Data.Entity;


namespace NguyenPhucMinhHuan.Areas.Admin.Controllers
{
    public class KhachHangAdminController : Controller
    {
        SachOnlineEntities1 db = new SachOnlineEntities1();
        // GET: Admin/KhachHangAdmin
        public ActionResult IndexKH()
        {
            return View(db.KHACHHANGs.ToList());
        }

        [HttpGet]
        public ActionResult CreateKH()
        {
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult CreateKH(KHACHHANG kh)
        {
            try
            {
                try
                {
                    db.KHACHHANGs.Add(kh);
                    db.SaveChanges();
                    return RedirectToAction("IndexKH", "KhachHangAdmin", new { area = "Admin" });
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error saving to database: " + ex.Message);
                }

                if (!ModelState.IsValid)
                {
                    foreach (var modelError in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        System.Diagnostics.Debug.WriteLine("Validation error: " + modelError.ErrorMessage);
                    }
                }

            }
            catch (DbEntityValidationException ex)
            {
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        // Log or display the validation error details
                        System.Diagnostics.Debug.WriteLine("Property: " + validationError.PropertyName + " Error: " + validationError.ErrorMessage);
                    }
                }
            }

            // Reload dropdown lists in case of failure
            return View(kh);
        }

        [HttpGet]
        public ActionResult EditKH(int id)
        {
            var kh = db.KHACHHANGs.SingleOrDefault(n => n.MaKH == id);
            if (kh == null)
            {
                return RedirectToAction("Error", "Home"); // Or any appropriate error handling
            }
            return View(kh);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult EditKH(KHACHHANG model)
        {
            if (ModelState.IsValid)
            {
                var kh = db.KHACHHANGs.SingleOrDefault(n => n.MaKH == model.MaKH);
                if (kh == null)
                {
                    ModelState.AddModelError("", "Khách hàng không tìm thấy");
                    return View(model);
                }

                kh.HoTen = model.HoTen;
                kh.TaiKhoan = model.TaiKhoan;
                kh.MatKhau = model.MatKhau;
                kh.Email = model.Email;
                kh.DiaChi = model.DiaChi;
                kh.DienThoai = model.DienThoai;

                db.SaveChanges();
                return RedirectToAction("IndexKH");
            }
            return View(model);
        }

        public ActionResult DetailsKH(int id)
        {
            var kh = db.KHACHHANGs.SingleOrDefault(n => n.MaKH == id);
            if (kh == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(kh);
        }

        [HttpGet]
        public ActionResult DeleteKH(int id)
        {
            var kh = db.KHACHHANGs.SingleOrDefault(n => n.MaKH == id);
            if (kh == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(kh);
        }

        [HttpPost, ActionName("DeleteKH")]
        public ActionResult DeleteConfirm(int id, FormCollection f)
        {
            var kh = db.KHACHHANGs.SingleOrDefault(n => n.MaKH == id);
            if (kh == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            //Xóa kh
            db.KHACHHANGs.Remove(kh);
            db.SaveChanges();
            return RedirectToAction("IndexKH");
        }
    }
}