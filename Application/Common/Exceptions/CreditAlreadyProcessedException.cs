using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Exceptions
{
    /// <summary>
    /// Exception pour un credit deja procédée
    /// </summary>
    public class CreditAlreadyProcessedException : ApplicationException
    {
        public CreditAlreadyProcessedException(int creditId)
         : base($"Le crédit {creditId} a déjà été validé ou rejeté.") { }
    }
}
