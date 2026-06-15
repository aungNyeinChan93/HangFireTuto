using Hangfire;
using Hangfire.LiteDB;
using Hangfire.MemoryStorage;
using HangFireTuto.api.Features.HangFire;
using HangFireTuto.api.Features.Jobs;

namespace HangFireTuto.api.Extensions
{
    public static class HangFireExtension
    {

        #region AddHangFireService
        public static IServiceCollection AddHangFireService(this IServiceCollection service , IConfiguration configuration)
        {
            // Add Hangfire services.
            service.AddHangfire(config => config
                 .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                 .UseSimpleAssemblyNameTypeSerializer()
                 .UseRecommendedSerializerSettings()
                 //.UseMemoryStorage()
                 //.UseLiteDbStorage("hangfire.db")
                 .UseSqlServerStorage(configuration.GetConnectionString("Hangfire"))
                 );

            // Add the processing server as IHostedService
            service.AddHangfireServer(serverOptions =>
            {
                //serverOptions.ServerName = "Hangfire.MainServer";
                //serverOptions.SchedulePollingInterval = TimeSpan.MaxValue;
            });

            //Services
            service.AddTransient<IJobService,JobService>();
            service.AddSingleton<HangFireManager>();

            return service;
        }
        #endregion

    }
}
