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
    public class DashboardRepo
    {
        private DataAccess db;

        public DashboardRepo()
        {
            db = new DataAccess();
        }

        public List<Hours> GetWeekHours(int? employeeID, DateTime? pickedDate)
        {
            if (employeeID == null)
                return null;

            if (pickedDate == null)
                return null;

            List<Hours> hours = new List<Hours>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmployeeID", SqlDbType.Int, 0, employeeID, ParameterDirection.Input),
                new ParmStruct("@PickedDate", SqlDbType.Date, 0, pickedDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetWeekHours", parms);

            foreach (DataRow row in dt.Rows)
            {
                hours.Add(PopulateHours(row));
            }

            return hours;
        }

        public DateTime? GetLastScan()
        {
            DataTable dt = db.GetData("TT_spGetLastScan");

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["Date"] != DBNull.Value)
                {
                    return Convert.ToDateTime(dt.Rows[0]["Date"]);
                }

                return null;
            }

            return null;
        }

        public List<int> GetWorkedDay(DateTime pickedDate)
        {
            List<int> emplNos = new List<int>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PickedDate", SqlDbType.Date, 0, pickedDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetWorkedDay", parms);

            foreach (DataRow row in dt.Rows)
            {
                emplNos.Add(Convert.ToInt32(row["EmplNo"]));
            }

            return emplNos;
        }

        public List<int> GetWorkedWeek(DateTime pickedDate)
        {
            List<int> emplNos = new List<int>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PickedDate", SqlDbType.Date, 0, pickedDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetWorkedWeek", parms);

            foreach (DataRow row in dt.Rows)
            {
                emplNos.Add(Convert.ToInt32(row["EmplNo"]));
            }

            return emplNos;
        }

        private static Hours PopulateHours(DataRow row)
        {
            return new Hours
            {
                Date = Convert.ToDateTime(row["Date"]),
                RegHours = Convert.ToDecimal(row["RegHours"]),
                OTHours = Convert.ToDecimal(row["OTHours"]),
                SunHours = Convert.ToDecimal(row["TimePay3"]),
                BonHours = Convert.ToDecimal(row["TimePay4"]),
                DOTHours = Convert.ToDecimal(row["TimePay5"]),
                HolHours = Convert.ToDecimal(row["HolHours"]),

                TotalHours = Convert.ToDecimal(row["TotalHours"])
            };
        }
    }
}