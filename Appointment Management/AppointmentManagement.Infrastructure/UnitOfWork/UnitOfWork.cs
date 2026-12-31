using AppointmentManagement.Application.Common.Interfaces;
using AppointmentManagement.Infrastructure.Persistence;

namespace AppointmentManagement.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ITransactionScope> BeginTransactionAsync(CancellationToken ct)
    {
        var transaction = await _context.Database.BeginTransactionAsync(ct);
        return new TransactionScope(transaction);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct)
    {
        return await _context.SaveChangesAsync(ct);
    }

    public async Task ReloadEntityAsync<TEntity>(TEntity entity, CancellationToken ct) where TEntity : class
    {
        await _context.Entry(entity).ReloadAsync(ct);
    }
}
