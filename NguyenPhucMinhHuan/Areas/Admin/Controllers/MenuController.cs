using NguyenPhucMinhHuan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NguyenPhucMinhHuan.Areas.Admin.Controllers
{
    public class MenuController : BaseController
    {
        SachOnlineEntities1 db = new SachOnlineEntities1();
        // GET: Admin/Menu
        public ActionResult Index()
        {
            var listMenu = db.MENUs.Where(m => m.ParentId == null).OrderBy(m => m.OrderNumber).ToList();
            int[] a = new int[listMenu.Count()];
            for (int i = 0; i < listMenu.Count(); i++)
            {
                int id = listMenu[i].Id;
                var l = db.MENUs.Where(m => m.ParentId == id);
                int k = l.Count();
                a[i] = k;
            }
            ViewBag.lst = a;
            List<CHUDE> cd = db.CHUDEs.ToList();
            ViewBag.Chude = cd;
            List<TRANGTIN> tt = db.TRANGTINs.ToList();
            ViewBag.Trangtin = tt;
            return View(listMenu);
        }
        [ChildActionOnly]
        public ActionResult ChildMenu(int parentId)
        {
            List<MENU> lst = new List<MENU>();
            lst = db.MENUs.Where(m => m.ParentId == parentId).OrderBy(m => m.OrderNumber).ToList();
            ViewBag.Count = lst.Count();
            int[] a = new int[lst.Count()];
            for (int i = 0; i < lst.Count; i++)
            {
                int id = lst[i].Id;
                var l = db.MENUs.Where(m => m.ParentId == id);
                int k = l.Count();
                a[i] = k;
            }
            ViewBag.lst = a;
            return PartialView("ChildMenu", lst);
        }
        public ActionResult ChildMenu1(int parentId)
        {
            List<MENU> lst = new List<MENU>();
            lst = db.MENUs.Where(m => m.ParentId == parentId).OrderBy(m => m.OrderNumber).ToList();
            ViewBag.Count = lst.Count();
            int[] a = new int[lst.Count()];
            for (int i = 0; i < lst.Count; i++)
            {
                int id = lst[i].Id;
                var l = db.MENUs.Where(m => m.ParentId == id);
                int k = l.Count();
                a[i] = k;
            }
            ViewBag.lst = a;
            return PartialView("ChildMenu1", lst);
        }
        [HttpPost]
        public ActionResult AddMenu(FormCollection f)
        {
            if (!String.IsNullOrEmpty(f["ThemChuDe"]))
            {
                MENU m = new MENU();
                int maCD = int.Parse(f["MaCD"].ToString());
                var cd = db.CHUDEs.Where(c => c.MaCD == maCD).SingleOrDefault();

                m.MenuName = cd.TenChuDe;
                m.MenuLink = "sach-theo-chu-de-" + cd.MaCD;

                if (!String.IsNullOrEmpty(f["ParentID"]))
                {
                    m.ParentId = int.Parse(f["ParentID"]);
                }
                else
                {
                    m.ParentId = null;
                }

                m.OrderNumber = int.Parse(f["Number"]);

                List<MENU> l = null;
                if (m.ParentId == null)
                {
                    l = db.MENUs.Where(k => k.ParentId == null && k.OrderNumber == m.OrderNumber).ToList();
                }
                else
                {
                    l = db.MENUs.Where(k => k.ParentId == m.ParentId && k.OrderNumber >= m.OrderNumber).ToList();
                }

                for (int i = 0; i < l.Count; i++)
                {
                    l[i].OrderNumber++;
                }

                db.MENUs.Add(m);
                db.SaveChanges();
            }
            else if (!String.IsNullOrEmpty(f["ThemTrang"]))
            {
                MENU m = new MENU();
                int maTT = int.Parse(f["MaTT"].ToString());
                var trang = db.TRANGTINs.Where(c => c.MaTT == maTT).SingleOrDefault();
                m.MenuName = trang.TenTrang;
                m.MenuLink = trang.MetaTitle;
                if (!String.IsNullOrEmpty(f["ParentID"]))
                {
                    m.ParentId = int.Parse(f["ParentID"]);
                }
                else
                {
                    m.ParentId = null;
                }
                m.OrderNumber = int.Parse(f["Number1"]);

                List<MENU> l = null;
                if (m.ParentId == null)
                {
                    l = db.MENUs.Where(k => k.ParentId == null && k.OrderNumber >= m.OrderNumber).ToList();
                }
                else
                {
                    l = db.MENUs.Where(k => k.ParentId == m.ParentId && k.OrderNumber >= m.OrderNumber).ToList();
                }
                for (int i = 0; i < l.Count; i++)
                {
                    l[i].OrderNumber++;
                }
                db.MENUs.Add(m);
                db.SaveChanges();
            }
            else if (!String.IsNullOrEmpty(f["ThemLink"]))
            {
                MENU m = new MENU();

                m.MenuName = f["TenMenu"];
                m.MenuLink = f["Link"];

                if (!String.IsNullOrEmpty(f["ParentID"]))
                {
                    m.ParentId = int.Parse(f["ParentID"]);
                }
                else
                {
                    m.ParentId = null;
                }

                m.OrderNumber = int.Parse(f["Number2"]);
                List<MENU> l = null;
                if (m.ParentId == null)
                {
                    l = db.MENUs.Where(k => k.ParentId == null && k.OrderNumber == m.OrderNumber).ToList();
                }
                else
                {
                    l = db.MENUs.Where(k => k.ParentId == m.ParentId && k.OrderNumber == m.OrderNumber).ToList();
                }

                for (int i = 0; i < l.Count; i++)
                {
                    l[i].OrderNumber++;
                }

                db.MENUs.Add(m);
                db.SaveChanges();
            }
            return Redirect("~/Admin/Menu/Index");
        }
        [HttpPost]
        public JsonResult Delete(int id)
        {
            List<MENU> submn = db.MENUs.Where(m => m.ParentId == id).ToList();
            if (submn.Count() > 0)
            {
                return Json(new { code = 500, msg = "Còn menu con, không xóa được!" }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var mn = db.MENUs.SingleOrDefault(m => m.Id == id);
                List<MENU> l = null;
                if (mn.ParentId == null)
                {
                    l = db.MENUs.Where(k => k.ParentId == null && k.OrderNumber > mn.OrderNumber).ToList();
                }
                else
                {
                    l = db.MENUs.Where(k => k.ParentId == mn.ParentId && k.OrderNumber > mn.OrderNumber).ToList();
                }
                for (int i = 0; i < l.Count; i++)
                {
                    l[i].OrderNumber--;
                }
                db.MENUs.Remove(mn);
                db.SaveChanges();
                return Json(new { code = 200, msg = "Xóa thành công!" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public ActionResult Update(int id)
        {
            try
            {
                var mn = (from m in db.MENUs
                          where m.Id == id
                          select new
                          {
                              Id = m.Id,
                              MenuName = m.MenuName,
                              MenuLink = m.MenuLink,
                              OrderNumber = m.OrderNumber
                          }).SingleOrDefault();
                return Json(new { code = 200, mn = mn, msg = "Lấy thông tin thành công!" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = "Lấy thông tin thất bại!!! " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public ActionResult Update(int id, string strTenMenu, string strLink, int STT)
        {
            try
            {
                var mn = db.MENUs.SingleOrDefault(m => m.Id == id);
                List<MENU> l = null;
                if (STT < mn.OrderNumber)
                {
                    if (mn.ParentId == null)
                        l = db.MENUs.Where(m => m.ParentId == null && m.OrderNumber >= STT && m.OrderNumber < mn.OrderNumber).ToList();
                    else
                        l = db.MENUs.Where(m => m.ParentId == mn.ParentId && m.OrderNumber >= STT && m.OrderNumber < mn.OrderNumber).ToList();
                    for (int i = 0; i < l.Count; i++)
                    {
                        l[i].OrderNumber++;
                    }
                }
                else if (STT > mn.OrderNumber)
                {
                    if (mn.ParentId == null)
                        l = db.MENUs.Where(m => m.ParentId == null && m.OrderNumber > mn.OrderNumber && m.OrderNumber <= STT).ToList();
                    else
                        l = db.MENUs.Where(m => m.ParentId == mn.ParentId && m.OrderNumber > mn.OrderNumber && m.OrderNumber <= STT).ToList();
                    for (int i = 0; i < l.Count; i++)
                    {
                        l[i].OrderNumber--;
                    }
                }
                mn.MenuLink = strLink;
                mn.MenuName = strTenMenu;
                mn.OrderNumber = STT;
                db.SaveChanges();
                return Json(new { code = 200, msg = "Cập nhật thành công!" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = "Cập nhật thất bại!!! " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}