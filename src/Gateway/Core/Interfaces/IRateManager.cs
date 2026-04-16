using System.Threading.Tasks;
using Ardalis.Result;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Core.Interfaces;

public interface IRateManager
{
    Task<Result> ChangeRateAsync(User user, bool saveChanges = true);
}