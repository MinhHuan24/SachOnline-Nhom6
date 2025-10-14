using NguyenPhucMinhHuan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Configuration;

namespace NguyenPhucMinhHuan.Controllers
{
    public class GioHangController : Controller
    {
        SachOnlineEntities1 db = new SachOnlineEntities1();
        // GET: GioHang
        public ActionResult Index()
        {
            return View();
        }
        private bool SendEmail(string toEmail, string tenkh, double tongtien, int tongsoluong)
        {
            List<GioHang> lstGioHang = LayGioHang();
            var fromEmail = "2224802010191@student.tdmu.edu.vn";
            var fromPassword = "edms uphs xnlf ofmk";
            var body = $@"
            <!DOCTYPE html>
            <html lang='en'>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <style>
                    body {{
                        font-family: Arial, sans-serif;
                        background-color: #f4f4f4;
                        color: #333;
                        padding: 20px;
                    }}
                    h4 {{
                        color: #0056b3;
                    }}
                    table {{
                        width: 100%;
                        border-collapse: collapse;
                        margin-top: 20px;
                    }}
                    th, td {{
                        border: 1px solid #ddd;
                        text-align: center;
                        padding: 10px;
                    }}
                    th {{
                        background-color: #007bff;
                        color: white;
                        font-weight: bold;
                    }}
                    tr:nth-child(even) {{
                        background-color: #f2f2f2;
                    }}
                    tr:hover {{
                        background-color: #ddd;
                    }}
                    .footer {{
                        margin-top: 20px;
                        font-size: 14px;
                        text-align: center;
                        color: #777;
                    }}
                </style>
            </head>
            <body>
                <h4>Cảm ơn {tenkh} đã đặt sách tại cửa hàng SachOnline của chúng tôi!</h4>
                <h4>Sau đây là thông tin đơn hàng bạn đã đặt:</h4>
                <table>
                    <tr>
                        <td>Mã Sách</td>
                        <td>Tên Sách</td>
                        <td>Số Lượng</td>
                        <td>Đơn Giá</td>
                        <td>Thành Tiền</td>
                    </tr>";

                        foreach (var item in lstGioHang)
                        {
                            body += $@"
                    <tr>
                        <td><b>{item.iMaSach}</b></td>
                        <td>{item.sTenSach}</td>
                        <td>{item.iSoLuong}</td>
                        <td>{item.dDonGia:#,##0} VND</td>
                        <td>{item.dThanhTien:#,##0} VND</td>
                    </tr>";
                        }

                        // Append totals row
                        body += $@"
                </table>
                <h4>Tổng số lượng: {tongsoluong:#,##0}</h4>
                <h4>Tổng tiền: {tongtien:#,##0} VND</h4>
                <h4>Đơn hàng sẽ được nhanh chóng giao tới bạn! Xin cảm ơn!</h4>
                <div class='footer'>Cảm ơn bạn đã tin tưởng và ủng hộ chúng tôi!</div>
            </body>
            </html>";

            // Cấu hình SMTP trong controller
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(fromEmail, fromPassword),
                EnableSsl = true
            };

            // Tạo và gửi email
            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromEmail),
                Subject = "Xác nhận đơn hàng",
                Body = body,
                IsBodyHtml = true, // Nếu bạn muốn gửi mail dạng HTML
            };

            mailMessage.To.Add(toEmail);
            try
            {
                smtpClient.Send(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                // Xử lý lỗi nếu việc gửi mail thất bại
                ViewBag.Message = $"Đã xảy ra lỗi khi gửi email: {ex.Message}";
                return false;
            }

        }
        public List<GioHang> LayGioHang()
        {
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang == null)
            {
                lstGioHang = new List<GioHang>();
                Session["GioHang"] = lstGioHang;
            }
            return lstGioHang;
        }
        public ActionResult ThemGioHang(int id, string url)
        {
            //Lấy giỏ hàng hiện tại
            List <GioHang> lstCart = LayGioHang();
            //Kiểm tra nếu sản phẩm chưa có trong giỏ thì thêm vào, nếu đã có thì tăng số lượng
            GioHang sp = lstCart.Find(n => n.iMaSach == id);
            if (sp == null)
            {
                sp = new GioHang(id);
                lstCart.Add(sp);
            }
            else
            {
                sp.iSoLuong++;
            }
            return Redirect(url);
        }
        private int TongSoLuong()
        {
            int iTongSoLuong = 0;
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang != null)
            {
                iTongSoLuong = lstGioHang.Sum(n => n.iSoLuong);
            }
            return iTongSoLuong;

        }
        private double TongTien()
        {
            double dTongTien = 0;
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang != null)
            {
                dTongTien = lstGioHang.Sum(n => n.dThanhTien);
            }
            return dTongTien;

        }
        public ActionResult GioHang()
        {
            List<GioHang> lstGioHang = LayGioHang();
            if (lstGioHang.Count == 0)
            {
                return RedirectToAction("Index", "NguyenPhucMinhHuan");
            }
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return View(lstGioHang);
        }
        public ActionResult GioHangPartial()
        {
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return PartialView();
        }
        public ActionResult XoaSPKhoiGioHang(int iMaSach)
        {
            List<GioHang> lstGioHang = LayGioHang();
            //Kiem tra Sach da co trong Session["GioHang"]
            GioHang sp = lstGioHang.SingleOrDefault(n => n.iMaSach == iMaSach);
            //Xóa sp khỏi giỏ hàng
            if (sp != null)
            {
                lstGioHang.RemoveAll(n => n.iMaSach == iMaSach);
                if (lstGioHang.Count == 0)
                {
                    return RedirectToAction("Index", "NguyenPhucMinhHuan");
                }
            }
            return RedirectToAction("GioHang");
        }

