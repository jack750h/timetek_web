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
    public class LabourService
    {
        private LabourRepo repo;

        public LabourService()
        {
            repo = new LabourRepo();
        }

        public DataTable GetLabourReportDetails(int payWeekNo, DateTime startDate, DateTime endDate)
        {
            return repo.GetLabourReportDetails(payWeekNo, startDate, endDate);
        }

        public DataTable GetLabourReportDetailsByDate(DateTime date)
        {
            return repo.GetLabourReportDetailsByDate(date);
        }
    }
}
