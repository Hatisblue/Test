using LoyaltyCards.Application.Interfaces;
using LoyaltyCards.Domain.Entities;
using LoyaltyCards.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace LoyaltyCards.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    private IRepository<User>? _users;
    private IRepository<Business>? _businesses;
    private IRepository<LoyaltyProgram>? _loyaltyPrograms;
    private IRepository<LoyaltyCard>? _loyaltyCards;
    private IRepository<Transaction>? _transactions;
    private IRepository<Payment>? _payments;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<Business> Businesses => _businesses ??= new Repository<Business>(_context);
    public IRepository<LoyaltyProgram> LoyaltyPrograms => _loyaltyPrograms ??= new Repository<LoyaltyProgram>(_context);
    public IRepository<LoyaltyCard> LoyaltyCards => _loyaltyCards ??= new Repository<LoyaltyCard>(_context);
    public IRepository<Transaction> Transactions => _transactions ??= new Repository<Transaction>(_context);
    public IRepository<Payment> Payments => _payments ??= new Repository<Payment>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
