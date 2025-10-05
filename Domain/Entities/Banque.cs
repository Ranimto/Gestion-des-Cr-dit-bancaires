using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    /// <summary>
    /// Banque
    /// </summary>
    public class Banque
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Adresse { get; set; } = string.Empty;

        #region Relations 
        /// <summary>
        /// Liste des Credits associés à cette banque 
        /// </summary>
        public ICollection<Credit> Credits { get; set; } = new List<Credit>();
        /// <summary>
        /// Liste des utilisateurs associés à cette banque 
        /// </summary>
        public ICollection<Utilisateur> Utilisateurs { get; set; } = new List<Utilisateur>();
        #endregion
    }
}
