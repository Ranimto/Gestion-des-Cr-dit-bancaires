using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models
{
    /// <summary>
    /// AmortissementMensuelDto
    /// </summary>
    public class AmortissementMensuelDto
    {
        public int Id { get; set; }
        public int Mois { get; set; }
        public decimal CapitalRestant { get; set; }
        public decimal Interet { get; set; }
        public decimal CapitalRembourse { get; set; }
        public decimal Mensualite { get; set; }

        //Relation
        public int CreditId { get; set; }
    }
}

