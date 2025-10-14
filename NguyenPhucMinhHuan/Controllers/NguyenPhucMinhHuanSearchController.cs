using NguyenPhucMinhHuan.Models;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Linq.Dynamic;
using System.Linq.Expressions;

namespace NguyenPhucMinhHuan.Controllers
{
    public class NguyenPhucMinhHuanSearchController : Controller
    {
        SachOnlineEntities1 db = new SachOnlineEntities1();
        // GET: NguyenPhucMinhHuanSearch
        [HttpGet]
        public ActionResult Search(string strSearch = (""))
        {
            ViewBag.strSearch = strSearch;
            if (!string.IsNullOrEmpty(strSearch))
            {
                var kq = from s in db.SACHes
                         where
                s.TenSach.Contains(strSearch) ||
                s.MoTa.Contains(strSearch) ||
                s.CHUDE.TenChuDe.Contains(strSearch) ||
                s.NHAXUATBAN.TenNXB.Contains(strSearch)
                         select s;

                return View(kq);
            }
            return View();
        }
        public ActionResult SearchPhanTrang(int? page, string strSearch = (""))
        {
            ViewBag.strSearch = strSearch;
            if (!string.IsNullOrEmpty(strSearch))
            {
                int ipage = (page ?? 1);
                int isize = 4;
                var kq = (from s in db.SACHes
                          where s.TenSach.Contains(strSearch)
                    || s.MoTa.Contains(strSearch)
                          select s).ToList();
                return View(kq.ToPagedList(ipage, isize));
            }
            return View();
        }
        public ActionResult SearchPhanTrangSapXep(int? page, string sortProperty, string sortOrder = "", string strSearch = null)
        {
            ViewBag.Search = strSearch;
            if (!string.IsNullOrEmpty(strSearch))
            {
                int iSize = 3;
                int iPageNumber = (page ?? 1);
                if (sortOrder == "") ViewBag.SortOrder = "desc";
                if (sortOrder == "desc") ViewBag.SortOrder = "";
                if (sortOrder == "") ViewBag.SortOrder = "asc";
                if (String.IsNullOrEmpty(sortProperty))
                    sortProperty = "TenSach";
                ViewBag.SortProperty = sortProperty;
                var kq = from s in db.SACHes where s.TenSach.Contains(strSearch) || s.MoTa.Contains(strSearch) select s;
                kq = kq.OrderBy(sortProperty + " " + sortOrder);
                return View(kq.ToPagedList(iPageNumber, iSize));
            }
            return View();
        }
        public ActionResult SearchPhanTrangTuyChon(int? size, int? page, string strSearch = "")
        {
            //1 List để lấy nguồn cho Combobox chọn số lượng sản phẩm
            List<SelectListItem> items = new List<SelectListItem>();
            items.Add(new SelectListItem { Text = "3", Value = "3" });
            items.Add(new SelectListItem { Text = "5", Value = "5" });
            items.Add(new SelectListItem { Text = "10", Value = "10" });
            items.Add(new SelectListItem { Text = "20", Value = "20" });
            items.Add(new SelectListItem { Text = "25", Value = "25" });
            items.Add(new SelectListItem { Text = "50", Value = "50" });
            //1.1 Giữ trạng thái kích thước trang được chọn trên DropDownList
            foreach (var item in items)
            {
                if (item.Value == size.ToString()) item.Selected = true;
            }
            //1.2. Tạo các biến ViewBag 
            ViewBag.size = items; // ViewBag DropDownList
            ViewBag.currentSize = size; // tạo biến kích thước trang hiện tại
            ViewBag.Search = strSearch;
            int iSize = (size ?? 3); //Mặc định 3 item trên 1 page
            int iPageNumber = (page ?? 1);
            if (!string.IsNullOrEmpty(strSearch))
            {
                var kq = (from s in db.SACHes where s.TenSach.Contains(strSearch) || s.MoTa.Contains(strSearch) select s).ToList();
                return View(kq.ToPagedList(iPageNumber, iSize));
            }

            return View();
        }
        public ActionResult Group()
        {
            var kq = db.SACHes.GroupBy(s => s.MaCD);
            return View(kq);
        }
        public ActionResult ThongKe()
        {
            var kq = from s in db.SACHes
                     join cd in db.CHUDEs on s.MaCD equals cd.MaCD
                     group s by new { cd.MaCD, cd.TenChuDe } into g
                     select new ReportInfo
                     {
                         Id = g.Key.MaCD.ToString(),
                         Name = g.Key.TenChuDe,
                         Count = g.Count(),
                         Sum = g.Sum(n => n.SoLuongBan),
                         Max = g.Max(n => n.SoLuongBan),
                         Min = g.Min(n => n.SoLuongBan),
                         Avg = g.Average(n => (decimal?)n.SoLuongBan) ?? 0
                     };
            return View(kq);
        }
        public ActionResult SearchTheoDanhMuc(string strSearch = null, int maCD = 0)
        {
            ViewBag.Search = strSearch;
            var kq = db.SACHes.AsQueryable();

            if (!string.IsNullOrEmpty(strSearch))
            {
                kq = kq.Where(s => s.TenSach.Contains(strSearch) ||
                                   s.CHUDE.TenChuDe.Contains(strSearch) ||
                                   s.NHAXUATBAN.TenNXB.Contains(strSearch));
            }

            if (maCD != 0)
            {
                kq = kq.Where(s => s.MaCD == maCD);
            }

            ViewBag.MaCD = new SelectList(db.CHUDEs, "MaCD", "TenChuDe");
            return View(kq.ToList());
        }
    }
}