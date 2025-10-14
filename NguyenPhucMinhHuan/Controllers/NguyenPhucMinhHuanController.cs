using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NguyenPhucMinhHuan.Models;
using PagedList;

namespace NguyenPhucMinhHuan.Controllers
{
    public class NguyenPhucMinhHuanController : Controller
    {
        SachOnlineEntities1 db = new SachOnlineEntities1();
        // GET: NguyenPhucMinhHuan
        private List<SACH> LaySachMoi(int count)
        {
            return db.SACHes.OrderByDescending(a =>a.NgayCapNhat).Take(count).ToList();
        }
        private List<SACH> LaySachBanNhieu(int count)
        {
            return db.SACHes.OrderByDescending(a => a.SoLuongBan).Take(count).ToList();
        }
        public ActionResult Index(int? page)
        {
            int iSize = 6; // Số lượng sách mỗi trang
            int iPageNumber = (page ?? 1); // Trang hiện tại, mặc định là trang 1

            var listSachMoi = LaySachMoi(50); // Lấy tối đa 20 sách mới
            return View(listSachMoi.ToPagedList(iPageNumber, iSize));
        }
        [ChildActionOnly]
        public ActionResult PartialNav()
        {
            List<MENU> lst = db.MENUs.Where(m => m.ParentId == null).OrderBy(m => m.OrderNumber).ToList();
            int[] a = new int[lst.Count()];
            for (int i = 0; i < lst.Count; i++)
            {
                int id = lst[i].Id;
                List<MENU> l = db.MENUs.Where(m => m.ParentId == id).ToList();
                //List<MENU> 1 (from mn in data. MENUs where mn. ParentId == lst[i]. Id select mn).ToList();
                int k = l.Count();
                a[i] = k;
            }
            ViewBag.lst = a;
            return PartialView(lst);
        }
        [ChildActionOnly]
        public ActionResult LoadChildMenu(int parentId)
        {
            List<MENU> lst = new List<MENU>();
            lst = db. MENUs.Where(m => m.ParentId == parentId).OrderBy(m => m.OrderNumber).ToList();
            ViewBag.Count = lst.Count(); int[] a = new int[lst.Count()];
            for (int i = 0; i < lst.Count; i++)
            {
                int id = lst[i].Id;
                List < MENU > l = db.MENUs.Where(m => m.ParentId == id).ToList();
                int k = l.Count();
                a[i] = k;
            }
            ViewBag.lst = a;
            return PartialView("LoadChildMenu", lst);
        }
        public ActionResult TrangTin(string metatitle)
        {
            var tt = db.TRANGTINs.SingleOrDefault(t => t.MetaTitle == metatitle);
            if (tt == null)
            {
                return HttpNotFound("Không tìm thấy thông tin trang bạn yêu cầu.");
            }

            return View(tt);
        }
        public ActionResult ChuDePartial()
        {
            var chuDeList = db.CHUDEs.ToList();
            return PartialView("_ChuDePartial", chuDeList);
        }
        public ActionResult FooterPartial()
        {
            return PartialView("_FooterPartial");
        }
        public ActionResult NhaXuatBanPartial()
        {
            var chuDeList = db.NHAXUATBANs.ToList();
            return PartialView("_NhaXuatBanPartial", chuDeList);
        }
        public ActionResult _SachBanNhieuPartial()
        {
            var listLaySach = LaySachBanNhieu(6);
            return PartialView(listLaySach);
        }
        public ActionResult _SliderPartial()
        {
            return PartialView();
        }
        public ActionResult ChuDe() { 
            var cd = from c in db.CHUDEs select c;
            return PartialView(cd);
        }
        public ActionResult SachTheoChuDe(int id , int? page)
        {
            ViewBag.MaCD = id;

            int iSize = 2;
            int iPageNumber = (page ?? 1);
            //
            var kq = (from s in db.SACHes where s.MaCD == id select s).ToList();
            return View(kq.ToPagedList(iPageNumber, iSize));
        }
        public ActionResult sachtheonhaxuatban(int id, int? page)
        {
            ViewBag.MaNXB = id;

            int iSize = 2;
            int iPageNumber = (page ?? 1);
            //
            var kq = (from s in db.SACHes where s.MaNXB == id select s).ToList();
            return View(kq.ToPagedList(iPageNumber, iSize));
        }

        public ActionResult ChiTiet(int id)
        {
            var sach = db.SACHes.Include("COMMENTs.KHACHHANG").SingleOrDefault(s => s.MaSach == id);

            if (sach == null)
            {
                return HttpNotFound();
            }

            return View(sach); // Truyền sách và các bình luận vào view
        }
        public ActionResult BookDetail(int id)
        {
            var book = (from s in db.SACHes where s.MaSach == id select s).Single();
            return View("BookDetail", book);
        }
        public ActionResult LoginPartial()
        {
            return PartialView("_LoginPartial");
        }
        
    }
}