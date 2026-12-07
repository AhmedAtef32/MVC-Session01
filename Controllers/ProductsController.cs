using Microsoft.AspNetCore.Mvc;

namespace MVC_Session01.Controllers
{
    public class ProductsController:Controller
    {
        public IActionResult index()
        {
            return View();
        }


        public IActionResult GetProductById(int id)
        {
            if (id <= 0)
                return BadRequest();

            return Json($"Product id is {id}");
        }

        public IActionResult RedirectToLink()
        {
            return Redirect("https://learn.microsoft.com/en-us/aspnet/mvc/overview/older-versions-1/controllers-and-routing/aspnet-mvc-controllers-overview-cs");
        }



        [NonAction]
        public int Help()
        {
            return 55;
        }
    }
}
