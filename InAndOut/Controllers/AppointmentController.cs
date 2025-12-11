using Microsoft.AspNetCore.Mvc;

namespace InAndOut.Controllers
{
    public class AppointmentController : Controller
    {
        public IActionResult Index()
        {
            //return View();
            //string todaysDate = DateTime.Now.ToString();
            //return Ok(todaysDate);

            return View();
        }

        public IActionResult Details(int id) 
        {
            return Ok("You have entered id = {id} " + id);
        }
    }
}
