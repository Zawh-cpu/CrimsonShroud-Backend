using System.Threading.Tasks;
using Ardalis.Result;
using Gateway.Application.DTOs.Auth;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Core.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResultDto>> SignInAsync(User user, string? userAgent, string? ipAddress);
}