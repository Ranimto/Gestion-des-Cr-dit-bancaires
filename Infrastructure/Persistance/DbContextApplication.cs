using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Azure.Identity;
using Application.Interfaces;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;


namespace Infrastructure.Persistance
{
    /// <summary>
    /// ApplicationDbContext est un pont entre notre application et notre base de données.
    /// On met IdentityDbContext<IdentityUser> dans ton DbContextApplication pour intégrer directement le support de l’authentification et de la gestion des utilisateurs de ASP.NET Core Identity dans ton DbContext
    /// ajoute automatiquement toutes les tables et configurations nécessaires pour Identity dans ton DbContext.
    /// </summary>
    public class DbContextApplication : IdentityDbContext<UtilisateurIdentity, IdentityRole, string>, IApplicationDbContext
    {
        /// <summary>
        /// base(options), tu dis à ta classe DbContextApplication :
        /// Passe ces options au constructeur de la classe parente (DbContext) pour qu’elle sache comment se connecter à la base de données."
        /// </summary>
        /// <param name="options"></param>
        public DbContextApplication(DbContextOptions<DbContextApplication> options)
        : base(options) { }
        
        /// <summary>
        /// Liste des banques
        /// </summary>
        public DbSet<Banque> Banques { get; set; }
        /// <summary>
        /// Liste des Utilisateurs
        /// </summary>
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        /// <summary>
        /// Liste des Credits
        /// </summary>
        public DbSet<Credit> Credits { get; set; }
        /// <summary>
        /// Liste des AmortissementMensuels
        /// </summary>
        public DbSet<AmortissementMensuel> AmortissementMensuels { get; set; }
        /// <summary>
        /// Liste des HistoriqueCredits
        /// </summary>
        public DbSet<HistoriqueCredit>HistoriqueCredits { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<TransactionCredit> TransactionCredits { get; set; }


        // Implémentation de l’interface
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }


        #region OnModelCreating
        /// <summary>
        /// OnModelCreating
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // relation Utilisateur (Conseiller) ↔ Crédit
            modelBuilder.Entity<Credit>()
                .HasOne(c => c.Client)
                .WithMany(u => u.CreditsCommeClient)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Credit>()
                .HasOne(c => c.Conseiller)
                .WithMany(u => u.CreditsCommeConseiller)
                .HasForeignKey(c => c.ConseillerId)
                .OnDelete(DeleteBehavior.Restrict);
        

            // relation Crédit ↔ AmortissementMensuel
            modelBuilder.Entity<AmortissementMensuel>()
                .HasOne(c => c.Credit)
                .WithMany(c => c.Amortissements)
                .HasForeignKey(a => a.CreditId)
                .OnDelete(DeleteBehavior.Cascade);

            //relation entre Banque-credit
            modelBuilder.Entity<Credit>()
                .HasOne (c=>c.Banque)
                .WithMany(c => c.Credits)
                .HasForeignKey(c => c.BanqueId)
                .OnDelete(DeleteBehavior.Restrict);

            //relation entre HistoriqueCredit-credit
            modelBuilder.Entity<HistoriqueCredit>()
                .HasOne(c => c.Credit)
                .WithMany(c => c.HistoriqueCredits)
                .HasForeignKey(c => c.CreditId)
                .OnDelete(DeleteBehavior.Cascade);

            //relation entre Utilisateur-Banque
            modelBuilder.Entity<Utilisateur>()
                .HasOne(c => c.Banque)
                .WithMany(c => c.Utilisateurs)
                .HasForeignKey(c => c.BanqueId)
                .OnDelete(DeleteBehavior.Restrict);

            //relation entre RefreshToken-Banque
            modelBuilder.Entity<RefreshToken>()
                .HasOne(u=>u.Utilisateur)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(c => c.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);

            //relation entre Utilisateur-UtilisateurIdentity
            modelBuilder.Entity<Utilisateur>()
                .HasOne<UtilisateurIdentity>()            // référence à la classe Identity dans infra
                .WithMany()                        // IdentityUser n’a pas de collection Utilisateur
                .HasForeignKey(u => u.IdentityUserId)
                .IsRequired();

            // n=>1
             modelBuilder.Entity<TransactionCredit>()
                .HasOne(c=>c.Credit)
                .WithMany(c=>c.TransactionsCredit)
                .HasForeignKey(c=>c.CreditId)
                .OnDelete(DeleteBehavior.Restrict);

        }
            #endregion

        }
}
