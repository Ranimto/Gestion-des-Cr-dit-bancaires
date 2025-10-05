using Application.Common.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Credits.Commands.DecaissementCredit
{
    /// <summary>
    /// DecaissementCredit
    /// </summary>
    public record DecaissementCreditCommand(int CreditId, decimal MontantADecaisser, int BanqueId, string IdempotencyKey) : IRequest<DecaissementCreditResultat>
    {
        public string CompteBancaire { get; internal set; }
    }

    public record DecaissementCreditResultat(int TransactionId, DateTime DisbursedDate, EtatsCredit Statut);
    internal class DecaissementCreditHandler : IRequestHandler<DecaissementCreditCommand, DecaissementCreditResultat>
    {
        private readonly IApplicationDbContext _context;
        private readonly IPayementServiceExterne _paymentGateway;

        public DecaissementCreditHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DecaissementCreditResultat> Handle(DecaissementCreditCommand request, CancellationToken cancellationToken)
        {
            // Vérifier idempotence
            var transactionCredits = await _context.TransactionCredits.FirstOrDefaultAsync(t => t.IdempotencyKey == request.IdempotencyKey, cancellationToken);

            if (transactionCredits != null)
            {
                return new DecaissementCreditResultat(
                    transactionCredits.TransactionId,
                    transactionCredits.DateDecaissement ?? transactionCredits.DateCreation,
                    transactionCredits.Statut
                );
            }

            // Récupérer le crédit
            var credit = await _context.Credits
                .FirstOrDefaultAsync(c => c.Id == request.CreditId, cancellationToken);

            if (credit == null)
                throw new NotFoundException(nameof(Credit), request.CreditId);

            //  Vérifications
            if (credit.Etat != EtatsCredit.Acceptée)
                throw new Exception("Le crédit doit être approuvé avant décaissement.");

            if (credit.EstDejaDebourse)
                throw new Exception("Ce crédit a déjà été décaissé.");

            if (request.MontantADecaisser > credit.Montant)
                throw new Exception("Montant à décaisser supérieur au crédit approuvé.");

            //  Créer la transaction en attente
            var transaction = new TransactionCredit
            {
                CreditId = credit.Id,
                Credit = credit,
                MontantADecaisser = request.MontantADecaisser,
                BanqueId = request.BanqueId,
                IdempotencyKey = request.IdempotencyKey,
                Statut = EtatsCredit.EnCours,
                DateCreation = DateTime.UtcNow,
            };

            _context.TransactionCredits.Add(transaction);
            await _context.SaveChangesAsync(cancellationToken);

            try
            {
                //  Appel au système de paiement externe
                var paymentResult = await _paymentGateway.TransfererMontantAsync(
                    request.CompteBancaire,
                    request.MontantADecaisser,
                    transaction.TransactionId,
                    cancellationToken
                );

                //  Mise à jour transaction
                transaction.Statut = paymentResult.Success ? EtatsCredit.Succée : EtatsCredit.Echouée;
                transaction.DateDecaissement = DateTime.UtcNow;
                transaction.MessageErreur = paymentResult.Success ? null : paymentResult.ErrorMessage;

                // 🔹 Marquer le crédit comme décaissé si succès
                if (paymentResult.Success)
                    credit.EstDejaDebourse = true;

                await _context.SaveChangesAsync(cancellationToken);

                return new DecaissementCreditResultat(transaction.TransactionId, transaction.DateDecaissement.Value, transaction.Statut);
            }
            catch (Exception ex)
            {
                transaction.Statut = EtatsCredit.Echouée;
                transaction.DateDecaissement = DateTime.UtcNow;
                transaction.MessageErreur = ex.Message;

                await _context.SaveChangesAsync(cancellationToken);

                throw new Exception("Erreur lors du décaissement du crédit", ex);
            }
        }
    }
}
