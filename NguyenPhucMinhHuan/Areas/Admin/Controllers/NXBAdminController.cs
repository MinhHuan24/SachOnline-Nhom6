using NguyenPhucMinhHuan.Models;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NguyenPhucMinhHuan.Areas.Admin.Controllers
{
    public class NXBAdminController : BaseController
    {
        SachOnlineEntities1 db = new SachOnlineEntities1();
        // GET: Admin/NXBAdmin
        public ActionResult Index(string sortOrder, int? page)
        {
            ViewBag.NameSortParam = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            var nxbList = db.NHAXUATBANs.AsQueryable();

            switch (sortOrder)
            {
                case "name_desc":
                    nxbList = nxbList.OrderByDescending(n => n.TenNXB);
                    break;
                default:
                    nxbList = nxbList.OrderBy(n => n.TenNXB);
                    break;
            }

            int pageSize = 10; 
            int pageNumber = (page ?? 1);
            return View(nxbList.ToPagedList(pageNumber, pageSize));
        }

        // GET: NXB/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: NXB/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NHAXUATBAN nxb)
        {
            if (ModelState.IsValid)
            {
                db.NHAXUATBANs.Add(nxb);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(nxb);
        }

        // GET: NXB/Edit/5
        public ActionResult Edit(int id)
        {
            // Tìm nhà xuất bản theo ID
            var nxb = db.NHAXUATBANs.SingleOrDefault(n => n.MaNXB == id);
            if (nxb == null)
            {
                return HttpNotFound(); // Trả về lỗi 404 nếu không tìm thấy
            }
            return View(nxb); // Trả về view với model nhà xuất bản
        }

        // POST: NXB/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(FormCollection f)
        {
            if (string.IsNullOrEmpty(f["MaNXB"]) || string.IsNullOrEmpty(f["TenNXB"]))
            {
                ModelState.AddModelError("", "Vui lòng cung cấp đầy đủ thông tin.");
                return View(); 
            }
            int MaNXB;
            if (!int.TryParse(f["MaNXB"], out MaNXB))
            {
                ModelState.AddModelError("", "Mã nhà xuất bản không hợp lệ.");
                return View(); 
            }
            NHAXUATBAN nxb = db.NHAXUATBANs.SingleOrDefault(n => n.MaNXB == MaNXB);
            if (nxb == null)
            {
                return HttpNotFound(); 
            }
            nxb.TenNXB = f["TenNXB"];
            db.SaveChanges();
            return RedirectToAction("Index", "NXBAdmin");
        }

        // GET: NXB/Delete/5
        public ActionResult Delete(int id)
        {
            var nxb = db.NHAXUATBANs.Find(id);
            if (nxb == null)
            {
                return HttpNotFound();
            }
            return View(nxb);
        }

        // POST: NXB/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var nxb = db.NHAXUATBANs.Find(id);
            db.NHAXUATBANs.Remove(nxb);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}