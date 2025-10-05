using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    /// <summary>
    /// HistoriqueCredit classe
    /// </summary>
    public class HistoriqueCredit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string EffectueePar { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Commentaire { get; set; }

        #region Relations 

        [Required]
        public int CreditId { get; set; }

        [ForeignKey(nameof(CreditId))]
        public Credit Credit { get; set; } = null!;

        #endregion

    }
}
