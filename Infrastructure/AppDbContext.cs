using GestionDeStock.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Utilisateur> Utilisateurs { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<GestionnaireDeStock> GestionnairesDeStock { get; set; }
    public DbSet<Caissier> Caissiers { get; set; }
    public DbSet<Vente> Ventes { get; set; }
    public DbSet<Produit> Produits { get; set; }
    public DbSet<Demande> Demandes { get; set; }
    public DbSet<VenteProduit> VenteProduits { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Utilisateur>()
            .HasDiscriminator<string>("TypeUtilisateur")
            .HasValue<Utilisateur>("Utilisateur")
            .HasValue<Client>("Client")
            .HasValue<Caissier>("Caissier")
            .HasValue<GestionnaireDeStock>("Gestionnaire");

        modelBuilder.Entity<VenteProduit>()
            .HasKey(vp => new { vp.IdVente, vp.IdProduit });

        modelBuilder.Entity<VenteProduit>()
            .HasOne(vp => vp.Vente)
            .WithMany(v => v.VenteProduits)
            .HasForeignKey(vp => vp.IdVente)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VenteProduit>()
            .HasOne(vp => vp.Produit)
            .WithMany()
            .HasForeignKey(vp => vp.IdProduit)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Vente>()
            .HasOne(v => v.Client)
            .WithMany(c => c.Ventes)
            .HasForeignKey(v => v.IdClient)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Vente>()
            .HasOne(v => v.Caissier)
            .WithMany(c => c.Ventes)
            .HasForeignKey(v => v.IdCaissier)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Demande>()
            .HasOne(d => d.Caissier)
            .WithMany(c => c.Demandes)
            .HasForeignKey(d => d.IdCaissier)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Caissier>().HasData(
            new Caissier { Id = 1, Nom = "Daggaz", Prenom = "Yassine", NumTel = 24489782, CodeAuth = "C001" },
            new Caissier { Id = 2, Nom = "Daggaz", Prenom = "Rayen", NumTel = 24489783, CodeAuth = "C002" }
        );

        modelBuilder.Entity<GestionnaireDeStock>().HasData(
            new GestionnaireDeStock { Id = 3, Nom = "Admin", Prenom = "Stock", NumTel = 99999999, CodeAuth = "A001" }
        );

        modelBuilder.Entity<Produit>().HasData(
            new Produit { IdProduit = 1, Name = "Ordinateur Portable", Description = "Laptop 15 pouces, 16GB RAM", Stock = 10, Prix = 2500m },
            new Produit { IdProduit = 2, Name = "Souris sans fil", Description = "Souris ergonomique Bluetooth", Stock = 50, Prix = 45m },
            new Produit { IdProduit = 3, Name = "Clavier mécanique", Description = "Clavier rétroéclairé RGB", Stock = 30, Prix = 180m },
            new Produit { IdProduit = 4, Name = "Écran 24\"", Description = "Moniteur Full HD IPS", Stock = 15, Prix = 750m },
            new Produit { IdProduit = 5, Name = "Casque audio", Description = "Casque Bluetooth avec réduction de bruit", Stock = 25, Prix = 320m }
        );

        base.OnModelCreating(modelBuilder);
    }
}
