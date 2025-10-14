using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using NguyenPhucMinhHuan.Models;

namespace NguyenPhucMinhHuan.Controllers
{
    public class NhaXuatBanController : Controller
    {
        SachOnlineEntities1 db = new SachOnlineEntities1();
        // GET: NhaXuatBan
        public ActionResult IndexNXB()
        {
            return View (db.NHAXUATBANs.ToList());
        }
        public ActionResult ChiTietNXB()
        {
            int maNXB = int.Parse(Request["id"]);
            var kq = db.NHAXUATBANs.Where(n => n.MaNXB == maNXB).SingleOrDefault();
            return View(kq);
        }
        [HttpGet] //select thong tin hien len
        public ActionResult SuaNXB(int id)
        {
            //int maNXB = int.Parse(Request["id"]);
            var kq = db.NHAXUATBANs.Where(n => n.MaNXB == id).SingleOrDefault();
            return View(kq);
        }
        [HttpPost] // lay thong tin tu form hien len
        public ActionResult SuaNXB(FormCollection f)
        {
            int maNXB = int.Parse(f["MaNXB"]);
            NHAXUATBAN kq = db.NHAXUATBANs.Where(n => n.MaNXB == maNXB).SingleOrDefault();
            kq.TenNXB = f["TenNXB"];
            kq.DiaChi = f["DiaChi"];
            kq.DienThoai = f["DienThoai"];
            db.SaveChanges();
            return RedirectToAction("IndexNXB","NhaXuatBan");
        }
       
        [HttpGet] //select thong tin hien len
        public ActionResult ThemNXB()
        {
            return View();
        }
        [HttpPost] // lay thong tin tu form hien len
        public ActionResult ThemNXB(FormCollection f)
        {
            NHAXUATBAN nxb = new NHAXUATBAN();
            // gán thuộc tính cho nxb
            nxb.TenNXB = f["TenNXB"];
            nxb.DiaChi = f["DiaChi"];
            nxb.DienThoai = f["DienThoai"];
            db.NHAXUATBANs.Add(nxb);
            db.SaveChanges();

            return View();

        }


    }
}