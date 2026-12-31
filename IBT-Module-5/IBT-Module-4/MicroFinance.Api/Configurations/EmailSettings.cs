
namespace MicroFinance.Api.Configurations
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; } = "smtp.gmail.com";

        public int Port { get; set; } = 587;

        public string SenderName { get; set; } = "MicroFinance";

        public string SenderEmail { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string AppPassword { get; set; } = string.Empty;

        public bool EnableSsl { get; set; } = true;
    }
}
