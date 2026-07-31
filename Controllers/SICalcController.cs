using Microsoft.AspNetCore.Mvc;
using PractiseWebsite.Models;

namespace PractiseWebsite.Controllers
{
    public class SICalcController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            SI obj = new SI();
            return View(obj);
        }
        [HttpPost]
        public IActionResult Index(SI obj)
        {
            double simpleInterest = (obj._Principal * obj._Rate * obj._Time) / 100;
            ViewBag.SimpleInterest = "The Interest is"+ simpleInterest;
            return View(obj);
        }
    }
}
