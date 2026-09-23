namespace Hospital.API.Services
{
    public class EmailSettings
    {
        // When false (default), emails are skipped and only logged. Enable it and provide
        // SMTP credentials via user-secrets or environment variables, never in appsettings.json.
        public bool Enabled { get; set; }
        public string SmtpServer { get; set; } = "";
        public int Port { get; set; }
        public string SenderName { get; set; } = "";
        public string SenderEmail { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
