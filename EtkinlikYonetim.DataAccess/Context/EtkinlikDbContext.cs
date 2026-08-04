using Microsoft.EntityFrameworkCore;
using EtkinlikYonetim.Core.Entities;

namespace EtkinlikYonetim.DataAccess.Context
{
    public class EtkinlikDbContext : DbContext
    {
        public EtkinlikDbContext(DbContextOptions<EtkinlikDbContext> options) : base(options)
        {
        }

        public DbSet<Etkinlik> Etkinlikler { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Kullanıcı Tablosu Kuralları
            modelBuilder.Entity<Kullanici>(entity =>
            {
                entity.HasKey(k => k.Id);
                entity.HasIndex(k => k.Eposta).IsUnique();
            });

            // Etkinlik Tablosu Kuralları
            modelBuilder.Entity<Etkinlik>(entity =>
            {
                entity.HasKey(e => e.Id);

                // Başlık zorunlu ve en fazla 255 karakter
                entity.Property(e => e.Baslik).IsRequired().HasMaxLength(255);

                // Kısa açıklama en fazla 512 karakter
                entity.Property(e => e.KisaAciklama).HasMaxLength(512);

                // Detaylı açıklama alanı
                entity.Property(e => e.UzunAciklama);

                // İlişki Yönetimi (Foreign Key)
                entity.HasOne(e => e.OlusturanKullanici)
                      .WithMany(k => k.Etkinlikler)
                      .HasForeignKey(e => e.OlusturanKullaniciId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}