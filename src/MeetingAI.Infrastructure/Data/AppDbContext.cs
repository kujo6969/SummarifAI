using Microsoft.EntityFrameworkCore;
using MeetingAI.Core.Entities;

namespace MeetingAI.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Meeting> Meetings => Set<Meeting>();
}