        public ActionResult CapNhatGioHang(int iMaSach, FormCollection f)
        {
            List<GioHang> lstGioHang = LayGioHang();
            GioHang sp = lstGioHang.SingleOrDefault(n => n.iMaSach == iMaSach);
            //Nếu tồn tại thì cho sửa số lượng
            if (sp != null)
            {
                sp.iSoLuong = int.Parse(f["txtSoLuong"].ToString());
            }
            return RedirectToAction("GioHang");
        }
        public ActionResult XoaGioHang()
        {
            List<GioHang> lstGioHang = LayGioHang();
            lstGioHang.Clear();
            return RedirectToAction("Index", "NguyenPhucMinhHuan");
        }
        [HttpGet]
        public ActionResult DatHang()
        {
            //Kiểm tra đăng nhập chưa
            if (Session["TaiKhoan"] == null || Session["TaiKhoan"].ToString() == "")
            {
                return RedirectToAction("DangNhap", "User");
            }
            //Kiểm tra có hàng trong giỏ chưa
            if (Session["GioHang"] == null)
            {
                return RedirectToAction("Index", "NguyenPhucMinhHuan");
            }
            //Lấy hàng từ Session
            List<GioHang> lstGioHang = LayGioHang();
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return View(lstGioHang);
        }

        [HttpPost]
        public ActionResult DatHang(FormCollection f)
        {
            List<GioHang> lstGioHang = LayGioHang(); //Hám trả về giỏ hàng
            ViewBag.TongSoLuong = TongSoLuong(); // Hàm tỉnh tổng số lượng
            ViewBag.TongTien = TongTien(); //Hàm tính tổng tiến

            string strThanhToan = f["thanhtoan"];
            switch (strThanhToan)
            {
                case "vivnpay":
                    // Xử lý thanh toán qua VNPay
                    return RedirectToAction("PaymentVNPay", "GioHang", new { ngayGiao = f["NgayGiao"] });
                case "vimomо":
                    // Xử lý thanh toán qua MoMo
                    return RedirectToAction("PaymentMomo", "GioHang");
                case "nhanhang":
                    // Xử lý thanh toán khi nhận hàng
                    LuuDonHang(f["NgayGiao"], false);
                    return RedirectToAction("XacNhanDonHang", "GioHang");
                default:
                    // Xử lý cho trường hợp không hợp lệ
                    break;
            }
            return View(lstGioHang);
        }
        public ActionResult XacNhanDonHang()
        {
            return View();
        }

