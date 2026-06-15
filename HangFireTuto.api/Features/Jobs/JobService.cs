namespace HangFireTuto.api.Features.Jobs
{
    public class JobService : IJobService
    {
        public void ExecuteJob(string message)
        {
            Console.WriteLine($"Executing job: {message} at {DateTime.Now}");
        }
    }
}
