using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hall_Schedule.Controllers
{
	public class AdminController : Controller
	{
		//[Authorize]
		public IActionResult Index()
		{
			return View();
		}



	}
}
