using CustomActionFilterEx.CustFilters;
using Microsoft.AspNetCore.Mvc;

namespace CustomActionFilterEx.Controllers
{
	//[ActionLogFilter]
	public class HomeController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}

		
		public IActionResult About()
		{
			return View();
		 }

		
		public IActionResult Contact()
		{
			return View();
		}
	}
}
