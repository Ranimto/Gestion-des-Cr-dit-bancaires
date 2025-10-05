using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Domain.Entities
{
    /// <summary>
    /// AmortissementMensuel classe 
    /// </summary>
    public class AmortissementMensuel
    {
        /// <summary>
        /// Id de l amortissement
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// CreditId de l amortissement
        /// </summary>
        [Required]
        public int CreditId { get; set; }

        /// <summary>
        /// Credit de l amortissement
        /// </summary>
        [ForeignKey(nameof(CreditId))]
        public Credit Credit { get; set; } = null!;

        /// <summary>
        /// CapitalRestant de l amortissement
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CapitalRestant { get; set; }

        /// <summary>
        /// Interet de l amortissement
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Interet { get; set; }

        /// <summary>
        /// CapitalRembourse de l amortissement
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CapitalRembourse { get; set; }

        /// <summary>
        /// Mensualite de l amortissement
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Mensualite { get; set; }
        /// <summary>
        /// DateEcheance
        /// </summary>
        public DateTime DateEcheance { get; set; }
    }
}
