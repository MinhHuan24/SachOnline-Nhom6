using NguyenPhucMinhHuan.Models; 
using System;
using System.Collections.Generic;
using System.Data.Entity; 
using System.Linq;
using System.Threading.Tasks; 
using System.Web;
using System.Web.Mvc;
using PagedList;
namespace NguyenPhucMinhHuan.Areas.Admin.Controllers
{
    public class DonHangController : Controller
    {
        SachOnlineEntities1 db = new SachOnlineEntities1();
        // GET: Admin/DonHang
        // Action để hiển thị danh sách đơn hàng
        // GET: Admin/DonHang
        public ActionResult Index(int? page)
        {
            // Lấy tất cả đơn hàng từ database
            // Sử dụng .Include để tải thông tin Khách hàng cùng lúc (nếu bạn muốn hiển thị tên KH)
            // db.DONDATHANGs là tên DbSet tương ứng với bảng DONDATHANG trong DbContext của bạn
            var donHangs = db.DONDATHANGs.Include(dh => dh.KHACHHANG); // Sử dụng tên Navigation Property trong Model DONDATHANG.cs

            // Tùy chọn: Phân trang danh sách đơn hàng
            int pageSize = 10; // Số lượng đơn hàng mỗi trang
            int pageNumber = (page ?? 1); // Số trang hiện tại, mặc định là 1

            // Trả về danh sách đơn hàng đã được phân trang đến View
            return View(donHangs.OrderByDescending(dh => dh.MaDonHang).ToPagedList(pageNumber, pageSize));
        }

        // Action để hiển thị chi tiết đơn hàng
        // GET: Admin/DonHang/Details/5
        public ActionResult Details(int? id) // id là MaDonHang
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            // Tìm đơn hàng theo MaDonHang
            // Sử dụng .Include để tải thông tin Khách hàng và ChiTietDatHang, sau đó tải thông tin Sách từ ChiTietDatHang
            var donHang = db.DONDATHANGs
                            .Include(dh => dh.KHACHHANG) // Tải thông tin Khách hàng
                            .Include(dh => dh.CHITIETDATHANGs.Select(ct => ct.SACH)) // Tải Chi tiết đơn hàng và thông tin Sách trong mỗi chi tiết
                            .SingleOrDefault(dh => dh.MaDonHang == id); // Tìm đơn hàng theo ID

            if (donHang == null)
            {
                return HttpNotFound(); // Trả về lỗi 404 nếu không tìm thấy đơn hàng
            }

            return View(donHang); // Truyền đơn hàng đến View chi tiết
        }

        // Action để hiển thị form chỉnh sửa trạng thái đơn hàng
        // GET: Admin/DonHang/Edit/5
        public ActionResult Edit(int? id) // id là MaDonHang
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            var donHang = db.DONDATHANGs.Find(id); // Tìm đơn hàng theo ID
            if (donHang == null)
            {
                return HttpNotFound(); // Trả về lỗi 404 nếu không tìm thấy đơn hàng
            }

            // Bạn có thể tạo một list trạng thái để hiển thị trong dropdown list trên View
            // Ví dụ: ViewBag.TinhTrangList = new SelectList(new List<string> { "Chờ xác nhận", "Đang xử lý", "Đang giao", "Đã giao", "Đã hủy" });
            // Hoặc nếu bạn có bảng TRANGTHAIGIAOHANG trong DB, hãy tải dữ liệu từ đó

            return View(donHang); // Truyền đơn hàng đến View chỉnh sửa
        }

        // Action xử lý dữ liệu gửi lên từ form chỉnh sửa trạng thái
        // POST: Admin/DonHang/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken] // Nên thêm để chống tấn công CSRF
        public ActionResult Edit([Bind(Include = "MaDonHang,DaThanhToan,TinhTrangGiaoHang")] DONDATHANG donHang)
        {
            if (ModelState.IsValid)
            {
                // Tìm đơn hàng gốc trong database để cập nhật
                var donHangToUpdate = db.DONDATHANGs.Find(donHang.MaDonHang);

                if (donHangToUpdate == null)
                {
                    return HttpNotFound(); // Đơn hàng không tồn tại
                }

                // Cập nhật các thuộc tính được phép chỉnh sửa
                donHangToUpdate.DaThanhToan = donHang.DaThanhToan;
                donHangToUpdate.TinhTrangGiaoHang = donHang.TinhTrangGiaoHang;

                // db.Entry(donHang).State = EntityState.Modified; // Cách khác để đánh dấu là đã chỉnh sửa (cần cẩn thận nếu không dùng Bind)
                db.SaveChanges(); // Lưu thay đổi vào database

                return RedirectToAction("Index"); // Chuyển hướng về trang danh sách đơn hàng
            }

            // Nếu ModelState không hợp lệ, quay lại View chỉnh sửa với dữ liệu đã nhập
            // Bạn có thể cần load lại ViewBag.TinhTrangList ở đây nếu có sử dụng
            return View(donHang);
        }


        // Action để hiển thị xác nhận xóa đơn hàng
        // GET: Admin/DonHang/Delete/5
        public ActionResult Delete(int? id) // id là MaDonHang
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            // Tìm đơn hàng theo MaDonHang
            // Sử dụng .Include để hiển thị thông tin khách hàng và tổng tiền (nếu cần tính)
            var donHang = db.DONDATHANGs
                            .Include(dh => dh.KHACHHANG)
                            // .Include(dh => dh.CHITIETDATHANGs) // Tải chi tiết nếu muốn hiển thị tổng tiền
                            .SingleOrDefault(dh => dh.MaDonHang == id);

            if (donHang == null)
            {
                return HttpNotFound(); // Trả về lỗi 404 nếu không tìm thấy đơn hàng
            }

            return View(donHang); // Truyền đơn hàng đến View xác nhận xóa
        }

        // Action xử lý việc xóa đơn hàng
        // POST: Admin/DonHang/Delete/5
        [HttpPost, ActionName("Delete")] // Đặt tên Action method là DeleteConfirmed để tránh trùng tên GET Delete
        [ValidateAntiForgeryToken] // Nên thêm để chống tấn công CSRF
        public ActionResult DeleteConfirmed(int id) // id là MaDonHang
        {
            // Tìm đơn hàng cần xóa
            var donHang = db.DONDATHANGs.Find(id);

            if (donHang == null)
            {
                return HttpNotFound(); // Đơn hàng không tồn tại
            }

            // !!! LƯU Ý QUAN TRỌNG VỀ XÓA ĐƠN HÀNG !!!
            // Nếu bạn muốn xóa cả ChiTietDatHang liên quan khi xóa DonDatHang,
            // bạn cần đảm bảo mối quan hệ trong Entity Framework đã được cấu hình CASCADE ON DELETE
            // HOẶC bạn phải xóa các ChiTietDatHang liên quan trước khi xóa DonDatHang.
            // Cách an toàn hơn thường là không xóa vĩnh viễn mà chỉ đánh dấu đơn hàng là "Đã hủy"

            // Cách xóa ChiTietDatHang trước:
            var chiTietDonHang = db.CHITIETDATHANGs.Where(ct => ct.MaDonHang == id).ToList();
            db.CHITIETDATHANGs.RemoveRange(chiTietDonHang); // Xóa tất cả chi tiết của đơn hàng này

            db.DONDATHANGs.Remove(donHang); // Xóa đơn hàng
            db.SaveChanges(); // Lưu thay đổi

            return RedirectToAction("Index"); // Chuyển hướng về trang danh sách đơn hàng sau khi xóa
        }


        // Đừng quên Dispose DbContext khi Controller kết thúc
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}