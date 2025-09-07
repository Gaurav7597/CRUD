using DataAccess.Model;
using DataAccess.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace VISApp.Controllers
{
    public class VotersController : Controller
    {
        private static IVISRepo _repo;

        public VotersController(IVISRepo repo)
        {
            _repo = repo;
        }


        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("emailId") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            List<DataAccess.Model.City> cities = _repo.GetCities();
            List<SelectListItem> listItems = new List<SelectListItem>();
            foreach (var item in cities)
            {
                SelectListItem selectedItem = new SelectListItem();
                selectedItem.Text = item.Name;
                listItems.Add(selectedItem);
            }

            ViewBag.cities = listItems;

            return View();
        }

        [HttpPost]
        public ActionResult Create(Voter voters)
        {
            if (HttpContext.Session.GetString("emailId") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            if (ModelState.IsValid)
            {
                DataAccess.Model.Voter temp = new DataAccess.Model.Voter();
                temp.VoterName = voters.VoterName;
                temp.Gender = voters.Gender;
                temp.Age = voters.Age;
                temp.MobileNumber = voters.MobileNumber;
                temp.Dob = voters.Dob;
                temp.EmailId = voters.EmailId;
                temp.City = voters.City;
                bool result = _repo.AddVoter(temp);
                if (!result)
                    return View("Error");
            }
            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("emailId") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            List<DataAccess.Model.Voter> entityvoters = _repo.GetVoterList();
            List<VISApp.Models.Voter> voters = new List<VISApp.Models.Voter>();
            foreach (var item in entityvoters)
            {
                VISApp.Models.Voter temp = new VISApp.Models.Voter();
                temp.VoterId = item.VoterId;
                temp.VoterName = item.VoterName;
                temp.Gender = item.Gender;
                temp.Age = item.Age;
                temp.MobileNumber = item.MobileNumber;
                temp.Dob = item.Dob;
                temp.EmailId = item.EmailId;
                temp.City = item.City;
                voters.Add(temp);
            }
            return View(voters);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("emailId") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            DataAccess.Model.Voter find = _repo.FindByPK(id);
            VISApp.Models.Voter temp = new VISApp.Models.Voter();

            var cities = _repo.GetCities();
            ViewBag.cities = new SelectList(cities, "Name", "Name", temp.City);

            if (find != null)
            {
                temp.VoterId = find.VoterId;
                temp.VoterName = find.VoterName;
                temp.Gender = find.Gender;
                temp.Age = find.Age;
                temp.MobileNumber = find.MobileNumber;
                temp.Dob = find.Dob;
                temp.EmailId = find.EmailId;
                temp.City = find.City;

            }
            else
            {
                return View("Error");
            }
            return View(temp);
        }

        [HttpPost]
        public ActionResult Edit(Voter voters)
        {
            if (HttpContext.Session.GetString("emailId") == null)
            {
                return RedirectToAction("Index", "Home");
            }
            DataAccess.Model.Voter temp = new DataAccess.Model.Voter();

            temp.VoterId = voters.VoterId;
            temp.VoterName = voters.VoterName;
            temp.Gender = voters.Gender;
            temp.Age = voters.Age;
            temp.MobileNumber = voters.MobileNumber;
            temp.Dob = voters.Dob;
            temp.EmailId = voters.EmailId;
            temp.City = voters.City;

            bool result = _repo.UpdateVoter(temp);
            if (!result)
            {
                View("Error");
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("emailId") == null)
            {
                return RedirectToAction("Index", "Home");
            }
            DataAccess.Model.Voter find = _repo.FindByPK(id);
            VISApp.Models.Voter temp = new VISApp.Models.Voter();
            if (find != null)
            {
                temp.VoterId = find.VoterId;
                temp.VoterName = find.VoterName;
                temp.Gender = find.Gender;
                temp.Age = find.Age;
                temp.MobileNumber = find.MobileNumber;
                temp.Dob = find.Dob;
                temp.EmailId = find.EmailId;
                temp.City = find.City;
            }
            else
            {
                View("Error");
            }
            return View(temp);

        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("emailId") == null)
            {
                return RedirectToAction("Index", "Home");
            }
            DataAccess.Model.Voter find = _repo.FindByPK(id);
            VISApp.Models.Voter temp = new VISApp.Models.Voter();
            if (find != null)
            {
                temp.VoterId = find.VoterId;
                temp.VoterName = find.VoterName;
                temp.Gender = find.Gender;
                temp.Age = find.Age;
                temp.MobileNumber = find.MobileNumber;
                temp.Dob = find.Dob;
                temp.EmailId = find.EmailId;
                temp.City = find.City;
            }
            else
            {
                View("Error");
            }
            return View(temp);

        }

        [HttpPost]
        [ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("emailId") == null)
            {
                return RedirectToAction("Index", "Home");
            }
            bool result = _repo.DeleteVoter(id);

            if (!result)
                return View("Error");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult search()
        {
            if (HttpContext.Session.GetString("emailId") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            return View();
        }

        [HttpPost]

        public ActionResult search(string voterName)
        {
            if (HttpContext.Session.GetString("emailId") == null)
            {
                return RedirectToAction("Index", "Home");
            }
            List<VISApp.Models.Voter> emps = null;
            var client = new HttpClient();
            client.BaseAddress = new Uri("http://localhost:5174/");
            
            HttpResponseMessage message = client.GetAsync("VIS?VoterName=" + voterName).Result;

            if(message.IsSuccessStatusCode)
            {
                var obj = message.Content.ReadAsStringAsync().Result;
                emps = JsonConvert.DeserializeObject<List<VISApp.Models.Voter>>(obj);
                ViewData["found"] = emps;
                ViewBag.message = "found";
            }
            return View();
        }
    }
}
