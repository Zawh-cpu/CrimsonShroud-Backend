using System.Collections.Generic;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Core.Interfaces;

public interface INotificationManager
{
    void CallAndForget(List<Mail> notifications);
}