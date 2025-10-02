using System.Web.Mvc;

namespace HoPhiLong.SachOnline.Areas.HPL_Admin
{
    public class HPL_AdminAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "HPL_Admin";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "HPL_Admin_default",
                "HPL_Admin/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}