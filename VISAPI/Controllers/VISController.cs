using DataAccess.Model;
using DataAccess.Repository;
using Microsoft.AspNetCore.Mvc;

namespace VISAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class VISController : Controller
    {
        private IVISRepo vISRepo;
        public VISController(IVISRepo repo)
        {
            vISRepo = repo;
        }

        [HttpGet]
        public List<Voter> Search(string voterName)
        {
            return vISRepo.FindVoterByName(voterName);
        }
    }
}
