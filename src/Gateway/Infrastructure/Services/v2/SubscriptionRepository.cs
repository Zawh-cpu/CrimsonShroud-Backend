using System.Linq.Expressions;
using Gateway.Core.Interfaces.v2;
using Gateway.Infrastructure.Data;
using Gateway.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gateway.Infrastructure.Services.v2;

public class SubscriptionRepository : ISubscriptionRepository
{
    private readonly ApplicationDbContext _context;

    public SubscriptionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Subscription?> GetSubscription(
        Expression<Func<Subscription, bool>> predicate,
        params Func<IQueryable<Subscription>, IQueryable<Subscription>>[] queryModifiers)
    {
        IQueryable<Subscription> query = _context.Subscriptions.Where(predicate);

        foreach (var modifier in queryModifiers)
        {
            query = modifier(query);
        }

        return await query.FirstOrDefaultAsync();
    }
    
    public async Task<Subscription[]> GetSubscriptions(
        Expression<Func<Subscription, bool>> predicate,
        params Func<IQueryable<Subscription>, IQueryable<Subscription>>[] queryModifiers)
    {
        IQueryable<Subscription> query = _context.Subscriptions.Where(predicate);

        foreach (var modifier in queryModifiers)
        {
            query = modifier(query);
        }

        return await query.ToArrayAsync();
    }

}