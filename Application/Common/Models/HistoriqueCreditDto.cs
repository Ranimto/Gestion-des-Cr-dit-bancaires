using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Models
{
    /// <summary>
    /// BanqueDto
    /// </summary>
    public class HistoriqueCreditDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EffectueePar { get; set; } = string.Empty;
        public string? Commentaire { get; set; }
        //RELATION
        public int CreditId { get; set; }

    }
}

