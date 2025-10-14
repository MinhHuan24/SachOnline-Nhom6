using System.Net.Mail;
using System.Net;

public class EmailService
{
    public void SendConfirmationEmail(string toEmail, string username)
    {
        var fromAddress = new MailAddress("your-email@example.com", "Your Site Name");
        var toAddress = new MailAddress(toEmail);
        const string fromPassword = "your-email-password"; // Sử dụng mật khẩu ứng dụng nếu có
        const string subject = "Đăng ký thành công!";
        string body = $@"
        <html>
        <body>
            <h2 style='color: #007bff;'>Chào {username},</h2>
            <p>Cảm ơn bạn đã đăng ký tài khoản tại <strong>Your Site Name</strong>!</p>
            <p>Chúng tôi rất vui mừng chào đón bạn gia nhập cộng đồng của chúng tôi.</p>
            <p>Thông tin tài khoản của bạn:</p>
            <ul>
                <li><strong>Tên người dùng:</strong> {username}</li>
                <li><strong>Email:</strong> {toEmail}</li>
            </ul>
            <p>Nếu bạn có bất kỳ câu hỏi nào, đừng ngần ngại liên hệ với chúng tôi.</p>
            <p>Chúc bạn có những trải nghiệm tuyệt vời!</p>
            <p>Trân trọng,<br>Your Site Name Team</p>
        </body>
        </html>";

        var smtp = new SmtpClient
        {
            Host = "smtp.example.com", // SMTP server
            Port = 587, // Cổng
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
        };

        using (var message = new MailMessage(fromAddress, toAddress)
        {
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        })
        {
            smtp.Send(message);
        }
    }
}
