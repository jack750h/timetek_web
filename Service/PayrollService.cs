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
    public class PayrollService
    {
        private PayrollRepo repo;

        public PayrollService()
        {
            repo = new PayrollRepo();
        }

        #region NewMethods
        public void GeneratePayrollReport(int payWeekNo)
        {
            repo.GeneratePayrollReport(payWeekNo);
        }

        public int DoesDataExist(int payWeekNo)
        {
            return repo.DoesDataExist(payWeekNo);
        }

        public List<Payroll> GetPayrollReport(int payWeekNo)
        {
            return repo.GetPayrollReport(payWeekNo);
        }

        public List<Payroll> GetPayrollReportByDate(DateTime date)
        {
            return repo.GetPayrollReportByDate(date);
        }
        #endregion

        #region Old Methods
        //public DataTable GetPayrollDetails(int funcID, int payWeekNo, DateTime startDate)
        //{
        //    return repo.GetPayrollDetails(funcID, payWeekNo, startDate);
        //}
        #endregion
    }
}
