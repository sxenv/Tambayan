using Microsoft.EntityFrameworkCore;
using Tambayan.Models;

namespace Tambayan.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<CrowdPulse> CrowdPulses => Set<CrowdPulse>();
    public DbSet<VenueReview> VenueReviews => Set<VenueReview>();
    public DbSet<VenueQuestion> VenueQuestions => Set<VenueQuestion>();
    public DbSet<SpotList> SpotLists => Set<SpotList>();
    public DbSet<PlaceEntry> PlaceEntries => Set<PlaceEntry>();
    public DbSet<Friendship> Friendships => Set<Friendship>();
    public DbSet<Notification> Notifications => Set<Notification>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasKey(u => u.UserID);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Venue>()
            .HasKey(v => v.VenueID);

        modelBuilder.Entity<Venue>()
            .HasOne(v => v.Owner)
            .WithMany(u => u.OwnedVenues)
            .HasForeignKey(v => v.OwnerID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CrowdPulse>()
            .HasKey(cp => cp.PulseID);

        modelBuilder.Entity<CrowdPulse>()
            .HasOne(cp => cp.Venue)
            .WithMany(v => v.CrowdPulses)
            .HasForeignKey(cp => cp.VenueID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CrowdPulse>()
            .HasOne(cp => cp.User)
            .WithMany(u => u.CrowdPulses)
            .HasForeignKey(cp => cp.UserID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VenueReview>()
            .HasKey(vr => vr.ReviewID);

        modelBuilder.Entity<VenueReview>()
            .HasOne(vr => vr.Venue)
            .WithMany(v => v.Reviews)
            .HasForeignKey(vr => vr.VenueID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VenueReview>()
            .HasOne(vr => vr.User)
            .WithMany(u => u.Reviews)
            .HasForeignKey(vr => vr.UserID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VenueQuestion>()
            .HasKey(vq => vq.QuestionID);

        modelBuilder.Entity<VenueQuestion>()
            .HasOne(vq => vq.Venue)
            .WithMany(v => v.Questions)
            .HasForeignKey(vq => vq.VenueID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VenueQuestion>()
            .HasOne(vq => vq.AskedByUser)
            .WithMany(u => u.QuestionsAsked)
            .HasForeignKey(vq => vq.AskedByUserID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SpotList>()
            .HasKey(sl => sl.ListID);

        modelBuilder.Entity<SpotList>()
            .HasOne(sl => sl.User)
            .WithMany(u => u.SpotLists)
            .HasForeignKey(sl => sl.UserID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SpotList>()
            .HasOne(sl => sl.Venue)
            .WithMany(v => v.SpotLists)
            .HasForeignKey(sl => sl.VenueID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PlaceEntry>().HasKey(p => p.PlaceEntryID);

        modelBuilder.Entity<PlaceEntry>()
            .HasIndex(p => new { p.UserID, p.VenueID, p.ListType })
            .IsUnique();

        modelBuilder.Entity<PlaceEntry>()
            .HasOne(p => p.User)
            .WithMany(u => u.PlaceEntries)
            .HasForeignKey(p => p.UserID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PlaceEntry>()
            .HasOne(p => p.Venue)
            .WithMany()
            .HasForeignKey(p => p.VenueID)
            .OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<Friendship>().HasKey(f => f.FriendshipID);

        modelBuilder.Entity<Friendship>()
            .HasIndex(f => new { f.RequesterID, f.AddresseeID })
            .IsUnique();

        modelBuilder.Entity<Friendship>()
            .HasOne(f => f.Requester)
            .WithMany()
            .HasForeignKey(f => f.RequesterID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Friendship>()
            .HasOne(f => f.Addressee)
            .WithMany()
            .HasForeignKey(f => f.AddresseeID)
            .OnDelete(DeleteBehavior.Restrict);

        // Places that existed before admin approval was added stay visible:
        // the database default is "Approved". New places always set their status explicitly.
        modelBuilder.Entity<Venue>()
            .Property(v => v.ApprovalStatus)
            .HasDefaultValue(SubmissionStatus.Approved);

        modelBuilder.Entity<Notification>().HasKey(n => n.NotificationID);

        modelBuilder.Entity<Notification>()
            .HasIndex(n => new { n.UserID, n.IsRead });

        modelBuilder.Entity<Notification>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(n => n.UserID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
