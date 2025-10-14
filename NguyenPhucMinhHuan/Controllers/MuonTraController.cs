using NguyenPhucMinhHuan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NguyenPhucMinhHuan.Controllers
{
    public class MuonTraController : Controller
    {
        // GET: MuonTra
        SachOnlineEntities1 db = new SachOnlineEntities1();

        // [GET] Mượn sách (xác nhận)
        public ActionResult XacNhanMuon(int id)
        {
            // Kiểm tra đăng nhập
            var khach = Session["TaiKhoan"] as KHACHHANG;
            if (khach == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            // Tìm sách
            var sach = db.SACHes.SingleOrDefault(s => s.MaSach == id);
            if (sach == null)
            {
                return HttpNotFound("Không tìm thấy sách.");
            }

            // Kiểm tra số lượng tồn
            if (sach.SoLuongTon <= 0)
            {
                TempData["ThongBao"] = "Sách đã hết, không thể mượn!";
                return RedirectToAction("Index", "NguyenPhucMinhHuan");
            }

            // Tạo phiếu mượn
            PhieuMuon pm = new PhieuMuon
            {
                MaKH = khach.MaKH,
                MaSach = sach.MaSach,
                NgayMuon = DateTime.Now,
                DaTra = false
            };
            db.PhieuMuons.Add(pm);

            // Trừ sách tồn
            sach.SoLuongTon--;

            db.SaveChanges();
            TempData["ThongBao"] = "Mượn sách thành công!";
            return RedirectToAction("LichSuMuon");
        }
        // Lịch sử mượn của người dùng
        public ActionResult LichSuMuon()
        {
            var khachHang = Session["TaiKhoan"] as KHACHHANG;
            if (khachHang == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            var danhSach = db.PhieuMuons
                .Where(p => p.MaKH == khachHang.MaKH)
                .OrderByDescending(p => p.NgayMuon)
                .ToList()
                .Select((pm, index) => new LichSuMuonViewModel
                {
                    Stt = index + 1,
                    TenSach = db.SACHes.FirstOrDefault(s => s.MaSach == pm.MaSach)?.TenSach ?? "Không tìm thấy",
                    NgayMuon = pm.NgayMuon,
                    NgayTra = pm.NgayTra
                })
                .ToList();

            return View(danhSach);
        }
    }
}