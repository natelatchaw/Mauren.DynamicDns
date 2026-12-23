using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Features.Domains;
using Mauren.DynamicDns.Host.Jobs;
using Microsoft.Extensions.Logging.Abstractions;
using Quartz;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class UpdateDnsRecordJobTests
{
    [TestMethod]
    public async Task Execute_DispatchesSyncDomainDnsRecordCommand()
    {
        Guid domainId = Guid.NewGuid();
        FakeDispatcher dispatcher = new();
        IJob job = new UpdateDnsRecordJob(NullLogger<UpdateDnsRecordJob>.Instance, dispatcher);
        FakeJobExecutionContext context = CreateContext(domainId);

        await job.Execute(context, CancellationToken.None);

        Assert.HasCount(1, dispatcher.DispatchedCommands);
        SyncDomainDnsRecordCommand command =
            Assert.IsInstanceOfType<SyncDomainDnsRecordCommand>(dispatcher.DispatchedCommands[0]);
        Assert.AreEqual(domainId, command.DomainId);
    }

    [TestMethod]
    public async Task Execute_StringDomainId_DispatchesSyncDomainDnsRecordCommand()
    {
        Guid domainId = Guid.NewGuid();
        FakeDispatcher dispatcher = new();
        IJob job = new UpdateDnsRecordJob(NullLogger<UpdateDnsRecordJob>.Instance, dispatcher);
        FakeJobExecutionContext context = CreateContext(domainId.ToString());

        await job.Execute(context, CancellationToken.None);

        Assert.HasCount(1, dispatcher.DispatchedCommands);
        SyncDomainDnsRecordCommand command =
            Assert.IsInstanceOfType<SyncDomainDnsRecordCommand>(dispatcher.DispatchedCommands[0]);
        Assert.AreEqual(domainId, command.DomainId);
    }

    [TestMethod]
    public async Task Execute_MissingDomainId_DoesNotDispatch()
    {
        FakeDispatcher dispatcher = new();
        IJob job = new UpdateDnsRecordJob(NullLogger<UpdateDnsRecordJob>.Instance, dispatcher);
        FakeJobExecutionContext context = new(new JobDataMap());

        await job.Execute(context, CancellationToken.None);

        Assert.IsEmpty(dispatcher.DispatchedCommands);
    }

    [TestMethod]
    public async Task Execute_DispatchReturnsFailure_DoesNotThrow()
    {
        Guid domainId = Guid.NewGuid();
        FakeDispatcher dispatcher = new()
        {
            ResultToReturn = Result.Failure(Error.Failure("Sync.Failed", "Sync failed"))
        };
        IJob job = new UpdateDnsRecordJob(NullLogger<UpdateDnsRecordJob>.Instance, dispatcher);
        FakeJobExecutionContext context = CreateContext(domainId);

        await job.Execute(context, CancellationToken.None);

        Assert.HasCount(1, dispatcher.DispatchedCommands);
    }

    private static FakeJobExecutionContext CreateContext(Object domainId)
    {
        JobDataMap dataMap = new() { [UpdateDnsRecordJob.DomainIdKey] = domainId };
        return new FakeJobExecutionContext(dataMap);
    }

    private sealed class FakeJobExecutionContext(JobDataMap mergedJobDataMap) : IJobExecutionContext
    {
        public IScheduler Scheduler => throw new NotSupportedException();
        public ITrigger Trigger => throw new NotSupportedException();
        public ICalendar? Calendar => throw new NotSupportedException();
        public Boolean Recovering => false;
        public TriggerKey RecoveringTriggerKey => throw new NotSupportedException();
        public Int32 RefireCount => 0;
        public Int32 RetryAttempt => 0;
        public JobDataMap MergedJobDataMap { get; } = mergedJobDataMap;
        public IJobDetail JobDetail => throw new NotSupportedException();
        public IJob JobInstance => throw new NotSupportedException();
        public DateTimeOffset FireTimeUtc => DateTimeOffset.UtcNow;
        public DateTimeOffset? ScheduledFireTimeUtc => null;
        public DateTimeOffset? PreviousFireTimeUtc => null;
        public DateTimeOffset? NextFireTimeUtc => null;
        public String FireInstanceId => String.Empty;
        public Object? Result { get; set; }
        public TimeSpan JobRunTime => TimeSpan.Zero;
        public CancellationToken CancellationToken => CancellationToken.None;
        public void Put(Object key, Object objectValue) => throw new NotSupportedException();
        public Object? Get(Object key) => throw new NotSupportedException();
    }

    private sealed class FakeDispatcher : IDispatcher
    {
        public List<Object> DispatchedCommands { get; } = [];
        public Result ResultToReturn { get; init; } = Result.Success();

        public Task<Result> DispatchAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default)
            where TCommand : ICommand
        {
            DispatchedCommands.Add(command);
            return Task.FromResult(ResultToReturn);
        }

        public Task<Result<TResult>> DispatchAsync<TResult>(ICommand<TResult> command,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task<Result<TResult>> DispatchAsync<TResult>(IQuery<TResult> query,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }
}
