using System;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Threading.Tasks;
using Gateway.Core.Interfaces;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly IBaseRepository _baseRepository;

    public UserService(IBaseRepository baseRepository)
    {
        _baseRepository = baseRepository;
    }
    
    public async Task<User?> GetUserFromContext(ClaimsPrincipal principal, params Func<IQueryable<User>, IQueryable<User>>[] queryModifiers)
    {
        // principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 
        // principal.FindFirst("sub")?.Value;
        string? rawJti = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(rawJti, out Guid jti)) return null;
        
        return await _baseRepository.GetUserByIdAsync(jti, queryModifiers);
    }
}