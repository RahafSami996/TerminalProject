namespace DailyWriterWorker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        public Worker(ILogger<Worker> logger)
        {
            _logger = logger; 
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                string path = "C:\\DailyLogs.txt";
                string text = $"Current Date: {DateTime.Now}\n";

                await File.AppendAllTextAsync(path, text);

                // تسجيل Log في النظام لغايات المتابعة
                _logger.LogInformation("Date written to file at: {time}", DateTime.Now);
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}