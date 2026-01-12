using System.Web.Mvc;

namespace BlockchainModels.Areas.SupportedDocuments
{
    public class SupportedDocumentsAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "SupportedDocuments";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "SupportedDocuments_default",
                "SupportedDocuments/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}