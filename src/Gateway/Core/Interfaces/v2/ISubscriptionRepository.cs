using System.Linq.Expressions;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Core.Interfaces.v2;

public interface ISubscriptionRepository
{
    public Task<Subscription?> GetSubscription(
        Expression<Func<Subscription, bool>> predicate,
        params Func<IQueryable<Subscription>, IQueryable<Subscription>>[] queryModifiers);
    
    public Task<Subscription[]> GetSubscriptions(
        Expression<Func<Subscription, bool>> predicate,
        params Func<IQueryable<Subscription>, IQueryable<Subscription>>[] queryModifiers);
}