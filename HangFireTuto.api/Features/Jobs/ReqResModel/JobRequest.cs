namespace HangFireTuto.api.Features.Jobs.ReqResModel
{
    public class JobRequest
    {
        public string JobId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string CronExpression { get; set; } = string.Empty;
    }
}
