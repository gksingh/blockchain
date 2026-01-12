
using BlockchainModels.Models;
using BlockchainModels.Repository;
using System.Collections.Generic;

namespace BlockchainModels.BusinessLayer
{
    public class BrokerBL
    {
        public List<EntityLoanApplicationsOffers> GetAllLoanApplicationsOffers()
        {
            BrokerRepository brokerRepository = new BrokerRepository();
            return brokerRepository.GetLoanApplicationsOffers();
        }

        public List<DetailedOfferModel> GetDetailedOffer(string loanId,int bankId)
        {
            BrokerRepository brokerRepository = new BrokerRepository();
            return brokerRepository.GetDetailedOffer(loanId, bankId);
        }

        


        public List<BorrowerStatus> GetAllBorrowerStatus()
        {
            BrokerRepository brokerRepository = new BrokerRepository();
            return brokerRepository.GetLoanBorrowerStatus();
        }

    }
}
