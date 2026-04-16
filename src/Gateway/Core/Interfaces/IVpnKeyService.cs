using System.Threading.Tasks;
using Ardalis.Result;
using CSDaw.Client.Services.v1;
using Gateway.Core.Entities;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Core.Interfaces;

public interface IVpnKeyService
{
    StructKey? GetKeyStruct(Key key, uint vpnLevel);
    
    Task<Result> ForceAddKeyAsync(Key key, uint vpnLevel);
    Task<Result> AddKeyAsync(Key key, User user);
    
    Task<Result> DelKeyAsync(Key key);
    
    Task<Result> ForceEnableKeyAsync(Key key, uint vpnLevel, bool saveChanges = true);
    Task<Result> EnableKeyAsync(Key key, User user, bool saveChanges = true);
    
    Task<Result> DisableKeyAsync(Key key, bool saveChanges = true);
}