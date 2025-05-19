using ExamMazeProjectWebservice.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamMazeProjectWebservice
{
    public class MazeDbContext : DbContext
    {
        public MazeDbContext(DbContextOptions<MazeDbContext> options)
        : base(options)
        {
        }

        public DbSet<Maze> Mazes { get; set; }
        public DbSet<MazeTile> MazeTiles { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<GameSession> GameSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Maze>(entity =>
            {
                entity.HasKey(m => m.Name);

                entity.Property(m => m.Name)
                      .HasMaxLength(30)
                      .IsRequired();

                entity.Property(m => m.CreatedAt)
                      .IsRequired();

                entity.Property(m => m.RowVersion)
                      .IsRowVersion();
            });

            modelBuilder.Entity<Player>(entity =>
            {
                entity.HasKey(p => p.Name);

                entity.Property(p => p.Name)
                      .HasMaxLength(30)
                      .IsRequired();

                entity.Property(p => p.CreatedAt)
                      .IsRequired();

                entity.Property(p => p.RowVersion)
                      .IsRowVersion();
            });

            modelBuilder.Entity<MazeTile>(entity =>
            {
                entity.Property(mt => mt.MazeName).IsRequired();

                entity.HasKey(mt => new { mt.MazeName, mt.RowIndex, mt.ColumnIndex });

                entity.Property(mt => mt.RowIndex)
                      .IsRequired();

                entity.Property(mt => mt.ColumnIndex)
                      .IsRequired();

                entity.Property(mt => mt.TileType)
                      .HasMaxLength(1)
                      .IsRequired();

                entity.HasOne(mt => mt.Maze)
                      .WithMany(m => m.Tiles)
                      .HasForeignKey(mt => mt.MazeName)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.ToTable(t => t.HasCheckConstraint("CK_MazeTile_TileType", "TileType IN ('W', 'T')"));
            });

            modelBuilder.Entity<GameSession>().HasKey(sc => new { sc.PlayerName, sc.MazeName });
        }
    }
}
