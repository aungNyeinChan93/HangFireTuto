namespace HangFireTuto.api.Features.Email
{
    public class EmailService
    {
        public async Task SendEmailAsync(string email)
        {
            Console.WriteLine($"[Sending Email] => {email}");
        }
    }
}
