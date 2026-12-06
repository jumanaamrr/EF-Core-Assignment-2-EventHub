using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using var db = new EventHubContext();
db.Database.EnsureCreated();
Console.WriteLine($"EventHub ready. Organizers: {db.Organizers.Count()}, attendees: {db.Attendees.Count()}");

[Table("EventOrganizers")]
public class Organizer
{
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = "";
    [MaxLength(150)]
    public string? CompanyName { get; set; }
    public bool IsVerified { get; set; }
    public OrganizerProfile? Profile { get; set; }
    public ICollection<Event> Events { get; } = new List<Event>();
}

public class Attendee
{
    public int Id { get; set; }
    [Required, MaxLength(150)]
    public string FullName { get; set; } = "";
    [Required, MaxLength(200)]
    public string Email { get; set; } = "";
    [Required, MaxLength(150)]
    public string Street { get; set; } = "";
    [Required, MaxLength(100)]
    public string City { get; set; } = "";
    [Required, MaxLength(100)]
    public string Country { get; set; } = "";
    [Required, MaxLength(20), Column("ZipCode")]
    public string PostalCode { get; set; } = "";
    [NotMapped]
    public string FullAddress => $"{Street}, {City}, {Country}, {PostalCode}";
    public Badge? Badge { get; set; }
}

public class OrganizerProfile
{
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
    public string? Biography { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? LogoUrl { get; set; }
}

public class Event
{
    public int Id { get; set; }
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int MaximumAttendees { get; set; }
}

public enum BadgeTier { Standard, VIP }

public class Badge
{
    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = null!;
    public string BadgeNumber { get; set; } = "";
    public DateTime IssuedOn { get; set; }
    public BadgeTier Tier { get; set; }
}

public class EventHubContext : DbContext
{
    public DbSet<Organizer> Organizers => Set<Organizer>();
    public DbSet<OrganizerProfile> OrganizerProfiles => Set<OrganizerProfile>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Attendee> Attendees => Set<Attendee>();
    public DbSet<Badge> Badges => Set<Badge>();
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(Environment.GetEnvironmentVariable("EFCORE_CONNECTION_STRING")
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=EfCoreAssignment2;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.ApplyConfiguration(new EventConfiguration());
        model.Entity<OrganizerProfile>(profile =>
        {
            profile.HasKey(p => p.OrganizerId);
            profile.Property(p => p.Biography).HasMaxLength(1000);
            profile.Property(p => p.WebsiteUrl).HasMaxLength(500);
            profile.Property(p => p.LogoUrl).HasMaxLength(500);
            profile.HasOne(p => p.Organizer).WithOne(o => o.Profile)
                .HasForeignKey<OrganizerProfile>(p => p.OrganizerId);
        });
        model.Entity<Badge>(badge =>
        {
            badge.HasKey(b => b.AttendeeId);
            badge.Property(b => b.BadgeNumber).IsRequired().HasMaxLength(50);
            badge.HasIndex(b => b.BadgeNumber).IsUnique();
            badge.Property(b => b.Tier).HasConversion<string>().HasMaxLength(8);
            badge.HasOne(b => b.Attendee).WithOne(a => a.Badge)
                .HasForeignKey<Badge>(b => b.AttendeeId);
        });
    }
}

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> entity)
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
        entity.Property(e => e.Description).IsRequired();
        entity.HasOne(e => e.Organizer).WithMany(o => o.Events)
            .HasForeignKey(e => e.OrganizerId);
    }
}
