using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    /// <summary>
    /// C'est une abstraction pour simuler ou appeler un système de paiement externe (API de paiement, Stripe, PayPal…).
    /// </summary>
    public interface IPayementServiceExterne
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bankAccount"></param>
        /// <param name="amountAtransferer"></param>
        /// <param name="transactionId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
     Task<PayementResultat> TransfererMontantAsync
            ( string bankAccount, decimal amountAtransferer, int transactionId, CancellationToken cancellationToken );
    }
    /// <summary>
    /// Payement Resultat
    /// </summary>
    public class PayementResultat
    {
        /// <summary>
        /// Flag de succées
        /// </summary>
        public bool Success { get; set; }
        /// <summary>
        /// Message d'échoue
        /// </summary>
        public string? ErrorMessage { get; set; }
    }

}
