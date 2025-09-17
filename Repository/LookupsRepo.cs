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
    public class LookupsRepo
    {
        private DataAccess db;

        public LookupsRepo()
        {
            db = new DataAccess();
        }

        public string GetJobName(int funcID)
        {
            return db.GetValue($"SELECT UPPER(Description) FROM Function WHERE FunctionNo = {funcID}", null, CommandType.Text).ToString();
        }

        public List<Job> GetJobs()
        {
            List<Job> functions = new List<Job>();

            DataTable dt = db.GetData("TT_spGetFunctionsWithNames");

            foreach (DataRow row in dt.Rows)
            {
                functions.Add(
                        new Job
                        {
                            JobID = Convert.ToInt32(row["FunctionNo"]),
                            Description = row["Description"].ToString().ToLower()
                        }
                    );
            }

            return functions;
        }

        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();

            DataTable dt = db.GetData("TT_spGetEmployeeList");

            foreach (DataRow row in dt.Rows)
            {
                employees.Add(
                        new Employee
                        {
                            EmployeeID = Convert.ToInt32(row["EmplNo"]),
                            FullName = row["Name"].ToString()
                        }
                    );
            }

            return employees;
        }

        public List<Location> GetLocations()
        {
            List<Location> locations = new List<Location>();

            DataTable dt = db.GetData("SELECT * FROM Locations ORDER BY LocationId", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                locations.Add(
                        new Location
                        {
                            LocationID = Convert.ToInt32(row["LocationId"]),
                            LocationName = row["LocationName"].ToString()
                        }
                    );
            }

            return locations;
        }

        public List<Supervisor> GetSupervisors()
        {
            List<Supervisor> info = new List<Supervisor>();

            DataTable dt = db.GetData("TT_spGetSupervisors");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        new Supervisor
                        {
                            EmplNo = Convert.ToInt32(row["EmplNo"]),
                            FullName = row["FullName"].ToString()
                        }
                    );
            }

            return info;
        }

        public List<string> GetCategories()
        {
            List<string> info = new List<string>();

            DataTable dt = db.GetData("TT_spGetCategories");

            foreach(DataRow row in dt.Rows)
                info.Add(row["Category"].ToString());

            return info;
        }

        public List<Shift> GetShifts()
        {
            List<Shift> info = new List<Shift>();

            DataTable dt = db.GetData("TT_spGetShifts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new Shift
                        {
                            ShiftNo = Convert.ToInt32(row["ShiftNo"]),
                            Name = row["Name"].ToString()
                        }
                    );
            }

            return info;
        }

        public List<Card> GetCards()
        {
            List<Card> info = new List<Card>();

            DataTable dt = db.GetData("TT_spGetCards");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new Card
                        {
                            CardNumber = Convert.ToInt32(row["CardNo"])
                        }
                    );
            }

            return info;
        }

        public List<PayPeriod> GetPayPeriods()
        {
            List<PayPeriod> payPeriods = new List<PayPeriod>();

            DataTable dt = db.GetData("TT_spGetPayWeeks");

            foreach (DataRow row in dt.Rows)
            {
                payPeriods.Add(
                        new PayPeriod
                        {
                            PayWeekNo = Convert.ToInt32(row["PayWeekNo"]),
                            PayWeek = row["PayWeek"].ToString(),
                            StartiDate = Convert.ToInt32(row["StartiDate"]),
                            EndiDate = Convert.ToInt32(row["EndiDate"]),
                            State = Convert.ToInt32(row["State"]),
                            StartDate = row["StartDate"].ToString(),
                            EndDate = row["EndDate"].ToString()
                        }
                    );
            }

            return payPeriods;
        }

        public int GetStartiDate(int payWeekNo)
        {
            return (int)db.GetValue($"SELECT COALESCE(StartiDate, 0) FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text);
        }

        public int GetEndiDate(int payWeekNo)
        {
            return (int)db.GetValue($"SELECT COALESCE(EndiDate, 0) FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text);
        }

        public string GetStartDate(int payWeekNo)
        {
            return Convert.ToDateTime(db.GetValue($"SELECT StartDate FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text)).ToString("yyyy-MM-dd");
        }

        public string GetEndDate(int payWeekNo)
        {
            return Convert.ToDateTime(db.GetValue($"SELECT EndDate FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text)).ToString("yyyy-MM-dd");
        }

        public bool FindMatchingJobID(int jobID)
        {
            try
            {
                var jobIDParam = new ParmStruct("@JobID", SqlDbType.Int, 0, jobID, ParameterDirection.Input);
                var countParam = new ParmStruct("@Count", SqlDbType.Int, 0, null, ParameterDirection.Output);

                var parameters = new List<ParmStruct> { jobIDParam, countParam };

                db.SendData("TT_spCheckJobIDExists", parameters);

                return countParam.Value != null && Convert.ToInt32(countParam.Value) > 0;
            }
            catch
            {
                return false;
            }
        }

        public int GetClocksOfflineCount()
        {
            try
            {
                var countParam = new ParmStruct("@Count", SqlDbType.Int, 0, null, ParameterDirection.Output);
                var parameters = new List<ParmStruct> { countParam };

                db.SendData("TT_spGetClocksOfflineCount", parameters);

                return countParam.Value != null ? Convert.ToInt32(countParam.Value) : 0;
            }
            catch
            {
                return 0;
            }
        }

        public int GetScalesOfflineCount()
        {
            try
            {
                var countParam = new ParmStruct("@Count", SqlDbType.Int, 0, null, ParameterDirection.Output);
                var parameters = new List<ParmStruct> { countParam };

                db.SendData("TT_spGetScalesOfflineCount", parameters);

                return countParam.Value != null ? Convert.ToInt32(countParam.Value) : 0;
            }
            catch
            {
                return 0;
            }
        }

        public int GetEmpl_IN_Count()
        {
            try
            {
                var countParam = new ParmStruct("@Count", SqlDbType.Int, 0, null, ParameterDirection.Output);
                var parameters = new List<ParmStruct> { countParam };

                db.SendData("TT_spGetEmpl_IN_Count", parameters);

                return countParam.Value != null ? Convert.ToInt32(countParam.Value) : 0;
            }
            catch
            {
                return 0;
            }
        }

        public int GetScanQueueCount()
        {
            try
            {
                var countParam = new ParmStruct("@Count", SqlDbType.Int, 0, null, ParameterDirection.Output);
                var parameters = new List<ParmStruct> { countParam };

                db.SendData("TT_spGetScanQueueCount", parameters);

                return countParam.Value != null ? Convert.ToInt32(countParam.Value) : 0;
            }
            catch
            {
                return 0;
            }
        }
    }
}
