using Microsoft.EntityFrameworkCore;
using NergizceTasarimlar.Core.Entities;

namespace NergizceTasarimlar.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }
    public DbSet<SiteSetting> SiteSettings { get; set; }
    public DbSet<AboutPage> AboutPages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Category
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Slug).HasMaxLength(200);
            entity.Property(e => e.ColorHex).HasMaxLength(10);
            entity.HasIndex(e => e.Slug).IsUnique();
        });

        // Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(250);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Slug).HasMaxLength(300);
            entity.HasIndex(e => e.Slug).IsUnique();

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ProductImage
        modelBuilder.Entity<ProductImage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ImagePath).IsRequired().HasMaxLength(500);

            entity.HasOne(e => e.Product)
                  .WithMany(p => p.Images)
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ContactMessage
        modelBuilder.Entity<ContactMessage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Subject).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Message).IsRequired();
        });

        // SiteSetting
        modelBuilder.Entity<SiteSetting>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Key).IsUnique();
        });

        // Seed verileri
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Kategoriler
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Battaniye", Slug = "battaniye", Description = "El örgüsü battaniyeler", ColorHex = "#C47A8E", DisplayOrder = 1, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
            new Category { Id = 2, Name = "Bebek Yelekleri", Slug = "bebek-yelekleri", Description = "Sevimli bebek yelekleri", ColorHex = "#8E84B2", DisplayOrder = 2, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
            new Category { Id = 3, Name = "Çanta", Slug = "canta", Description = "El yapımı örgü çantalar", ColorHex = "#72AFA6", DisplayOrder = 3, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
            new Category { Id = 4, Name = "Nakış", Slug = "nakis", Description = "El nakışı ürünler", ColorHex = "#C8916A", DisplayOrder = 4, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) }
        );

        // Site Ayarları
        modelBuilder.Entity<SiteSetting>().HasData(
            new SiteSetting { Id = 1, Key = "SiteTitle", Value = "Nergizce Tasarımlar", Description = "Site başlığı", GroupName = "Genel" },
            new SiteSetting { Id = 2, Key = "SiteDescription", Value = "El yapımı örgü, nakış ve bebek ürünleri", Description = "Site açıklaması", GroupName = "Genel" },
            new SiteSetting { Id = 3, Key = "ContactEmail", Value = "info@nergizce.com", Description = "İletişim e-posta", GroupName = "İletişim" },
            new SiteSetting { Id = 4, Key = "ContactPhone", Value = "+90 555 000 0000", Description = "Telefon numarası", GroupName = "İletişim" },
            new SiteSetting { Id = 5, Key = "ContactAddress", Value = "Türkiye", Description = "Adres", GroupName = "İletişim" },
            new SiteSetting { Id = 6, Key = "InstagramUrl", Value = "#", Description = "Instagram linki", GroupName = "Sosyal Medya" },
            new SiteSetting { Id = 7, Key = "FacebookUrl", Value = "#", Description = "Facebook linki", GroupName = "Sosyal Medya" },
            new SiteSetting { Id = 8, Key = "WhatsAppNumber", Value = "+905550000000", Description = "WhatsApp numarası", GroupName = "Sosyal Medya" },
            new SiteSetting { Id = 9, Key = "AdminUsername", Value = "admin", Description = "Admin kullanıcı adı", GroupName = "Admin" },
            new SiteSetting { Id = 10, Key = "AdminPassword", Value = "Nergizce2024!", Description = "Admin şifresi", GroupName = "Admin" },
            new SiteSetting { Id = 11, Key = "HeroTitle", Value = "Anneannenin Sıcaklığıyla El Yapımı Tasarımlar", Description = "Ana sayfa büyük başlık", GroupName = "Anasayfa" },
            new SiteSetting { Id = 12, Key = "HeroSubtitle", Value = "Örgü, Nakış ve Bebek Ürünleri", Description = "Ana sayfa alt başlık", GroupName = "Anasayfa" },
            new SiteSetting { Id = 13, Key = "FooterText", Value = "© 2024 Nergizce Tasarımlar. Tüm hakları saklıdır.", Description = "Footer yazısı", GroupName = "Genel" },
            new SiteSetting { Id = 14, Key = "MetaKeywords", Value = "örgü, nakış, bebek yeleği, el yapımı, handmade", Description = "Meta keywords", GroupName = "SEO" },
            new SiteSetting { Id = 15, Key = "LogoPath", Value = "/images/site/logo.png", Description = "Logo yolu", GroupName = "Genel" }
        );

        // AboutPage
        modelBuilder.Entity<AboutPage>().HasData(
            new AboutPage
            {
                Id = 1,
                Title = "Merhaba, Ben Nergiz!",
                Content = "<p>El işi sevgisi küçüklüğümden beri içimde var. Yıllar içinde öğrendiğim örgü ve nakış tekniklerini sevdiklerimi için yapıyor, şimdi ise sizlerle paylaşıyorum.</p><p>Her ürün, sabır ve sevgiyle örülmüş; her ilmek, kalpten geliyor. Bebek yeleklerinden renkli örgülere, ince nakışlara kadar el işinin her dalında çalışıyorum.</p>",
                UpdatedAt = new DateTime(2024, 1, 1)
            }
        );
    }
}
