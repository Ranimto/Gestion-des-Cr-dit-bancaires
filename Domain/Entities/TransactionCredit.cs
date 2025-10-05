using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    /// <summary>
    /// Représente une transaction de décaissement liée à un crédit.
    /// </summary>
    public class TransactionCredit
    {
        /// <summary>
        /// Identifiant unique de la transaction
        /// </summary>
        [Required]
        [Key]
        public int TransactionId { get; set; }
        /// <summary>
        /// Référence au crédit concerné
        /// </summary>
       public int CreditId { get; set; }

[ForeignKey(nameof(CreditId))]
public Credit Credit { get; set; }
        /// <summary>
        /// Montant décaissé
        /// </summary>
        public decimal MontantADecaisser { get; set; }
        /// <summary>
        /// Numéro de compte bénéficiaire 
        /// </summary>
        [Required]
        public int BanqueId { get; set; }
        /// <summary>
        /// Clé d’idempotence pour éviter les doublons
        /// </summary>
        [Required]
        public string IdempotencyKey { get; set; }
        /// <summary>
        ///  Pending, Success, Failed 
        /// </summary>
        [Required]
        public string Statut { get; set; }
        /// <summary>
        ///Date d’initiation  
        /// </summary>
        [Required]
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        /// <summary>
        ///  Date effective du transfert
        /// </summary>
        [Required]
        public DateTime? DateDecaissement { get; set; }
        /// <summary>
        ///Message si échec
        /// </summary>
        [Required]
        public string? MessageErreur { get; set; }
    }
}
