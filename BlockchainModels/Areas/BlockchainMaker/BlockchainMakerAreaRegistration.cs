using System.Web.Mvc;

namespace BlockchainModels.Areas.BlockchainMaker
{
    public class BlockchainMakerAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "BlockchainMaker";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "BlockchainMaker_default",
                "BlockchainMaker/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}