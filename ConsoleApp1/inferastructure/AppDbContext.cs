using ConsoleApp1.Entities;
using Microsoft.EntityFrameworkCore;


namespace ConsoleApp1.inferastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<Card> Cards { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=DESKTOP-A0067M7\\SQLEXPRESS;Initial Catalog=NewDB;Integrated Security=True;" +
                    "Trust Server Certificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Card configuration
            modelBuilder.Entity<Card>(entity =>
            {
                entity.HasKey(e => e.CardNumber);
                entity.Property(e => e.CardNumber)
                    .HasMaxLength(16)
                    .IsRequired();
                entity.Property(e => e.HolderName)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            // Transaction configuration
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.TransactionId);
                entity.Property(e => e.TransactionId)
                    .ValueGeneratedOnAdd();

                // Relationships
                entity.HasOne<Card>()
                    .WithMany()
                    .HasForeignKey(t => t.SourceCardNumber)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Card>()
                    .WithMany()
                    .HasForeignKey(t => t.DestinationCardNumber)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
