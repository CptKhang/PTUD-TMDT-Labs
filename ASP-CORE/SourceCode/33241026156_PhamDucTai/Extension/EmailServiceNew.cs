using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace _33241026156_PhamDucTai.Extension
{
    public class EmailServiceNew
    {
        public static async Task<(bool Success, string Message)> SendMailGoogleSmtp(
            string _from,
            string _to,
            string _subject,
            string _body,
            string _gmailsend,
            string _gmailpassword)
        {
            if (string.IsNullOrWhiteSpace(_gmailsend) || string.IsNullOrWhiteSpace(_gmailpassword))
            {
                return (false, "Chưa cấu hình Email:Address hoặc Email:AppPassword trong appsettings.json.");
            }

            try
            {
                using var message = new MailMessage
                {
                    From = new MailAddress(_from, "33241026156 - Phạm Đức Tài Store"),
                    Subject = _subject,
                    Body = _body,
                    IsBodyHtml = true,
                    BodyEncoding = Encoding.UTF8,
                    SubjectEncoding = Encoding.UTF8
                };
                message.To.Add(new MailAddress(_to));
                message.ReplyToList.Add(new MailAddress(_from));

                using var client = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(_gmailsend, _gmailpassword)
                };

                await client.SendMailAsync(message);
                return (true, "Đã gửi email xác nhận đơn hàng thành công.");
            }
            catch (Exception ex)
            {
                return (false, $"Không thể gửi email xác nhận: {ex.Message}");
            }
        }
    }
}
