using System.Web.Mvc;

namespace BlockchainModels.Areas.Broker
{
    public class BrokerAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Broker";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Broker_default",
                "Broker/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );

            context.MapRoute(
                name: "DetailedOffer",
                url: "Broker/ManageLoansOffer/DetailedOffer/{loanId}/{bankId}",
                defaults: new { controller = "ManageLoansOffer", action = "DetailedOffer", loanId = UrlParameter.Optional, bankId = UrlParameter.Optional }
            );

        }
    }
}