using System;
using System.Collections.Generic;

namespace Gateway.Core.Interfaces;

public interface IVpnStorage
{
    Dictionary<Guid, List<string>> Connections { get; set; }
}