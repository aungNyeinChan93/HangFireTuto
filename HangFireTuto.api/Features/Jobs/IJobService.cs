namespace HangFireTuto.api.Features.Jobs
{
    public interface IJobService
    {
        void ExecuteJob(string message);
    }
}