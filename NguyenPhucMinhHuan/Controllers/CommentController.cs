using NguyenPhucMinhHuan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace NguyenPhucMinhHuan.Controllers
{
    public class CommentController : Controller
    {
        public SachOnlineEntities1 db = new SachOnlineEntities1();
        // GET: Comment
        public ActionResult BinhLuan()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Create(int maSach)
        {
            ViewBag.MaSach = maSach;
            return View();
        }

        // POST: Lưu bình luận mới
        [HttpPost]
        public ActionResult Create(int MaSach, string Content, int? Rate)
        {
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            var khachHang = (KHACHHANG)Session["TaiKhoan"];

            var comment = new COMMENT
            {
                MaSach = MaSach,
                MaKH = khachHang.MaKH,
                Content = Content,
                Rate = Rate ?? 5, // Mặc định đánh giá là 5 nếu không có giá trị
                ParentId = null // Đây là bình luận gốc
            };

            db.COMMENTs.Add(comment);
            db.SaveChanges();

            return RedirectToAction("ChiTiet", "NguyenPhucMinhHuan", new { id = MaSach });
        }

        // POST: Bình luận trả lời
        [HttpPost]
        public ActionResult Reply(int MaSach, string Content, int parentId)
        {
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            var khachHang = (KHACHHANG)Session["TaiKhoan"];

            var reply = new COMMENT
            {
                MaSach = MaSach,
                MaKH = khachHang.MaKH,
                Content = Content,
                ParentId = parentId, 
                Rate = null 
            };

            db.COMMENTs.Add(reply);
            db.SaveChanges();

            return RedirectToAction("ChiTiet", "NguyenPhucMinhHuan", new { id = MaSach });
        }
        public ActionResult Delete(int id)
        {
            var comment = db.COMMENTs.Find(id);
            if (comment == null)
            {
                return HttpNotFound();
            }

            return View(comment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var comment = db.COMMENTs.Find(id);
            if (comment != null)
            {
                db.COMMENTs.Remove(comment);
                db.SaveChanges();
            }

            return RedirectToAction("ChiTiet", "NguyenPhucMinhHuan", new { id = comment.MaSach });
        }
    }
}