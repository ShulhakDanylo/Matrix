using Microsoft.EntityFrameworkCore;
using Matrix.DAL.Entities;

namespace Matrix.DAL.Data;

public class MatrixDbContext : DbContext
{
    public MatrixDbContext(DbContextOptions<MatrixDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<TaskRecord> Tasks { get; set; }
    
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    
    public DbSet<User> Users { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MatrixDbContext).Assembly);
    }
}