        public ActionResult PaymentVNPay(int? id, string ngayGiao)
        {
            string url = ConfigurationManager.AppSettings["Url"];
            string returnUrl = ConfigurationManager.AppSettings["ReturnUrl"];
            string tmnCode = ConfigurationManager.AppSettings["TmnCode"];
            string hashSecret = ConfigurationManager.AppSettings["HashSecret"];

            PayLib pay = new PayLib();

            pay.AddRequestData("vnp_Version", "2.1.0"); // Phiên bản api mà merchant kët nôi.Phiên bản hiện tại là 2.1.0

            pay.AddRequestData("vnp_Command", "pay"); //Mã API sử dụng, mã cho giao dịch thanh toán là 'pay

            pay.AddRequestData("vnp_TmnCode", tmnCode); //Mä website của merchant trên hệ thống của VNPAY
                                                        //(khi đăng ký tài khoản sẽ có trong mail VNPAY gửi vë)
            pay.AddRequestData("vnp_Amount", TongTien().ToString() + "00"); // số tiên cân thanh toán,
                                                                            // công thức: số tiền * 100 - ví dụ 10.000 (mười nghìn đồng) --> 1000000 //TotalAmount() là phương thức trả về tống tiền của đơn hàng.

            pay.AddRequestData("vnp_BankCode", "NCB"); //Mã Ngân hàng thanh toán
                                                       //(tham khảo: https://sandbox.vnpayment.vn/apis/danh-sach-ngan-hang/), có thể để trồng, người dùng có thể chọn trên cổng thanh toán VNPAY

            pay.AddRequestData("vnp_CreateDate",

            DateTime.Now.ToString("yyyyMMddHHmmss")); //ngày thanh toán theo định dạng yyyyMMddHHmmss

            pay.AddRequestData("vnp_CurrCode", "VND"); // Đơn vị tiền tệ sử dụng thanh toán. Hiện tại chỉ hỗ trợ VND

            pay.AddRequestData("vnp_IpAddr", Util.GetIpAddress()); // Địa chỉ IP của khách hàng thực hiện giao dịch

            pay.AddRequestData("vnp_Locale", "vn"); // Ngôn ngữ giao diện hiển thị - TiếngViệt(vn), Tiếng Anh(en)

            pay.AddRequestData("vnp_OrderInfo", "Thanh toan don hang"); // Thông tin mô tả nội dung thanh toán

            pay.AddRequestData("vnp_OrderType", "other"); //topup: Nạp tiền điện thoại - billpayment:
                                                          //Thanh toán hóa đơn - fashion: Thời trang - other: Thanh toán trực tuyến
            pay.AddRequestData("vnp_ReturnUrl", returnUrl); //URL thông báo kết quả giao dịch khi Khách hàng kết thúc thanh toán

            pay.AddRequestData("vnp_TxnRef", DateTime.Now.Ticks.ToString()); // mã hóa đơn

            string paymentUrl = pay.CreateRequestUrl(url, hashSecret); LuuDonHang(ngayGiao, true);
            // Lưu đơn hàng với trạng thái đã thanh toán là true
            return Redirect(paymentUrl);
        }
        public ActionResult PaymentConfirm()   ///PaymentConfirm
        {
            if (Request.QueryString.Count > 0)
            {
                string hashSecret = ConfigurationManager.AppSettings["HashSecret"];
                var vnpayData = Request.QueryString;
                PayLib pay = new PayLib();
                // lấy toàn bộ dữ liệu được trả về
                foreach (string s in vnpayData)
                {
                    if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_"))
                    {
                        pay.AddResponseData(s, vnpayData[s]);
                    }
                }
                long orderId = Convert.ToInt64(pay.GetResponseData("vnp_TxnRef")); //ma hóa đơn
                long vnpayTranId = Convert.ToInt64(pay.GetResponseData("vnp_TransactionNo"));
                                                                                   //mã giao dịch tại hệ thống VNPAY
                string vnp_ResponseCode = pay.GetResponseData("vnp_ResponseCode");
                //response code: 00 thành công, khác 00 - xem thêm https://sandbox.vnpayment.vn/apis/docs/bang-ma-loi/
                string vnp_SecureHash = Request.QueryString["vnp_SecureHash"]; //hash của dữ liệu trà về
                bool checkSignature = pay.ValidateSignature(vnp_SecureHash, hashSecret);
                //check chữ ký đúng hay không?
                if (checkSignature)
                {
                    if (vnp_ResponseCode == "00")
                    {
                        //Thanh toán thành công
                        ViewBag.Message = "Thanh toán thành công hóa đơn " + orderId + " | Mã giao dịch: " + vnpayTranId;
                    }
                    else
                    {
                        // Thanh toán không thành công. Mã lỗi: vnp_ResponseCode
                        ViewBag.Message = "Có lỗi xảy ra trong quá trình xử lý hóa đơn " + orderId
                        + " | Mã giao dịch: " + vnpayTranId + " | Mã lỗi: " + vnp_ResponseCode;
                    }
                }
                else
                {
                    ViewBag.Message = "Có lỗi xảy ra trong quá trình xử lý";
                }
            }
            return View();
        }
        private void LuuDonHang(string NgayGiao, Boolean daThanhToan)
        {
            // Thêm đơn hàng
            DONDATHANG ddh = new DONDATHANG();
            KHACHHANG kh = (KHACHHANG)Session["TaiKhoan"];
            List<GioHang> lstGioHang = LayGioHang();
            ddh.MaKH = kh.MaKH;
            ddh.NgayDat = DateTime.Now;

            var ngayGiao = String.Format("{0:MM/dd/yyyy}", NgayGiao);
            ddh.NgayGiao = DateTime.Parse(ngayGiao);

            ddh.TinhTrangGiaoHang = 1;
            ddh.DaThanhToan = daThanhToan;
            db.DONDATHANGs.Add(ddh);
            db.SaveChanges();
            // Thêm chi tiết đơn hàng
            foreach (var item in lstGioHang)
            {
                CHITIETDATHANG ctdh = new CHITIETDATHANG();
                ctdh.MaDonHang = ddh.MaDonHang;
                ctdh.MaSach = item.iMaSach;
                ctdh.SoLuong = item.iSoLuong;
                ctdh.DonGia = (decimal)item.dDonGia;
                db.CHITIETDATHANGs.Add(ctdh);
            }
            db.SaveChanges();
            var emailSent = SendEmail(kh.Email, kh.HoTen, TongTien(), TongSoLuong());
            Session["GioHang"] = null;
        }
    }
}