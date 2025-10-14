using NguyenPhucMinhHuan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;


namespace NguyenPhucMinhHuan.Areas.Admin.Controllers
{
    public class ChuDeController : BaseController
    {
        // GET: Admin/ChuDe
        SachOnlineEntities1 db = new SachOnlineEntities1();
        public ActionResult Index(int? page, string sortOrder)
        {
            ViewBag.NameSortParam = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.IdSortParam = sortOrder == "Id" ? "id_desc" : "Id";
            return View();
        }
        [HttpGet]
        public JsonResult DsChuDe(int? page)
        {
            try
            {
                int pageSize = 10; // Số lượng mục mỗi trang
                int pageNumber = (page ?? 1);
                var dsCD = (from cd in db.CHUDEs
                            select new
                            {
                                MaCD = cd.MaCD,
                                TenCD = cd.TenChuDe
                            }).ToList();
                var pagedList = dsCD.ToPagedList(pageNumber, pageSize);

                return Json(new { code = 200, dsCD = dsCD,totalPages = pagedList.PageCount, msg = "Lấy danh sách chủ đề thành công" },
                JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = "Lấy danh sách chủ đề thất bại" + ex.Message },
                JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult Detail(int maCD)
        {
            try
            {
                var cd = (from s in db.CHUDEs
                          where (s.MaCD == maCD)
                          select new
                          {
                              MaCD = s.MaCD,
                              TenChuDe = s.TenChuDe
                          }).SingleOrDefault();
                //db.CHUDEs.SingleOrDefault(c> c.MaCD=maCD);
                return Json(new { code = 200, cd = cd, msg = "Lấy thông tin chủ đề thành công." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = "Lấy thông tin chủ đề thất bại." + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult AddChuDe(string strTenCD)
        {
            try
            {
                var cd = new CHUDE();
                cd.TenChuDe = strTenCD;
                db.CHUDEs.Add(cd);
                db.SaveChanges();
                return Json(new { code = 200, msg = "Thêm chủ đề thành công." },
                JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    code = 500,
                    msg = "Thêm chủ đề thất bại. Lỗi " +
                ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Update(int maCD, string strTenCD)
        {
            try
            {
                var cd = db.CHUDEs.SingleOrDefault(c => c.MaCD == maCD);
                cd.TenChuDe = strTenCD;
                db.SaveChanges();
                return Json(new { code = 200, msg = "Sửa chủ để thành công." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = "Sửa chủ đề thất bại. Lỗi " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Delete(int maCD)
        {
            try
            {
                var cd = db.CHUDEs.SingleOrDefault(c => c.MaCD == maCD);
                db.CHUDEs.Remove(cd);
                db.SaveChanges();
                return Json(new { code = 200, msg = "Xóa chủ để thành công." },
                JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = "Xóa chủ đề thất bại. Lỗi " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}