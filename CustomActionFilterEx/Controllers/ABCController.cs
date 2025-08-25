using Microsoft.AspNetCore.Mvc;

namespace CustomActionFilterEx.Controllers
{
	public class ABCController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
