using System;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Threading.Tasks;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Core.Interfaces;

public interface IUserService
{
    Task<User?> GetUserFromContext(ClaimsPrincipal principal, params Func<IQueryable<User>, IQueryable<User>>[] queryModifiers);
}