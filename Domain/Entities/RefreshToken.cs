using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class RefreshToken
    {
        /// <summary>
        /// Id du token
        /// </summary>
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Token
        /// </summary>
        public string Token { get; set; }
        /// <summary>
        /// ExpiryDate
        /// </summary>
        public DateTime ExpiryDate { get; set; }
        /// <summary>
        /// IsRevoked
        /// </summary>
        public bool IsRevoked { get; set; }
        /// <summary>
        /// UtilisateurId
        /// </summary>
        public  int UtilisateurId { get; set; }
        /// <summary>
        /// Utilisateur
        /// </summary>
        [ForeignKey(nameof(UtilisateurId))]
        public Utilisateur Utilisateur { get; set; }
    }
}
