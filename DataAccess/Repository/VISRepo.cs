using DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class VISRepo : IVISRepo
    {
        private VISDbContext _dbContext;
        public VISRepo()
        {
            _dbContext = new VISDbContext();
        }

        public bool AddCity(City city)
        {
            if (city == null)
            {
                return false;
            }
            try
            {
                _dbContext.Cities.Add(city);
                _dbContext.SaveChanges();
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool AddVoter(Voter voter) 
        {
            if (voter == null)
            {
                return false;
            }
            try
            {
                _dbContext.Voters.Add(voter);
                _dbContext.SaveChanges();

            }
                catch
                {
                    return false;
                }
                return true;
        }

        public bool DeleteVoter(int id)
        {
            Voter voter = null;
            try
            {
                voter = _dbContext.Voters.Find(id);
                _dbContext.Voters.Remove(voter);
                _dbContext.SaveChanges();
            }
            catch
            {
                return false;
            }
            return true;
        }

        public Voter FindByPK(int id)
        {
            Voter voters = null;
            try
            {
                voters = _dbContext.Voters.Find(id);
                _dbContext.SaveChanges();
            }
            catch
            {
                return null;
            }
            return voters;
        }

        public List<Voter> FindVoterByName(string name)
        {
            return _dbContext.Voters
                             .Where(v => v.VoterName.Contains(name))
                             .ToList();
        }

        public List<City> GetCities()
        {
            return _dbContext.Cities.ToList();
        }

        public List<Voter> GetVoterList()
        {
            return _dbContext.Voters.ToList();
        }

        public bool UpdateVoter(Voter votersInfo)
        {
            if (votersInfo == null)
                return false;
            Voter voters = null;
            try
            {
                voters = _dbContext.Voters.Find(votersInfo.VoterId);
                voters.Age = votersInfo.Age;
                voters.VoterName = votersInfo.VoterName;
                voters.City= votersInfo.City;
                voters.Dob = votersInfo.Dob;
                voters.MobileNumber = votersInfo.MobileNumber;
                voters.Gender = votersInfo.Gender;
                voters.EmailId = votersInfo.EmailId;
                _dbContext.SaveChanges();

            }
            catch
            {
                return false ;
            }
            return true;
        }

        public AdminUser ValidateUser(string emailId, string password)
        {
            AdminUser adminUser = null;
            try
            {
                adminUser = _dbContext.AdminUsers.Where(u => u.EmailId == emailId && u.Password == password).FirstOrDefault();
            }
            catch
            {
                adminUser = null;
            }
            return adminUser;
        }


        public bool CreateUser(AdminUser user)
        {
            if (user == null) return false;

            try
            {
                _dbContext.AdminUsers.Add(user);
                _dbContext.SaveChanges();
            }
            catch
            {
                return false;
            }
            return true;
        }
    }
}
