using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure
{
    public class FakturisanjeContext : IdentityDbContext<Korisnik>
    {
        public DbSet<Faktura> Fakture { get; set; }
        public DbSet<StavkaFakture> StavkeFakture { get; set; }
        public DbSet<Artikal> Artikli { get; set; }
        public DbSet<Kupac> Kupci { get; set; }
        public DbSet<FizickoLice> FizickaLica { get; set; }
        public DbSet<PravnoLice> PravnaLica { get; set; }
        public DbSet<Drzava> Drzave { get; set; }
        public DbSet<Opstina> Opstine { get; set; }
        public DbSet<Valuta> Valute { get; set; }
        public DbSet<NacinPlacanja> NaciniPlacanja { get; set; }
        public DbSet<VrstaDokumenta> VrsteDokumenta { get; set; }
        public DbSet<Magacin> Magacini { get; set; }
        public DbSet<JedinicaMere> JediniceMere { get; set; }
        public DbSet<PoreskaStopa> PoreskeStope { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Fakturisanje; Integrated Security=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Faktura>()
                .HasMany(f => f.Artikli)
                .WithMany()
                .UsingEntity<StavkaFakture>(s =>
                {
                    s.HasKey(x => new { x.FakturaId, x.ArtikalId });
                    s.HasOne(x => x.Faktura).WithMany(f => f.Stavke).HasForeignKey(x => x.FakturaId);
                    s.HasOne(x => x.Artikal).WithMany().HasForeignKey(x => x.ArtikalId).OnDelete(DeleteBehavior.Restrict);
                    s.HasOne(x => x.PoreskaStopa).WithMany().HasForeignKey(x => x.PoreskaStopaId).OnDelete(DeleteBehavior.Restrict);
                    s.Property(x => x.Kolicina).HasPrecision(18, 2);
                    s.Property(x => x.CenaPoJedinici).HasPrecision(18, 2);

                }
                );
            modelBuilder.Entity<Faktura>().HasOne(f => f.Kupac).WithMany().HasForeignKey(f => f.KupacId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Faktura>().HasOne(f => f.Valuta).WithMany().HasForeignKey(f => f.ValutaId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Faktura>().HasOne(f => f.NacinPlacanja).WithMany().HasForeignKey(f => f.NacinPlacanjaId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Faktura>().HasOne(f => f.VrstaDokumenta).WithMany().HasForeignKey(f => f.VrstaDokumentaId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Faktura>().HasOne(f => f.Magacin).WithMany().HasForeignKey(f => f.MagacinId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Artikal>().HasOne(a => a.JedinicaMere).WithMany().HasForeignKey(a => a.JedinicaMereId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Kupac>().HasOne(k => k.Opstina).WithMany().HasForeignKey(k => k.OpstinaId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Opstina>().HasOne(o => o.Drzava).WithMany().HasForeignKey(o => o.DrzavaId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Kupac>()
                .HasDiscriminator<string>("TipKupca")
                .HasValue<FizickoLice>("Fizicko")
                .HasValue<PravnoLice>("Pravno");

            modelBuilder.Entity<PoreskaStopa>().Property(p => p.Procenat).HasPrecision(5, 2);
            
            modelBuilder.Entity<Drzava>().HasData(new Drzava { Id = 1, Oznaka = "SRB", Naziv = "Srbija" });
            
            modelBuilder.Entity<Opstina>().HasData(
                new Opstina { Id = 1, Oznaka = "VRA", Naziv = "Vracar", DrzavaId = 1 },
                new Opstina { Id = 2, Oznaka = "NBG", Naziv = "Novi Beograd", DrzavaId = 1 });
            
            modelBuilder.Entity<Valuta>().HasData(
                new Valuta { Id = 1, Oznaka = "RSD", Naziv = "Srpski dinar" },
                new Valuta { Id = 2, Oznaka = "EUR", Naziv = "Evro" });
            
            modelBuilder.Entity<NacinPlacanja>().HasData(
                new NacinPlacanja { Id = 1, Oznaka = "VIR", Naziv = "Virman" },
                new NacinPlacanja { Id = 2, Oznaka = "GOT", Naziv = "Gotovina" });
            
            modelBuilder.Entity<VrstaDokumenta>().HasData(new VrstaDokumenta { Id = 1, Oznaka = "FAK", Naziv = "Faktura" },
                new VrstaDokumenta { Id = 2, Oznaka = "AVR", Naziv = "Avansni racun" });

            modelBuilder.Entity<Magacin>().HasData(
                new Magacin {Id=1,Oznaka="CM", Naziv="Centralni magacin" });

            modelBuilder.Entity<JedinicaMere>().HasData(
                new JedinicaMere { Id=1, Oznaka="KOM", Naziv="Komad"},
                new JedinicaMere { Id=2, Oznaka="KG", Naziv="Kilogram"});

            modelBuilder.Entity<PoreskaStopa>().HasData(
                new PoreskaStopa {Id=1, Oznaka="OPS", Naziv="Opsta stopa",Procenat=20},
                new PoreskaStopa { Id=2, Oznaka="POS", Naziv="Posebna stopa", Procenat=10});



        }
    }
       
}
