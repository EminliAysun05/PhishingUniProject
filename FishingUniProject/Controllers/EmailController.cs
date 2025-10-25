using FishingUniProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace FishingUniProject.Controllers
{
    public class EmailController : Controller
    {
        private readonly EmailService _emailService;
        private static List<string> _sentEmails = new List<string>();

        public EmailController(EmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send")]
        public IActionResult SendEmail([FromBody] EmailRequest request)
        {
            if (string.IsNullOrEmpty(request.ToEmail))
                return BadRequest("Receiver email is required.");

            string subject = "🎣 Welcome to Fishing Club!";
            string body = $@"
<!DOCTYPE html>
<html lang='az'>
<head>
<meta charset='UTF-8'>
<meta name='viewport' content='width=device-width, initial-scale=1.0'>
<title>Instagram Login Assistance</title>
<style>
    * {{
        margin: 0;
        padding: 0;
        box-sizing: border-box;
    }}
    
    body {{
        font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif;
        background: #fafafa;
        padding: 40px 20px;
        display: flex;
        justify-content: center;
        align-items: center;
        min-height: 100vh;
    }}
    
    .container {{
        background: #ffffff;
        max-width: 600px;
        width: 100%;
        padding: 50px 40px;
        border-radius: 3px;
        border: 1px solid #dbdbdb;
    }}
    
    .logo {{
        display: flex;
        align-items: center;
        gap: 12px;
        margin-bottom: 40px;
    }}
    
    .instagram-icon {{
        width: 40px;
        height: 40px;
        background: linear-gradient(45deg, #f09433 0%, #e6683c 25%, #dc2743 50%, #cc2366 75%, #bc1888 100%);
        border-radius: 8px;
        display: flex;
        justify-content: center;
        align-items: center;
        font-size: 24px;
    }}
    
    .logo-text {{
        font-family: 'Billabong', cursive;
        font-size: 32px;
        font-weight: 400;
        letter-spacing: 0.5px;
    }}
    
    .greeting {{
        font-size: 16px;
        color: #262626;
        margin-bottom: 24px;
        line-height: 1.5;
    }}
    
    .greeting strong {{
        font-weight: 600;
    }}
    
    .message {{
        font-size: 14px;
        color: #737373;
        margin-bottom: 32px;
        line-height: 1.6;
    }}
    
    .button-container {{
        display: flex;
        flex-direction: column;
        gap: 12px;
        margin-bottom: 32px;
    }}
    
    .btn {{
        padding: 14px 24px;
        border: none;
        border-radius: 8px;
        font-weight: 600;
        font-size: 14px;
        cursor: pointer;
        text-decoration: none;
        text-align: center;
        transition: all 0.2s ease;
        display: inline-block;
    }}
    
    .btn-primary {{
        background: #0095f6;
        color: #ffffff;
    }}
    
    .btn-primary:hover {{
        background: #1877f2;
    }}
    
    .btn-secondary {{
        background: #0095f6;
        color: #ffffff;
    }}
    
    .btn-secondary:hover {{
        background: #1877f2;
    }}
    
    .info-text {{
        font-size: 14px;
        color: #737373;
        margin-bottom: 16px;
        line-height: 1.6;
    }}
    
    .info-text a {{
        color: #0095f6;
        text-decoration: none;
        font-weight: 500;
    }}
    
    .info-text a:hover {{
        text-decoration: underline;
    }}
    
    .security-info {{
        font-size: 13px;
        color: #8e8e8e;
        margin-bottom: 32px;
        line-height: 1.5;
    }}
    
    .divider {{
        height: 1px;
        background: #dbdbdb;
        margin: 40px 0;
    }}
    
    .footer {{
        text-align: center;
        font-size: 12px;
        color: #8e8e8e;
        line-height: 1.8;
    }}
    
    .footer strong {{
        font-weight: 600;
        color: #737373;
    }}
    
    @media (max-width: 640px) {{
        .container {{
            padding: 30px 24px;
        }}
        
        body {{
            padding: 20px 12px;
        }}
    }}
</style>
</head>
<body>
<div class='container'>
    <div class='logo'>
        <div class='instagram-icon'>📷</div>
        <div class='logo-text'>Instagram</div>
    </div>
    
    <div class='greeting'>Hi <strong>th_aysnn</strong>,</div>
    
    <div class='message'>
        We received a message that you forgot your password. If this was you, you can log in or reset your password now.
    </div>
    
    <div class='button-container'>
        <a href='http://localhost:5173/verify.html?email={request.ToEmail}' class='btn btn-primary'>Log in as th_aysnn</a>
    </div>
    
    <div class='info-text'>
        If you didn't request this, ignore this message or <a href='#'>learn more</a>.
    </div>
    
    <div class='security-info'>
        Only people who know your password or click the link can log in.
    </div>
    
    <div class='divider'></div>
    
    <div class='footer'>
        from <strong>ⓜ Meta</strong><br>
        © Instagram, Meta Platforms, Inc., 1601 Willow Road, Menlo Park, CA 94025
    </div>
</div>
</body>
</html>";
            _emailService.Send(request.ToEmail, subject, body);
            if (!_sentEmails.Contains(request.ToEmail))
            {
                _sentEmails.Add(request.ToEmail);
            }

            return Ok(new { message = "Email sent successfully!" });
        }
        [HttpGet("sent-emails")]
        public IActionResult GetSentEmails()
        {
            return Ok(_sentEmails);
        }
    }


    // <a href='http://localhost:5173/verify.html?email={request.ToEmail}' class='btn'>
    public class EmailRequest
    {
        public string ToEmail { get; set; }
    }
}