using Mauren.DynamicDns.Application.Abstractions.Scheduling;
using Mauren.DynamicDns.Host;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Quartz;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class QuartzDomainSyncSchedulerTests
{
    [TestMethod]
    public async Task ScheduleAsync_MultipleSchedulesSameDomain_AttachesMultipleTriggersToSingleJob()
    {
        ServiceCollection services = new();
        services.AddLogging();
        services.AddQuartz();
        await using ServiceProvider provider = services.BuildServiceProvider();

        ISchedulerFactory factory = provider.GetRequiredService<ISchedulerFactory>();
        IScheduler scheduler = await factory.GetScheduler();
        try
        {
            IDomainSyncScheduler domainScheduler = new QuartzDomainSyncScheduler(
                NullLogger<QuartzDomainSyncScheduler>.Instance,
                factory);

            Guid domainId = Guid.NewGuid();
            Guid firstScheduleId = Guid.NewGuid();
            Guid secondScheduleId = Guid.NewGuid();

            await domainScheduler.ScheduleAsync(firstScheduleId, domainId, "0 0 */12 * * ?");
            await domainScheduler.ScheduleAsync(secondScheduleId, domainId, "0 0 9 ? * TUE");

            JobKey jobKey = new($"domain-{domainId}", "dns-sync");
            IReadOnlyCollection<ITrigger> triggers = await scheduler.GetTriggersOfJob(jobKey);

            Assert.IsNotNull(await scheduler.GetJobDetail(jobKey));
            Assert.HasCount(2, triggers);

            await domainScheduler.UnscheduleAsync(firstScheduleId);
            triggers = await scheduler.GetTriggersOfJob(jobKey);
            Assert.HasCount(1, triggers);

            await domainScheduler.UnscheduleDomainAsync(domainId);
            Assert.IsNull(await scheduler.GetJobDetail(jobKey));
        }
        finally
        {
            await scheduler.Shutdown(waitForJobsToComplete: false);
        }
    }
}
