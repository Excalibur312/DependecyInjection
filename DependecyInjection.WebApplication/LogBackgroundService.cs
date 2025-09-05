
namespace DependecyInjection.WebApplication;

public class LogBackgroundService(IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using (var scoped = serviceScopeFactory.CreateScope())
        {
            var builder = scoped.ServiceProvider.GetRequiredService<Builder>();
            builder.BuildHouse();
            
        }
        return Task.CompletedTask;
    }
}
