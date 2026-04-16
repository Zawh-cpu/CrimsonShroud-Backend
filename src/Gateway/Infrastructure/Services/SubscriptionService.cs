using Gateway.Application.Factories;
using Gateway.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gateway.Infrastructure.Services;

public class SubscriptionService : ISubscriptionService
{
    private IBaseRepository _baseRepository;

    public SubscriptionService(IBaseRepository baseRepository)
    {
        _baseRepository = baseRepository;
    }

    public async Task<List<string>> GetSubscriptionByUserIdAsync(Guid userId)
    {
        var keys = await _baseRepository.GetKeysByExpressionAsync(x => x.UserId == userId, x => x
            .Include(k => k.ProtocolSettings)
            .Include(k => k.Server));
        
        var result = new List<string>();
        foreach (var key in keys)
        {
            var tmp = KeyFactories.MakeStandardConnectionString(key);
            if (tmp is not null)
            {
                result.Add(tmp);
            }
        }
        
        return result;
    }
}