using Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Domain.Entities
{
    /// <summary>
    /// Credit classe 
    /// </summary>
    public class Credit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        [Required]
        public int DureeMois { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal TauxInteretAnnuel { get; set; }

        [Required]
        [MaxLength(50)]
        public EtatsCredit Etat { get; set; } 

        [Required]
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        public DateTime DateValidation { get; set; }

        public decimal Mensualite { get; set; }
        public DateTime DateDemande { get; set; }
        public int Score { get; set; }
        public string? Commentaire { get; set; }
        public DateTime ReponseDate { get; set; }

        #region Relations 
        /// <summary>
        /// ClientId du credit
        /// </summary>
        [Required]
        public int ClientId { get; set; }

        /// <summary>
        /// Client du credit 
        /// </summary>
        [ForeignKey(nameof(ClientId))]
        public Utilisateur Client { get; set; } = null!;

        /// <summary>
        /// ConseillerIddu credit
        /// </summary>
        public int? ConseillerId { get; set; }

        /// <summary>
        /// Conseiller du credit
        /// </summary>
        [ForeignKey(nameof(ConseillerId))]
        public Utilisateur? Conseiller { get; set; }
        /// <summary>
        /// Liste des amortissements du credit 
        /// </summary>
        public ICollection<AmortissementMensuel> Amortissements { get; set; } = new List<AmortissementMensuel>();

        /// <summary>
        /// Liste des historiques du credit
        /// </summary>
        public ICollection<HistoriqueCredit> HistoriqueCredits { get; set; } = new List<HistoriqueCredit>();
        /// <summary>
        /// Transactions du Credit
        /// </summary>
        public ICollection<TransactionCredit> TransactionsCredit { get; set; } = new List<TransactionCredit>();

        /// <summary>
        /// BanqueId du credit
        /// </summary>
        public int? BanqueId { get; set; }

        /// <summary>
        /// banque du credit
        /// </summary>
        [ForeignKey(nameof(BanqueId))]
        public Banque? Banque { get; set; }
        /// <summary>
        /// Est Deja Deboursé
        /// </summary>
        public bool EstDejaDebourse { get; set; }

        #endregion



    }
}
