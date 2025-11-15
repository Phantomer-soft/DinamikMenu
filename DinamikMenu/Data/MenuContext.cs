using DinamikMenu.Models;
using Microsoft.EntityFrameworkCore;

namespace DinamikMenu.Data
{
    public class MenuContext : DbContext  //DB CONTEXT TEN MİRAS ALMA 
    {
        public MenuContext(DbContextOptions<MenuContext> options) : base(options) // base optionsdan miras alma
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<YemekTarif>().HasKey(yt=> new 
            { 
                yt.YemekId,
                yt.TarifId 
            
            }); //KISALTMA KULLANARAK ÇOKTAN ÇOKA İLİŞKİYİ TANIMLAMA

            modelBuilder.Entity<YemekTarif>()
                .HasOne(yt => yt.Yemek) //YemekTarifin bir yemeği vardır
                .WithMany(y => y.YemekTarifler) //Yemeklerin birden fazla yemek tarifi olabilir
                .HasForeignKey(yt => yt.YemekId); //YemekTarifin yabancı anahtarı Yemeklerin Id'sidir

            modelBuilder.Entity<YemekTarif>()
                .HasOne(t => t.Tarif)
                .WithMany(yt => yt.YemekTarifler) 
                .HasForeignKey(t => t.TarifId);

            modelBuilder.Entity<Yemekler>().HasData(
                new Yemekler { Id = 1, YemekAdi = "Adana Kebap", Resimlink = "https://www.serafettinkucuktas.com.tr/SadeceHtml/gorsel/adanakebap.png", Fiyat = 180}
                );
            modelBuilder.Entity<Tarif>().HasData(
                new Tarif { Id = 1, Yapilis = "Kıyma, baharatlar ve ince doğranmış soğanla hazırlanan Adana kebap, şişe geçirilip mangalda pişirilir. Yanında sumaklı soğan, közlenmiş biber ve domatesle servis edilir." },
                new Tarif { Id = 2, Yapilis = "Tavuk göğsü, yoğurt, mayonez, sarımsak ve baharatlarla marine edilir. Izgarada pişirilen tavuklar, lavaş ekmeği içinde sebzelerle birlikte sunulur." }
                );
            modelBuilder.Entity<YemekTarif>().HasData(
                new YemekTarif { YemekId = 1, TarifId = 1},
                new YemekTarif { YemekId = 1, TarifId = 2 }
                );

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<YemekTarif> YemekTarifler { get; set; }
        public DbSet<Tarif> Tarifler { get; set; }
        public DbSet <Yemekler> Yemekler { get; set; }
    }
}
