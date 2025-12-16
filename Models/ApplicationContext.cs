using Microsoft.EntityFrameworkCore;

namespace TransportRegistrator.Models
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Transport> Transports { get; set; }
        public DbSet<Lane> Lanes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Настройка уникальности имени пользователя
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Настройка кодировки для поддержки Unicode (русских символов)
            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .HasColumnType("TEXT COLLATE NOCASE"); // Для SQLite

            // Связь пользователя и транспорта
            modelBuilder.Entity<Transport>()
                .HasOne(t => t.User)
                .WithMany(u => u.Transports)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}