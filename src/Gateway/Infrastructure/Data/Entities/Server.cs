    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Text.Json;
    using Gateway.Core.Entities;
    using Gateway.Infrastructure.Services;

    namespace Gateway.Infrastructure.Data.Entities;

    public class Server
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [StringLength(24)]
        public required string LocationId { get; set; }
        
        [ForeignKey("LocationId")]
        public Location? Location { get; set; }
        
        [StringLength(21)]
        public required string IpV4Address { get; set; }
        
        [StringLength(49)]
        public required string IpV6Address { get; set; }
        
        public required uint DawPort { get; set; }

        public List<VpnProtocol> SupportedProtocols { get; set; } = new();
        public string SecretKey { get; set; } = Generator.GenerateRandomString(64);
        
        // v2 addition. Now all servers have theirown settings. That's more correct than it was
        public List<ProtocolSettings> ProtocolSettings { get; set; } = new();
        public bool IsAvailable { get; set; } = true;
    }