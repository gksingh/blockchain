using System.Web.Mvc;

namespace BlockchainModels.Areas.BorrowerInformation
{
    public class BorrowerInformationAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "BorrowerInformation";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "BorrowerInformation_default",
                "BorrowerInformation/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}