using HangFireTuto.api.Features.Tests;

namespace HangFireTuto.api.Features.HangFire
{
    public class HangFireManager : IDisposable
    {
        private readonly IServiceProvider _serviceProvider;
        private  IHostedService _hostedService;
        private  bool IsServiceRunning = true;

        public HangFireManager(IServiceProvider serviceProvider, IHostedService hostedService)
        {
            _serviceProvider = serviceProvider;
            _hostedService = _serviceProvider.GetRequiredService<IHostedService>();
        }

        public void StartServer()
        {
            if (!IsServiceRunning)
            {
                _hostedService = _serviceProvider.GetRequiredService<IHostedService>();
                _hostedService.StartAsync(CancellationToken.None);
                IsServiceRunning = true;
            }
        }

        public void StopServer()
        {
            if (IsServiceRunning && _hostedService is not null)
            {
                _hostedService.StopAsync(CancellationToken.None);
                IsServiceRunning = false;
            }
        }


        private async Task Test()
        {
            var service = _serviceProvider.GetRequiredService<TestService>();
            await service.TestOne();

            //_hostedService.
        }

        public void Dispose()
        {
            StopServer();
            Console.WriteLine("[HangFireManager] was Dispose!");
        }
    }
}
