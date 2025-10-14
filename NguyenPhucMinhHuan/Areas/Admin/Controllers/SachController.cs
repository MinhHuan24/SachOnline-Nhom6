using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NguyenPhucMinhHuan.Models;
using PagedList;
using PagedList.Mvc;
using System.Data.Entity.Validation;
using System.IO;

namespace NguyenPhucMinhHuan.Areas.Admin.Controllers
{
    public class SachController : BaseController
    {

        SachOnlineEntities1 db = new SachOnlineEntities1();
        // GET: Admin/Sach
      
        // GET: Admin/Sach
        public ActionResult Index(int? page)
        {
            int iPageNum = (page ?? 1);
            int iPageSize = 7;
            return View(db.SACHes.ToList().OrderBy(n => n.MaSach).ToPagedList(iPageNum, iPageSize));
        }

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe");
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB");

            // Return the view with the empty model to render the form
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(SACH sach, HttpPostedFileBase fFileUpload)
        {
            try
            {
                // Check if the uploaded file exists
                if (fFileUpload != null && fFileUpload.ContentLength > 0)
                {
                    string path = Path.Combine(Server.MapPath("~/Images"), Path.GetFileName(fFileUpload.FileName));
                    fFileUpload.SaveAs(path);
                    sach.AnhBia = fFileUpload.FileName;
                }

                else
                {
                    ViewBag.ThongBao = "Vui lòng chọn ảnh bìa!";
                    ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe");
                    ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB");
                    return View(sach);
                }

                try
                {
                    db.SACHes.Add(sach);
                    db.SaveChanges();
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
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
                if (!Directory.Exists(Server.MapPath("~/Images")))
                {
                    Directory.CreateDirectory(Server.MapPath("~/Images"));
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
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe");
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB");
            return View(sach);
        }

        public ActionResult Details(int id)
        {
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(sach);
        }
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe", sach.MaCD);
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB", sach.MaNXB);
            return View(sach);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(SACH sach, HttpPostedFileBase fFileUpload)
        {
            // Load lại danh sách dropdown
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList().OrderBy(n => n.TenChuDe), "MaCD", "TenChuDe", sach.MaCD);
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList().OrderBy(n => n.TenNXB), "MaNXB", "TenNXB", sach.MaNXB);

            if (!ModelState.IsValid)
            {
                return View(sach);
            }

            var sachUpdate = db.SACHes.SingleOrDefault(n => n.MaSach == sach.MaSach);
            if (sachUpdate == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            try
            {
                // Nếu người dùng upload ảnh mới
                if (fFileUpload != null && fFileUpload.ContentLength > 0)
                {
                    string path = Path.Combine(Server.MapPath("~/Images"), Path.GetFileName(fFileUpload.FileName));
                    fFileUpload.SaveAs(path);
                    sachUpdate.AnhBia = fFileUpload.FileName;
                }

                // Cập nhật các thông tin khác
                sachUpdate.TenSach = sach.TenSach;
                sachUpdate.MoTa = sach.MoTa;
                sachUpdate.GiaBan = sach.GiaBan;
                sachUpdate.NgayCapNhat = sach.NgayCapNhat;
                sachUpdate.SoLuongTon = sach.SoLuongTon;
                sachUpdate.MaCD = sach.MaCD;
                sachUpdate.MaNXB = sach.MaNXB;

                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (DbEntityValidationException ex)
            {
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        System.Diagnostics.Debug.WriteLine("Property: " + validationError.PropertyName + " Error: " + validationError.ErrorMessage);
                    }
                }
            }

            return View(sach);
        }

    }
}