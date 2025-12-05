using System.Net.Mail;
using System.Net;
using Umbraco_Sections.Models.Response;
using Umbraco_Sections.Models.Settings;
using Microsoft.Extensions.Options;
using Umbraco_Sections.Services.Interfaces;

namespace Umbraco_Sections.Services;

public class ContactMailjetService : IContactMailjetService
{
    private readonly ILogger _logger;
    private readonly MailjetSettings _mailSettings;
    public ContactMailjetService(ILogger<ContactMailjetService> logger, IOptions<MailjetSettings> mailSettings)
    {
        _logger = logger;
        _mailSettings = mailSettings.Value;
    }

    public bool SendEmail(EmailContactResponse emailResponse)
    {
        try
        {
            string header;
            string subject;
            string signOff;

            if (emailResponse.Language == "en")
            {
                header = "Hello,";
                subject = "You have recieved a response on your feedback.";
                signOff = "Best regards.";

            }
            else
            {
                header = "Hej,";
                subject = "Du har fått svar på din feedback.";
                signOff = "Med vänliga hälsningar.";
            }

            var smtpClient = new SmtpClient(_mailSettings.SmtpHost)
            {
                Port = _mailSettings.Port,
                Credentials = new NetworkCredential(_mailSettings.ApiKey, _mailSettings.SecretKey),
                EnableSsl = true
            };

            string emailBody = $@"
            <!DOCTYPE html>
            <html>
                <body style=""margin:0; padding:0; background-color:#f5f5f5; font-family:Arial, sans-serif;"">
                <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f5f5f5; padding:20px 0;"">
                    <tr>
                    <td align=""center"">
                        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#ffffff; border-radius:8px; padding:30px;"">
                        <tr>
                            <td style=""font-size:22px; font-weight:bold; color:#333;"">
                            {header} {emailResponse.Name}
                            </td>
                        </tr>
                        <tr><td style=""height:20px;""></td></tr>
                        <tr>
                            <td style=""font-size:16px; color:#555; line-height:1.6;"">
                            {emailResponse.Message}
                            </td>
                        </tr>
                        <tr><td style=""height:30px;""></td></tr>
                        <tr>
                            <td style=""font-size:16px; color:#333;"">
                            {signOff}
                            </td>
                        </tr>
                        </table>
                    </td>
                    </tr>
                </table>
                </body>
            </html>";

            var mail = new MailMessage
            {
                From = new MailAddress(_mailSettings.FromEmail),
                Subject = subject,
                Body = emailBody,
                IsBodyHtml = true
            };

            mail.To.Add(emailResponse.Email);
            smtpClient.Send(mail);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return false;
        }
    }






}
