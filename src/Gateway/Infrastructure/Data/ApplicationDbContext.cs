


using Gateway.Core.Entities;
using Gateway.Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Location = Gateway.Infrastructure.Data.Entities.Location;

namespace Gateway.Infrastructure.Data;

using Location = Entities.Location;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Rate> Rates { get; set; }
    public DbSet<ProtocolSettings> ProtocolsSettings { get; set; }
    public DbSet<Key> Keys { get; set; }
    public DbSet<Server> Servers { get; set; }
    public DbSet<Mail> Mails { get; set; }
    
    public DbSet<Location> Locations { get; set; }
    
    public DbSet<Token> Tokens { get; set; }
    public DbSet<LoginHistory> LoginHistories { get; set; }
    
    public DbSet<ApiToken> ApiTokens { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProtocolSettings>()
            .HasKey(x => new { x.ServerId, x.Protocol });
        
        modelBuilder.Entity<Key>().HasOne(e => e.ProtocolSettings).WithMany()
            .HasForeignKey(k => new { k.ServerId, k.Protocol })
            .HasPrincipalKey(p => new { p.ServerId, p.Protocol });
        
        /*var listToArrayConverter = new ValueConverter<List<VpnProtocol>, string[]>(
            v => v.Select(e => e.ToString()).ToArray(),
            v => v.Select(e => Enum.Parse<VpnProtocol>(e)).ToList());
        
        modelBuilder.Entity<Server>(entity =>
        {
            var property = entity.Property(e => e.SupportedProtocols);
            property.HasConversion(listToArrayConverter);
            property.Metadata.SetValueComparer(listComparer); // Вызов отдельно
            property.HasColumnType("text[]"); // PostgreSQL массив строк
        });*/
    }
}