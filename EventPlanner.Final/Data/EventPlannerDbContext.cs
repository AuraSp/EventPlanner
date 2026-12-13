using Microsoft.EntityFrameworkCore;
using EventPlanner.Final.Models;

public class EventPlannerDbContext(DbContextOptions<EventPlannerDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventTask> EventTasks => Set<EventTask>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        //each event belongs to one user
        builder.Entity<Event>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(e => e.UserId);

        //each task belongs to one event
        builder.Entity<EventTask>()
            .HasOne(t => t.Event)
            .WithMany()
            .HasForeignKey(t => t.EventId);

        //two users cannot have the same username
        builder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}
