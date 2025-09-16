using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class LabourRepo
    {
        private DataAccess db;

        public LabourRepo()
        {
            db = new DataAccess();
        }

        public DataTable GetLabourReportDetails(int payWeekNo, DateTime startDate, DateTime endDate)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input),
                new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Date, 0, endDate, ParameterDirection.Input)
            };

            return db.GetData("TT_spGetLabourReportDetail", parms);
        }

        public DataTable GetLabourReportDetailsByDate(DateTime date)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Date, 0, date, ParameterDirection.Input)
            };

            return db.GetData("TT_spGetLabourReportDetailByDate", parms);
        }
    }
}
