using DataAccess.Model;
using DataAccess.Repository;
using Microsoft.AspNetCore.Mvc;

namespace VISApp.Controllers
{
    public class AdminController : Controller
    {
        private static IVISRepo _repo;

        VISRepo vISRepo = new  VISRepo();

        public AdminController(IVISRepo repo)
        {
            _repo = repo;
        }


        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string emailId , string password)
        {
            DataAccess.Model.AdminUser admin = vISRepo.ValidateUser(emailId, password);

            if(admin != null)
            {
                HttpContext.Session.SetString("emailId", emailId);
                HttpContext.Session.SetString("password", password);
                return RedirectToAction("Create", "Voters");
            }
            else
            {
                ViewBag.error = "Invalid user name or password";
                return View();
            }
            
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Admin");
        }

        [HttpGet]
        public IActionResult AddNewCity()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddNewCity(City city)
        {
            DataAccess.Model.City temp = new DataAccess.Model.City();
            temp.Name = city.Name;

            bool result = _repo.AddCity(temp);
            if (!result)
                View("Error");
            else
                ViewBag.Message = "City Added";
            return View();
        }


        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateUser(AdminUser user)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.error = "Invalid input.";
                return View(user);
            }

            bool result = _repo.CreateUser(user);
            if (!result)
            {
                
                return View("Error");
            }
            else
            {
                ViewBag.Message = "Admin user created successfully.";
                return View();
            }
        }

    }
}
