using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using HoPhiLong.SachOnline.Models;
using System.Net.Mail;
using System.Net;
using System.Net.Mime;
namespace HoPhiLong.SachOnline.Controllers
{
    public class HoPhiLong_MailController : Controller
    {
        // GET: HoPhiLong_Mail
        [HttpGet]
        public ActionResult SendMail()
        {
            return View();
        }
      
        [HttpPost]
public ActionResult SendMail(Mail model)
        {
            //Cấu hình thông tin gmail (khai báo thư viện System.Net)
            var mail = new SmtpClient("smtp.gmail.com", 587);

            //Khai báo thư viện System.Net
            mail.Credentials = new NetworkCredential("2324802010277@student.tdmu.edu.vn", "iycm mymx sjrg kumn");

            //your email (abc@gmail.com) and your password (***)
            mail.EnableSsl = true;

            //Tạo email
            var message = new MailMessage();
            message.From = new MailAddress(model.From);
            message.ReplyToList.Add(new MailAddress(model.From));
            message.To.Add(new MailAddress(model.To));
            message.Subject = model.Subject;
            message.Body = model.Notes;

            var f = Request.Files["Attachment"];
            if (f != null && f.ContentLength > 0)
            {
                string uploadFolder = Server.MapPath("~/UploadFile");
                string originalFileName = Path.GetFileName(f.FileName);
                string filePath = Path.Combine(uploadFolder, originalFileName);

                // Nếu tệp đã tồn tại, thêm hậu tố để tránh trùng tên
                int count = 1;
                while (System.IO.File.Exists(filePath))
                {
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
                    string extension = Path.GetExtension(originalFileName);
                    string newFileName = $"{fileNameWithoutExt}_{count}{extension}";
                    filePath = Path.Combine(uploadFolder, newFileName);
                    count++;
                }

                // Lưu tệp với tên mới (nếu cần)
                f.SaveAs(filePath);


                Attachment data = new Attachment(Server.MapPath("~/UploadFile/" + f.FileName), MediaTypeNames.Application.Octet);
                message.Attachments.Add(data);
            }

            //Gửi email
            mail.Send(message);

            return View("SendMail");
        }

    }
}