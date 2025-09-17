using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class LookupsService
    {
        private LookupsRepo repo;

        public LookupsService()
        {
            repo = new LookupsRepo();
        }

        public List<Job> GetJobs()
        {
            return repo.GetJobs();
        }

        public List<Employee> GetEmployees()
        {
            return repo.GetEmployees();
        }

        public List<Location> GetLocations()
        {
            return repo.GetLocations();
        }

        public string GetJobName(int funcID)
        {
            return repo.GetJobName(funcID);
        }

        public List<PayPeriod> GetPayPeriods()
        {
            return repo.GetPayPeriods();
        }

        public int GetStartiDate(int payWeekNo)
        {
            return repo.GetStartiDate(payWeekNo);
        }

        public int GetEndiDate(int payWeekNo)
        {
            return repo.GetEndiDate(payWeekNo);
        }

        public string GetStartDate(int payWeekNo)
        {
            return repo.GetStartDate(payWeekNo);
        }

        public int GetClocksOfflineCount()
        {
            return repo.GetClocksOfflineCount();
        }

        public int GetScalesOfflineCount()
        {
            return repo.GetScalesOfflineCount();
        }

        public int GetEmpl_IN_Count()
        {
            return repo.GetEmpl_IN_Count();
        }

        public int GetScanQueueCount()
        {
            return repo.GetScanQueueCount();
        }

        public string GetEndDate(int payWeekNo)
        {
            return repo.GetEndDate(payWeekNo);
        }

        public List<Supervisor> GetSupervisors()
        {
            return repo.GetSupervisors();
        }

        public List<string> GetCategories()
        {
            return repo.GetCategories();
        }

        public List<Shift> GetShifts()
        {
            return repo.GetShifts();
        }

        public List<Card> GetCards()
        {
            return repo.GetCards();
        }

        public bool FindMatchingJobID(int jobID)
        {
            return repo.FindMatchingJobID(jobID);
        }
    }
}
