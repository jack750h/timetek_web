using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class SetupService
    {
        private readonly SetupRepo repo;

        public SetupService()
        {
            repo = new SetupRepo();
        }

        #region Jobs
        public List<Job> GetJobs()
        {
            return repo.GetJobs();
        }

        public Job GetJob(int? jobNo)
        {
            if (jobNo == null)
                return null;

            return repo.GetJob(jobNo.Value);
        }

        public bool EditJob(Job info)
        {
            return repo.EditJob(info);
        }

        public int AddJob(Job info)
        {
            return repo.AddJob(info);
        }

        public int GetNextAvailableJobID()
        {
            return repo.GetNextAvailableJobID();
        }
        
        #endregion

        #region Departments
        public List<Department> GetDepartments()
        {
            return repo.GetDepartments();
        }

        public Department GetDepartment(int? departmentNo)
        {
            if (departmentNo == null)
                return null;

            return repo.GetDepartment(departmentNo.Value);
        }

        public bool EditDepartment(Department info)
        {
            return repo.EditDepartment(info);
        }

        public int AddDepartment(Department info)
        {
            return repo.AddDepartment(info);
        }
        #endregion

        #region Pay Rates
        public List<PayRate> GetPayRates()
        {
            return repo.GetPayRates();
        }

        public PayRate GetPayRate(string payCode)
        {
            if (payCode == null)
                return null;

            return repo.GetPayRate(payCode);
        }

        public CommandStatus EditPayRate(PayRate info, string oldPayCode)
        {
            return repo.EditPayRate(info, oldPayCode);
        }

        public CommandStatus AddPayRate(PayRate info)
        {
            return repo.AddPayRate(info);
        }
        #endregion

        #region Employees
        public List<Employee> GetEmployees()
        {
            return repo.GetEmployees();
        }

        public Employee GetEmployee(int? emplNo)
        {
            if (emplNo == null)
                return null;

            return repo.GetEmployee(emplNo.Value);
        }

        public bool EditEmployee(Employee info)
        {
            return repo.EditEmployee(info);
        }

        public int AddEmployee(Employee info)
        {
            return repo.AddEmployee(info);
        }

        public bool ToggleEmployee(Employee emp)
        {
            return repo.ToggleEmployee(emp);
        }
        #endregion

        #region Cards
        public List<Card> GetCards()
        {
            return repo.GetCards();
        }

        public CommandStatus AddCard(Card card)
        {
            return repo.AddCard(card);
        }

        public CommandStatus EditCard(Card card)
        {
            return repo.EditCard(card);
        }

        public bool DeleteCard(int cardNo, int emplNo)
        {
            return repo.DeleteCard(cardNo, emplNo);
        }

        #endregion

            #region Locations
        public List<Location> GetLocations()
        {
            return repo.GetLocations();
        }

        public Location GetLocation(int locationID)
        {
            return repo.GetLocation(locationID);
        }

        public bool AddLocation(Location info)
        {
            return repo.AddLocation(info);
        }

        public bool EditLocation(Location info)
        {
            return repo.EditLocation(info);
        }
        #endregion

        #region Shifts
        public List<Shift> GetShifts()
        {
            return repo.GetShifts();
        }

        public Shift GetShift(int? shiftID)
        {
            if (shiftID == null)
                return null;

            return repo.GetShift(shiftID.Value);
        }

        public bool AddShift(Shift info)
        {
            return repo.AddShift(info);
        }

        public bool EditShift(Shift info)
        {
            return repo.EditShift(info);
        }
        #endregion

        #region Supervisors
        public List<Supervisor> GetSupervisors()
        {
            return repo.GetSupervisors();
        }

        public bool CreateSupervisor(int id)
        {
            return repo.CreateSupervisor(id);
        }

        public bool DemoteSupervisor(int id)
        {
            return repo.DemoteSupervisor(id);
        }
        #endregion
    }
}
