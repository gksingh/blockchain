using System.Web.Mvc;

namespace BlockchainModels.Areas.SearchBy
{
    public class SearchByAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "SearchBy";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "SearchBy_default",
                "SearchBy/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}