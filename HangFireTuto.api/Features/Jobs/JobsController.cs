using Hangfire;
using Hangfire.Storage;
using HangFireTuto.api.Features.Email;
using HangFireTuto.api.Features.Jobs.ReqResModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HangFireTuto.api.Features.Jobs
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;

        private readonly IBackgroundJobClient _backgroundJobClient;

        private readonly IRecurringJobManager _recurringJobManager;

        private readonly EmailService _emailService;

        public JobsController(IJobService jobService, IBackgroundJobClient backgroundJobClient, EmailService emailService, IRecurringJobManager recurringJobManager)
        {
            _jobService = jobService;
            _emailService = emailService;
            _backgroundJobClient = backgroundJobClient;
            _recurringJobManager = recurringJobManager;
        }


        [HttpGet]
        [Route("test-one")]
        public async Task<IActionResult> TestOne()
        {
           _backgroundJobClient.Enqueue(() => _jobService.ExecuteJob("test one"));
            return Ok("Job Enqueued");
        }

        [HttpGet]
        [Route("test-two")]
        public async Task<IActionResult> TestTwo()
        {
            _backgroundJobClient.Schedule(() => _jobService.ExecuteJob("test two"), TimeSpan.FromSeconds(4));
            return Ok("Job Scheduled");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllJobs()
        {
            using var connection = JobStorage.Current.GetConnection();
            var recurringJob = connection.GetRecurringJobs();
            return Ok(recurringJob);
        }

        [HttpPost]
        [Route("email-send")]
        public async Task<IActionResult> SendEmail([FromQuery]string? message= "Hello")
        {
            _backgroundJobClient.Schedule( ()=> _emailService.SendEmailAsync(message ?? ""),TimeSpan.FromSeconds(3));
            return Ok("Sending Email ... ");
            
        }

        [HttpGet]
        [Route("JobManager")]
        public async Task<IActionResult> JobManager(IRecurringJobManager jobManager)
        {
            jobManager.AddOrUpdate("Job:Email(Minutely)", () => _emailService.SendEmailAsync("Welcome Email"), Cron.Minutely);
            return Ok("[JobManager] Email Start");
        }

        [HttpGet]
        [Route("BackGroundJob")]
        public async Task<IActionResult> BackGroundJob()
        {
            _backgroundJobClient.Enqueue<EmailService>(x => x.SendEmailAsync("Hi"));
            return Ok();
        }



        //[HttpPost]
        //public async Task<IActionResult> CreateJob(JobRequest request)
        //{
        //    RecurringJob.AddOrUpdate(request.JobId, () => _jobService.ExecuteJob(request.Message), request.CronExpression);
        //    return Created($"/api/jobs/{request.JobId}",null);
        //}
    }
}
