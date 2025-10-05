using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Application.Interfaces
{
    /// <summary>
    /// Dans l’interface (IApplicationDbContext) → uniquement { get; } car on lit les DbSet, on ne les réaffecte pas.
    /// Dans l’implémentation (DbContextApplication) → { get; set; } car EF Core a besoin de les initialiser et de les configurer.
    /// </summary>
    public interface IApplicationDbContext
    {

        /// <summary>
        /// Liste des banques
        /// </summary>
        public DbSet<Banque> Banques { get;}
        /// <summary>
        /// Liste des Utilisateurs
        /// </summary>
        public DbSet<Utilisateur> Utilisateurs { get; }
        /// <summary>
        /// Liste des Credits
        /// </summary>
        public DbSet<Credit> Credits { get;  }
        /// <summary>
        /// Liste des AmortissementMensuels
        /// </summary>
        public DbSet<AmortissementMensuel> AmortissementMensuels { get;  }
        /// <summary>
        /// Liste des HistoriqueCredits
        /// </summary>
        public DbSet<HistoriqueCredit> HistoriqueCredits { get; }

        /// <summary>
        /// Liste des Transactions Credit
        /// </summary>
        public DbSet<TransactionCredit> TransactionCredits { get; }
        /// <summary>
        /// SaveChangesAsync
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);


    }
}
