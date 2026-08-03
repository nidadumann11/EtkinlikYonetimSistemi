using Microsoft.EntityFrameworkCore;
using EtkinlikYonetim.Core.Entities;

namespace EtkinlikYonetim.DataAccess.Context
{
    public class EtkinlikDbContext : DbContext
    {
        public EtkinlikDbContext(DbContextOptions<EtkinlikDbContext> options) : base(options)
        {
        }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Etkinlik> Etkinlikler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Kullanıcı Tablosu Kuralları
            modelBuilder.Entity<Kullanici>(entity =>
            {
                entity.HasKey(k => k.Id);
                entity.Property(k => k.AdSoyad).IsRequired();
                entity.Property(k => k.Eposta).IsRequired();
                
                // E-posta adresinin benzersiz (Unique) olmasını sağlıyoruz
                entity.HasIndex(k => k.Eposta).IsUnique();
            });

            // Etkinlik Tablosu Kuralları
            modelBuilder.Entity<Etkinlik>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                // Başlık en fazla 255 karakter olabilir[cite: 1]
                entity.Property(e => e.Baslik).IsRequired().HasMaxLength(255);
                
                // Kısa açıklama en fazla 512 karakter olabilir[cite: 1]
                entity.Property(e => e.KisaAciklama).IsRequired().HasMaxLength(512);
                
                entity.Property(e => e.UzunAciklama).IsRequired();

                // İlişki Yönetimi (Foreign Key)[cite: 1]
                // Bir etkinliğin bir oluşturanı vardır, bir kullanıcının birçok etkinliği olabilir.
                entity.HasOne(e => e.OlusturanKullanici)
                      .WithMany(k => k.Etkinlikler)
                      .HasForeignKey(e => e.OlusturanKullaniciId)
                      .OnDelete(DeleteBehavior.Cascade); // Kullanıcı silinirse etkinlikleri de silinsin
            });
        }
    }
}