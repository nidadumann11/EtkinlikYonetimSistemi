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

            
            modelBuilder.Entity<Kullanici>(entity =>
            {
                entity.HasKey(k => k.Id);
                entity.HasIndex(k => k.Eposta).IsUnique();
            });

           
            modelBuilder.Entity<Etkinlik>(entity =>
            {
                entity.HasKey(e => e.Id);

                
                entity.Property(e => e.Baslik).IsRequired().HasMaxLength(255);

                
                entity.Property(e => e.KisaAciklama).HasMaxLength(512);

               
                entity.Property(e => e.UzunAciklama);

                
                entity.HasOne(e => e.OlusturanKullanici)
                      .WithMany(k => k.Etkinlikler)
                      .HasForeignKey(e => e.OlusturanKullaniciId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}