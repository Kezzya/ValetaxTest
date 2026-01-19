using Microsoft.EntityFrameworkCore;
using ValetaxTest.Models;

namespace ValetaxTest.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Node> Nodes { get; set; }
    public DbSet<ExceptionLog> ExceptionLogs { get; set; }
    public DbSet<UserCode> UserCodes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Node configuration
        modelBuilder.Entity<Node>(entity =>
        {
            entity.ToTable("Nodes");
            entity.HasIndex(n => new { n.TreeName, n.Name, n.ParentNodeId });

            entity.HasOne(n => n.ParentNode)
                .WithMany(n => n.Children)
                .HasForeignKey(n => n.ParentNodeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExceptionLog>(entity =>
        {
            entity.ToTable("ExceptionLogs");
            entity.HasIndex(e => e.EventId).IsUnique();
            entity.HasIndex(e => e.CreatedAt);
        });

        modelBuilder.Entity<UserCode>(entity =>
        {
            entity.ToTable("UserCodes");
            entity.HasIndex(u => u.Code).IsUnique();
        });

        modelBuilder.Entity<UserCode>().HasData(
            new UserCode { Id = 1, Code = "test-code-123", Username = "testuser" }
        );
    }
}
