using System;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Core.Interfaces;

public interface ITokenService
{
    Token GenerateJwtToken(Guid userId, TokenType tokenType);
}