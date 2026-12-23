namespace Mauren.DynamicDns.Application.Abstractions.Persistence;

/// <summary>
///     Coordinates committing staged persistence changes as a single atomic unit of work.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    ///     Persists all pending changes to the underlying data store.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the save operation.</param>
    /// <returns>The number of state entries written to the data store.</returns>
    Task<Int32> SaveChangesAsync(CancellationToken cancellationToken = default);
}
