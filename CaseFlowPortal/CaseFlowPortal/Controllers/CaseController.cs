using Microsoft.AspNetCore.Mvc;

namespace IMotionSoftware.CaseFlowPortal.Controllers
{
    public class CaseController : Controller
    {
        public IActionResult CaseManagement()
        {
            return View();
        }
    }
}
