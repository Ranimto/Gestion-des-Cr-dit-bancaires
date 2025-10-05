using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models
{
    /// <summary>
    /// CreditDto
    /// </summary>
    public class CreditDto
    {
        public int Id { get; set; }
        public decimal Montant { get; set; }
        public int DureeMois { get; set; }
        public decimal TauxInteret { get; set; }
        public string Etat { get; set; } = string.Empty; // Enum converti en string
        public DateTime DateCreation { get; set; }
        public DateTime? DateValidation { get; set; }

        // Relations
        public int? ClientId { get; set; }
        public int? ConseillerId { get; set; }
        public int? BanqueId { get; set; }
    }
}

