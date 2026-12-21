using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Infrastructure.Persistence;

/// <summary>
///     Entity Framework Core implementation of <see cref="IUnitOfWork" /> backed by <see cref="AppDbContext" />.
/// </summary>
internal sealed class UnitOfWork : IUnitOfWork
{
    /// <summary>
    ///     The database context whose staged changes are committed.
    /// </summary>
    private readonly AppDbContext _context;

    /// <summary>
    ///     Initializes a new instance of the <see cref="UnitOfWork" /> class.
    /// </summary>
    /// <param name="context">The database context whose changes are committed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="context" /> is <see langword="null" />.</exception>
    public UnitOfWork(AppDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    Task<Int32> IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
