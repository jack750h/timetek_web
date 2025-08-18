using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class DashboardService
    {
        private DashboardRepo repo;

        public DashboardService()
        {
            repo = new DashboardRepo();
        }

        public List<Hours> GetWeekHours(int? employeeID, DateTime? pickedDate)
        {
            return repo.GetWeekHours(employeeID, pickedDate);
        }

        public DateTime? GetLastScan()
        {
            return repo.GetLastScan();
        }

        public List<int> GetWorkedDay(DateTime date)
        {
            return repo.GetWorkedDay(date);
        }

        public List<int> GetWorkedWeek(DateTime date)
        {
            return repo.GetWorkedWeek(date);
        }
    }
}