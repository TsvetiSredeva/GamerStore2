using Microsoft.EntityFrameworkCore;

namespace GamerStore2.Models
{
    public class GamerDbContext : DbContext
    {
        public GamerDbContext(DbContextOptions<GamerDbContext> options) : base(options)
        {
        }

        public GamerDbContext()
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().ToTable("products"); // С малки букви

            // НАЛИВАНЕ НА ПРИМЕРНИ ПРОДУКТИ С РАБОТЕЩИ СНИМКИ
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Logitech G Pro X Superlight",
                    Category = "Мишки",
                    Price = 148.27m,
                    Description = "Ултра лека геймърска мишка, 25600 DPI",
                    ImageUrl = "/images/mouse.jpg" 
                },
                new Product
                {
                    Id = 2,
                    Name = "Razer Huntsman V2",
                    Category = "Клавиатури",
                    Price = 178.95m,
                    Description = "Оптична геймърска клавиатура с червени суичове",
                    ImageUrl = "https://unsplash.com"
                },
                new Product
                {
                    Id = 3,
                    Name = "HyperX Cloud II",
                    Category = "Слушалки",
                    Price = 81.80m,
                    Description = "Геймърски слушалки със 7.1 виртуален съраунд звук",
                    ImageUrl = "https://unsplash.com"
                },
                new Product
                {
                    Id = 4,
                    Name = "Razer DeathAdder V3 Pro",
                    Category = "Мишки",
                    Price = 163.61m,
                    Description = "Ергономична безжична мишка, 30000 DPI Focus Pro сензор",
                    ImageUrl = "/images/mouse1.jpg" // 
                },
                new Product
                {
                    Id = 5,
                    Name = "SteelSeries Aerox 3 Wireless",
                    Category = "Мишки",
                    Price = 102.25m,
                    Description = "Водоустойчива олекотена мишка с дупки тип пчелна пита",
                    ImageUrl = "https://unsplash.com"
                },
                new Product
                {
                    Id = 6,
                    Name = "ASUS ROG Gladius III",
                    Category = "Мишки",
                    Price = 92.03m,
                    Description = "Геймърска мишка със сменяеми суичове и RGB подсветка",
                    ImageUrl = "https://unsplash.com"
                }
            );
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySQL("server=localhost;port=3306;database=GamerStoreDb;user=root;password=Mama0895815711mama");
            }
        }
    }
}
