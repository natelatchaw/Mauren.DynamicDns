using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Abstractions.Scheduling;
using Mauren.DynamicDns.Application.Abstractions.Validation;
using Mauren.DynamicDns.Application.Features.Schedules;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class ScheduleHandlersTests
{
    [TestMethod]
    public async Task CreateSchedule_PersistsAndSchedulesTrigger()
    {
        Guid domainId = Guid.NewGuid();
        FakeScheduleRepository repository = new();
        FakeScheduleQueries queries = new([]);
        FakeUnitOfWork unitOfWork = new();
        FakeDomainSyncScheduler scheduler = new();
        CreateScheduleCommandHandler handler = new(repository, queries, unitOfWork, scheduler);

        Result<Guid> result = await handler.HandleAsync(new CreateScheduleCommand(domainId, "0 */5 * * * ?"));

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(1, unitOfWork.SaveChangesCount);
        Assert.HasCount(1, repository.Added);
        Assert.HasCount(1, scheduler.Scheduled);
        Assert.AreEqual((repository.Added[0].Id, domainId, "0 */5 * * * ?"), scheduler.Scheduled[0]);
    }

    [TestMethod]
    public async Task DeleteSchedule_WhenFound_DeletesAndUnschedules()
    {
        Guid scheduleId = Guid.NewGuid();
        FakeScheduleRepository repository = new() { DeleteResult = true };
        FakeUnitOfWork unitOfWork = new();
        FakeDomainSyncScheduler scheduler = new();
        DeleteScheduleCommandHandler handler = new(repository, unitOfWork, scheduler);

        Result result = await handler.HandleAsync(new DeleteScheduleCommand(scheduleId));

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(1, unitOfWork.SaveChangesCount);
        Assert.HasCount(1, scheduler.Unscheduled);
        Assert.AreEqual(scheduleId, scheduler.Unscheduled[0]);
    }

    [TestMethod]
    public async Task DeleteSchedule_WhenNotFound_ReturnsFailureWithoutSavingOrUnscheduling()
    {
        FakeScheduleRepository repository = new() { DeleteResult = false };
        FakeUnitOfWork unitOfWork = new();
        FakeDomainSyncScheduler scheduler = new();
        DeleteScheduleCommandHandler handler = new(repository, unitOfWork, scheduler);

        Result result = await handler.HandleAsync(new DeleteScheduleCommand(Guid.NewGuid()));

        Assert.IsTrue(result.IsFailure);
        Assert.AreEqual("Schedule.NotFound", result.Error?.Code);
        Assert.AreEqual(0, unitOfWork.SaveChangesCount);
        Assert.IsEmpty(scheduler.Unscheduled);
    }

    [TestMethod]
    public async Task GetDomainSchedules_ReturnsDomainSummaries()
    {
        Guid domainId = Guid.NewGuid();
        ScheduleSummary expected = new(Guid.NewGuid(), domainId, "0 0 */12 * * ?");
        FakeScheduleQueries queries = new([expected]);
        GetDomainSchedulesQueryHandler handler = new(queries);

        Result<IReadOnlyCollection<ScheduleSummary>> result =
            await handler.HandleAsync(new GetDomainSchedulesQuery(domainId));

        Assert.IsTrue(result.IsSuccess);
        Assert.IsTrue(result.TryGetValue(out IReadOnlyCollection<ScheduleSummary>? summaries));
        Assert.HasCount(1, summaries!);
        Assert.AreEqual(expected, summaries.First());
    }

    [TestMethod]
    public async Task CreateScheduleValidator_ValidAndInvalidInputs()
    {
        IValidator<CreateScheduleCommand> validator = new CreateScheduleCommandValidator();

        IReadOnlyList<ValidationError> valid = await validator.ValidateAsync(
            new CreateScheduleCommand(Guid.NewGuid(), "0 */5 * * * ?"));
        IReadOnlyList<ValidationError> invalid = await validator.ValidateAsync(
            new CreateScheduleCommand(Guid.Empty, "not-a-cron"));

        Assert.IsEmpty(valid);
        Assert.HasCount(2, invalid);
    }

    [TestMethod]
    public async Task DeleteScheduleValidator_EmptyId_ReturnsError()
    {
        IValidator<DeleteScheduleCommand> validator = new DeleteScheduleCommandValidator();

        IReadOnlyList<ValidationError> valid = await validator.ValidateAsync(
            new DeleteScheduleCommand(Guid.NewGuid()));
        IReadOnlyList<ValidationError> invalid = await validator.ValidateAsync(
            new DeleteScheduleCommand(Guid.Empty));

        Assert.IsEmpty(valid);
        Assert.HasCount(1, invalid);
    }

    private sealed class FakeScheduleRepository : IScheduleRepository
    {
        public List<Schedule> Added { get; } = [];
        public Boolean DeleteResult { get; init; }

        public void Add(Schedule schedule) => Added.Add(schedule);

        public Task CreateAsync(Schedule schedule, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<Boolean> DeleteAsync(Guid scheduleId, CancellationToken cancellationToken = default) =>
            Task.FromResult(DeleteResult);
    }

    private sealed class FakeScheduleQueries(IReadOnlyCollection<ScheduleSummary> summaries) : IScheduleQueries
    {
        public Task<IReadOnlyCollection<ScheduleSummary>> GetSummariesByDomainIdAsync(Guid domainId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyCollection<ScheduleSummary>>(
                summaries.Where(summary => summary.DomainId == domainId).ToList());

        public Task<IReadOnlyCollection<ScheduleSummary>> GetAllSummariesAsync(
            CancellationToken cancellationToken = default) => Task.FromResult(summaries);
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public Int32 SaveChangesCount { get; private set; }

        public Task<Int32> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCount++;
            return Task.FromResult(1);
        }
    }

    private sealed class FakeDomainSyncScheduler : IDomainSyncScheduler
    {
        public List<(Guid ScheduleId, Guid DomainId, String CronExpression)> Scheduled { get; } = [];
        public List<Guid> Unscheduled { get; } = [];

        public Task ScheduleAsync(Guid scheduleId, Guid domainId, String cronExpression,
            CancellationToken cancellationToken = default)
        {
            Scheduled.Add((scheduleId, domainId, cronExpression));
            return Task.CompletedTask;
        }

        public Task UnscheduleAsync(Guid scheduleId, CancellationToken cancellationToken = default)
        {
            Unscheduled.Add(scheduleId);
            return Task.CompletedTask;
        }

        public Task UnscheduleDomainAsync(Guid domainId, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
