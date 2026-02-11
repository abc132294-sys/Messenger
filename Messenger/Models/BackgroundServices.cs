using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Messenger.Models
{
    public class CheckOffWorker : BackgroundService
    {
        private readonly ILogger<CheckOffWorker> _logger;

        public CheckOffWorker(ILogger<CheckOffWorker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            while (!stoppingToken.IsCancellationRequested)
            {
                for (int i = 0; i < Dictionaries.UsersLastSeen.Count; i++)
                {

                    var user = Dictionaries.Users[i];
                    var lastSeen = Dictionaries.UsersLastSeen[user];

                    if (lastSeen < DateTime.UtcNow.AddSeconds(-10))
                    {
                        Dictionaries.UsersOn[user] = false;
                    }
                }

                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
        }
    }
}