using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Domain.Entities
{
    /// <summary>
    /// Utilisateur
    /// </summary>
    public class Utilisateur
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string MotDePasse { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Role { get; set; } = string.Empty;

        [Required]
        public string Adresse { get; set; }

        #region  Relations 

        /// <summary>
        // Crédits où il est client
        /// <summary>
        public ICollection<Credit> CreditsCommeClient { get; set; } = new List<Credit>();

        /// <summary>
        /// Crédits où il est conseiller
        /// </summary>
        public ICollection<Credit> CreditsCommeConseiller { get; set; } = new List<Credit>();

        [Required]
        public int BanqueId { get; set; }

        [ForeignKey(nameof(BanqueId))]
        public Banque Banque { get; set; } = null!;

        /// <summary>
        /// RefreshTokens lié à l'utilisateur 
        /// </summary>
        /// 
        public ICollection<RefreshToken> RefreshTokens { get; set; }

        // FK vers IdentityUser, mais on ne met pas IdentityUser ici
        public string IdentityUserId { get; set; } 

        #endregion
    }



}
