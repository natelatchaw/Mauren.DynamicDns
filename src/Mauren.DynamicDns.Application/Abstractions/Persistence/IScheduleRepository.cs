using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Abstractions.Persistence;

/// <summary>
///     Defines persistence operations for <see cref="Schedule" /> entities.
/// </summary>
public interface IScheduleRepository
{
    /// <summary>
    ///     Stages a new <see cref="Schedule" /> for insertion on the next <see cref="IUnitOfWork.SaveChangesAsync" /> call.
    /// </summary>
    /// <param name="schedule">The schedule entity to stage.</param>
    void Add(Schedule schedule);

    /// <summary>
    ///     Stages a new <see cref="Schedule" /> for insertion on the next <see cref="IUnitOfWork.SaveChangesAsync" /> call.
    /// </summary>
    /// <param name="schedule">The schedule entity to stage.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the schedule has been staged.</returns>
    Task CreateAsync(Schedule schedule, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Stages deletion of the <see cref="Schedule" /> with the specified identifier, if it exists.
    /// </summary>
    /// <param name="scheduleId">The unique identifier of the schedule to delete.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>
    ///     A task whose result is <see langword="true" /> if the schedule was found and staged for deletion; otherwise <see langword="false" />.
    /// </returns>
    Task<Boolean> DeleteAsync(Guid scheduleId, CancellationToken cancellationToken = default);
}
