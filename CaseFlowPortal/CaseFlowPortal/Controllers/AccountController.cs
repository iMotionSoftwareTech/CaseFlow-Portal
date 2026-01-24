using Microsoft.AspNetCore.Mvc;

namespace IMotionSoftware.CaseFlowPortal.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult RoleManagement()
        {
            return View();
        }
    }
}
