namespace Gateway.Core.Interfaces;

public interface ISubscriptionService
{
    Task<List<string>> GetSubscriptionByUserIdAsync(Guid userId);
}