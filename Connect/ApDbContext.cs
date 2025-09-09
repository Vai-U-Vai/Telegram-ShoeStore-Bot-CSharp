using Microsoft.EntityFrameworkCore;
using Serilog;
using Shoes_Telegram_bot_WpfApp.ShoesStorage;
using System.Configuration;
using DbContext = Microsoft.EntityFrameworkCore.DbContext;
namespace Shoes_Telegram_bot_WpfApp.Connect
{
    public class ApDbContext : DbContext
    {
        public DbSet<Shoes> Shoes { get; set; }
        public DbSet<Size> Sizes { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<ShoeSize> ShoeSizes { get; set; }

        public ApDbContext(DbContextOptions<ApDbContext> options)
            : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                optionsBuilder.UseSqlServer(connectionString).LogTo(message => Log.Information(message), Microsoft.Extensions.Logging.LogLevel.Information);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Составной первичный ключ для ShoeSize
            modelBuilder.Entity<ShoeSize>()
                .HasKey(ss => new { ss.ShoesId, ss.SizeId, ss.StoreId });

            // обязательная связь с Shoes
            modelBuilder.Entity<ShoeSize>()
                .HasOne(ss => ss.Shoes) 
                .WithMany(s => s.ShoeSizes)
                .HasForeignKey(ss => ss.ShoesId)
                .IsRequired();

            // Обязательная связь с Size
            modelBuilder.Entity<ShoeSize>()
                .HasOne(ss => ss.Size) 
                .WithMany(sz => sz.ShoeSizes)
                .HasForeignKey(ss => ss.SizeId)
                .IsRequired();

            // Необязательная связь с Store
            modelBuilder.Entity<ShoeSize>()
                .HasOne(ss => ss.Store) 
                .WithMany(st => st.ShoeSizes)
                .HasForeignKey(ss => ss.StoreId)
                .IsRequired(false);

            // Добавление уникального индекса для артикула в таблице Shoes
            modelBuilder.Entity<Shoes>()
                .HasIndex(s => s.Article)
                .IsUnique();
        }

    }
}
