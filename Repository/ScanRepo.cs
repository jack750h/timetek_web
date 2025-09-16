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
    public class ScanRepo
    {
        private readonly DataAccess db;

        public ScanRepo()
        {
            db = new DataAccess();
        }

        #region Diagnostic Menu
        public List<Diagnosis> GetDiagnostics(int payWeek)
        {
            List<Diagnosis> info = new List<Diagnosis>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayWeek", SqlDbType.Int, 0, payWeek, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spProcessDiagnostics", parms);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        new Diagnosis
                        {
                            Diag_ID = Convert.ToInt32(row["Diag_ID"]),
                            Diag_Type = Convert.ToInt32(row["Diag_Type"]),
                            Diag_Message = row["Diag_Message"].ToString()
                        }
                    );
            }

            return info;
        }
        #endregion

        #region Scan Methods
        public List<Scan> GetRawScans(int emplNo, int date)
        {
            List<Scan> scans = new List<Scan>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@Date", SqlDbType.Int, 0, date, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetRawScans", parms);

            foreach (DataRow row in dt.Rows)
            {
                scans.Add(
                        PopulateScanObj(row)
                    );
            }

            return scans;
        }

        public Scan GetRawScan(int emplNo, int workDay, int clockNo, int funcNo, int cardNo, int payWeekNo, int scaniTime, string status)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@WorkDay", SqlDbType.Int, 0, workDay, ParameterDirection.Input),
                new ParmStruct("@ClockNo", SqlDbType.Int, 0, clockNo, ParameterDirection.Input),
                new ParmStruct("@FuncNo", SqlDbType.Int, 0, funcNo, ParameterDirection.Input),
                new ParmStruct("@CardNo", SqlDbType.Int, 0, cardNo, ParameterDirection.Input),
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input),
                new ParmStruct("@ScaniTime", SqlDbType.Int, 0, scaniTime, ParameterDirection.Input),
                new ParmStruct("@Status", SqlDbType.VarChar, 3, status, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetRawScan", parms);

            return PopulateScanObj(dt.Rows[0]);
        }

        public bool AddRawScan(Scan scan)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, scan.PayWeekNo, ParameterDirection.Input),
                new ParmStruct("@CardNo", SqlDbType.Int, 0, scan.CardNo, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, scan.EmplNo, ParameterDirection.Input),
                new ParmStruct("@ClockNo", SqlDbType.Int, 0, scan.ClockNo, ParameterDirection.Input),
                new ParmStruct("@Status", SqlDbType.VarChar, 3, scan.Status, ParameterDirection.Input),
                new ParmStruct("@ScaniTime", SqlDbType.Int, 0, scan.ScaniTime, ParameterDirection.Input),
                new ParmStruct("@ScanDate", SqlDbType.Int, 0, scan.ScanDate, ParameterDirection.Input),
                new ParmStruct("@FuncNo", SqlDbType.Int, 0, scan.JobNo, ParameterDirection.Input),
                new ParmStruct("@IsActive", SqlDbType.VarChar, 1, scan.IsActive, ParameterDirection.Input),
                new ParmStruct("@Source", SqlDbType.Int, 0, scan.Source, ParameterDirection.Input),
                new ParmStruct("@InsDateTime", SqlDbType.VarChar, 20, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), ParameterDirection.Input),
                new ParmStruct("@State", SqlDbType.Int, 0, scan.State, ParameterDirection.Input),
                new ParmStruct("@WorkDay", SqlDbType.Int, 0, scan.WorkDay, ParameterDirection.Input)
            };

            return db.SendData("TT_spAddRawScan", parms) > 0;
        }

        public bool EditRawScan(Scan oldScan, Scan newScan)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, oldScan.PayWeekNo, ParameterDirection.Input),
                new ParmStruct("@CardNo", SqlDbType.Int, 0, oldScan.CardNo, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, oldScan.EmplNo, ParameterDirection.Input),
                new ParmStruct("@ClockNo", SqlDbType.Int, 0, oldScan.ClockNo, ParameterDirection.Input),
                new ParmStruct("@Status", SqlDbType.VarChar, 3, oldScan.Status, ParameterDirection.Input),
                new ParmStruct("@ScaniTime", SqlDbType.Int, 0, oldScan.ScaniTime, ParameterDirection.Input),
                new ParmStruct("@ScanDate", SqlDbType.Int, 0, oldScan.ScanDate, ParameterDirection.Input),
                new ParmStruct("@FuncNo", SqlDbType.Int, 0, oldScan.JobNo, ParameterDirection.Input),
                new ParmStruct("@IsActive", SqlDbType.VarChar, 1, oldScan.IsActive, ParameterDirection.Input),
                new ParmStruct("@Source", SqlDbType.Int, 0, oldScan.Source, ParameterDirection.Input),
                new ParmStruct("@InsDateTime", SqlDbType.VarChar, 20, oldScan.InsDateTime, ParameterDirection.Input),
                new ParmStruct("@State", SqlDbType.Int, 0, oldScan.State, ParameterDirection.Input),
                new ParmStruct("@WorkDay", SqlDbType.Int, 0, oldScan.WorkDay, ParameterDirection.Input),
                new ParmStruct("@NewPayWeekNo", SqlDbType.Int, 0, newScan.PayWeekNo, ParameterDirection.Input),
                new ParmStruct("@NewCardNo", SqlDbType.Int, 0, newScan.CardNo, ParameterDirection.Input),
                new ParmStruct("@NewEmplNo", SqlDbType.Int, 0, newScan.EmplNo, ParameterDirection.Input),
                new ParmStruct("@NewClockNo", SqlDbType.Int, 0, newScan.ClockNo, ParameterDirection.Input),
                new ParmStruct("@NewStatus", SqlDbType.VarChar, 3, newScan.Status, ParameterDirection.Input),
                new ParmStruct("@NewScaniTime", SqlDbType.Int, 0, newScan.ScaniTime, ParameterDirection.Input),
                new ParmStruct("@NewScanDate", SqlDbType.Int, 0, newScan.ScanDate, ParameterDirection.Input),
                new ParmStruct("@NewFuncNo", SqlDbType.Int, 0, newScan.JobNo, ParameterDirection.Input),
                new ParmStruct("@NewIsActive", SqlDbType.VarChar, 1, newScan.IsActive, ParameterDirection.Input),
                new ParmStruct("@NewSource", SqlDbType.Int, 0, newScan.Source, ParameterDirection.Input),
                new ParmStruct("@NewInsDateTime", SqlDbType.VarChar, 20, newScan.InsDateTime, ParameterDirection.Input),
                new ParmStruct("@NewState", SqlDbType.Int, 0, newScan.State, ParameterDirection.Input),
                new ParmStruct("@NewWorkDay", SqlDbType.Int, 0, newScan.WorkDay, ParameterDirection.Input),
            };

            return db.SendData("TT_spEditRawScan", parms) > 0;
        }

        public int GetWorkDay(int startDate, int emplNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Int, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input)
            };

            return (int)db.GetValue("TT_spGetWorkDay", parms);
        }

        public bool ValidateEmplNo(int emplNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spValidateEmplNo", parms);

            return dt.Rows.Count > 0;
        }

        public bool ValidateFuncNo(int funcNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@FuncNo", SqlDbType.Int, 0, funcNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spValidateFuncNo", parms);

            return dt.Rows.Count > 0;
        }

        public List<ScanQueue> GetScanQueue()
        {
            List<ScanQueue> info = new List<ScanQueue>();

            DataTable dt = db.GetData("TT_spGetScanQueue");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        new ScanQueue
                        {
                            PayWeekNo = Convert.ToInt32(row["PayWeekNo"]),
                            CardNo = Convert.ToInt32(row["CardNo"]),
                            EmplNo = Convert.ToInt32(row["EmplNo"]),
                            EmplName = row["EmplName"].ToString(),
                            ClockNo = Convert.ToInt32(row["ClockNo"]),
                            Status = row["Status"].ToString(),
                            ScaniTime = Convert.ToInt32(row["ScaniTime"]),
                            ScanDate = Convert.ToInt32(row["ScanDate"]),
                            JobNo = Convert.ToInt32(row["JobNo"]),
                            IsActive = row["IsActive"].ToString(),
                            Source = Convert.ToInt32(row["Source"]),
                            InsDateTime = row["InsDateTime"].ToString(),
                            State = Convert.ToInt32(row["State"]),
                            WorkDay = Convert.ToInt32(row["WorkDay"])
                        }
                    );
            }

            return info;
        }

        public bool DeleteRawScan(int emplNo, int workDay, int clockNo, int funcNo, int cardNo, int payWeekNo, int scaniTime, string status, int scanDate)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@WorkDay", SqlDbType.Int, 0, workDay, ParameterDirection.Input),
                new ParmStruct("@ClockNo", SqlDbType.Int, 0, clockNo, ParameterDirection.Input),
                new ParmStruct("@FuncNo", SqlDbType.Int, 0, funcNo, ParameterDirection.Input),
                new ParmStruct("@CardNo", SqlDbType.Int, 0, cardNo, ParameterDirection.Input),
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input),
                new ParmStruct("@ScaniTime", SqlDbType.Int, 0, scaniTime, ParameterDirection.Input),
                new ParmStruct("@ScanDate", SqlDbType.Int, 0, scanDate, ParameterDirection.Input),
                new ParmStruct("@Status", SqlDbType.VarChar, 3, status, ParameterDirection.Input)
            };

            return db.SendData("TT_spDeleteRawScan", parms) > 0;
        }

        public bool FlipRawScanStatus(int emplNo, int workDay, int clockNo, int funcNo, int cardNo, int payWeekNo, int scaniTime, string oldStatus, string newStatus, int scanDate)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@WorkDay", SqlDbType.Int, 0, workDay, ParameterDirection.Input),
                new ParmStruct("@ClockNo", SqlDbType.Int, 0, clockNo, ParameterDirection.Input),
                new ParmStruct("@FuncNo", SqlDbType.Int, 0, funcNo, ParameterDirection.Input),
                new ParmStruct("@CardNo", SqlDbType.Int, 0, cardNo, ParameterDirection.Input),
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input),
                new ParmStruct("@ScaniTime", SqlDbType.Int, 0, scaniTime, ParameterDirection.Input),
                new ParmStruct("@ScanDate", SqlDbType.Int, 0, scanDate, ParameterDirection.Input),
                new ParmStruct("@NewStatus", SqlDbType.VarChar, 3, newStatus, ParameterDirection.Input),
                new ParmStruct("@OldStatus", SqlDbType.VarChar, 3, oldStatus, ParameterDirection.Input)
            };

            return db.SendData("TT_spFlipRawScanStatus", parms) > 0;
        }

        public int GetIScanTime(int scanDate, int emplNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@ScanDate", SqlDbType.Int, 0, scanDate, ParameterDirection.Input)
            };

            return (int)db.GetValue("TT_spGetScaniTime", parms);
        }

        public void RollBackEmpl(int emplNo, int payWeekNo, int scanDate, int scanTime)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input),
                new ParmStruct("@ScanDate", SqlDbType.Int, 0, scanDate, ParameterDirection.Input),
                new ParmStruct("@ScanTime", SqlDbType.Int, 0, scanTime, ParameterDirection.Input)
            };

            db.SendData("TT_spInsertRollBack", parms);
        }
        #endregion

        #region Group Scan Methods
        public List<Scan> GetGroupRawScans(int payWeekNo, List<int> emps)
        {
            List<Scan> scans = new List<Scan>();

           string empsStr = string.Join(", ", emps.Select(x => x.ToString()).ToArray());

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input),
                new ParmStruct("@Emps", SqlDbType.VarChar, 8000, empsStr, ParameterDirection.Input)
            };

            DataTable dt = db.GetData($"SELECT * FROM ScanHistory WHERE PayWeekNo={payWeekNo} AND EmplNo IN ({empsStr}) ORDER BY ScanDate,ScaniTime,EmplNo", null, CommandType.Text);

            foreach(DataRow row in dt.Rows)
            {
                scans.Add(
                        PopulateScanObj(row)
                    );
            }

            return scans;
        }

        public int GetPayWeekNoFromLatestScan()
        {
            return (int)db.GetValue("TT_spGetPayWeekNoFromLatestScan");
        }

        public List<Scan> GetLatestScans(int payWeekNo)
        {
            List<Scan> scans = new List<Scan>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetLatestScans", parms);

            foreach(DataRow row in dt.Rows)
            {
                scans.Add(PopulateScanObj(row));
            }

            return scans;
        }

        public int GetLatestPayWeek()
        {
            int date = Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd"));

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Int, 0, date, ParameterDirection.Input)
            };

            return (int)db.GetValue("TT_spGetLatestPayWeek", parms);
        }

        public void GroupAddRawScans(List<int> emps, Scan scan)
        {
            foreach (int emp in emps)
            {
                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, scan.PayWeekNo, ParameterDirection.Input),
                    new ParmStruct("@CardNo", SqlDbType.Int, 0, scan.CardNo, ParameterDirection.Input),
                    new ParmStruct("@EmplNo", SqlDbType.Int, 0, emp, ParameterDirection.Input),
                    new ParmStruct("@ClockNo", SqlDbType.Int, 0, scan.ClockNo, ParameterDirection.Input),
                    new ParmStruct("@Status", SqlDbType.VarChar, 3, scan.Status, ParameterDirection.Input),
                    new ParmStruct("@ScaniTime", SqlDbType.Int, 0, scan.ScaniTime, ParameterDirection.Input),
                    new ParmStruct("@ScanDate", SqlDbType.Int, 0, scan.ScanDate, ParameterDirection.Input),
                    new ParmStruct("@FuncNo", SqlDbType.Int, 0, scan.JobNo, ParameterDirection.Input),
                    new ParmStruct("@IsActive", SqlDbType.VarChar, 1, scan.IsActive, ParameterDirection.Input),
                    new ParmStruct("@Source", SqlDbType.Int, 0, scan.Source, ParameterDirection.Input),
                    new ParmStruct("@InsDateTime", SqlDbType.VarChar, 20, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), ParameterDirection.Input),
                    new ParmStruct("@State", SqlDbType.Int, 0, scan.State, ParameterDirection.Input),
                    new ParmStruct("@WorkDay", SqlDbType.Int, 0, scan.WorkDay, ParameterDirection.Input)
                };

                db.SendData("TT_spAddRawScan", parms);
            }
        }

        public void GroupEditRawScans(List<int> emps, ScanFilters filter, Scan scan)
        {
            foreach(int emp in emps)
            {
                string filterStatus = "";

                switch(filter.Status)
                {
                    case 1:
                        filterStatus = "AND Status = 'IN'";
                        break;
                    case 2:
                        filterStatus = "AND Status = 'OUT'";
                        break;
                    case 3:
                        filterStatus = "AND (Status = 'IN' OR Status = 'OUT')";
                        break;
                }

                string sql = $"UPDATE ScanHistory SET Status = '{scan.Status}', ScaniTime = {scan.ScaniTime}, " +
                $"ScanDate = {scan.ScanDate}, JobNo = {scan.JobNo}, PayWeekNo = {scan.PayWeekNo} " +
                $"WHERE EmplNo = {emp} {filterStatus} AND ScaniTime BETWEEN {Convert.ToInt32(filter.StartTime.ToString("hhmmss"))} AND {Convert.ToInt32(filter.EndTime.ToString("hhmmss"))} " +
                $"AND ScanDate = {Convert.ToInt32(filter.Date.ToString("yyyyMMdd"))} AND PayWeekNo = {filter.PayWeekNo}";

                Console.WriteLine(sql);

                db.SendData(sql, null, CommandType.Text);
            }
        }

        public void GroupEditRawScansByJob(List<int> emps, ScanFilters filter, Scan scan)
        {
            foreach (int emp in emps)
            {
                string filterStatus = "";

                switch (filter.Status)
                {
                    case 1:
                        filterStatus = "AND Status = 'IN'";
                        break;
                    case 2:
                        filterStatus = "AND Status = 'OUT'";
                        break;
                    case 3:
                        filterStatus = "AND (Status = 'IN' OR Status = 'OUT')";
                        break;
                }

                string sql = $"UPDATE ScanHistory SET Status = '{scan.Status}', ScaniTime = {scan.ScaniTime}, " +
                $"ScanDate = {scan.ScanDate}, JobNo = {scan.JobNo}, PayWeekNo = {scan.PayWeekNo} " +
                $"WHERE EmplNo = {emp} {filterStatus} AND ScaniTime BETWEEN {Convert.ToInt32(filter.StartTime.ToString("hhmmss"))} AND {Convert.ToInt32(filter.EndTime.ToString("hhmmss"))} " +
                $"AND ScanDate = {Convert.ToInt32(filter.Date.ToString("yyyyMMdd"))} AND JobNo = {filter.JobNo} AND PayWeekNo = {filter.PayWeekNo}";

                Console.WriteLine(sql);

                db.SendData(sql, null, CommandType.Text);
            }
        }

        public void GroupDeleteRawScans(List<int> emps, ScanFilters filter)
        {
            foreach (int emp in emps)
            {
                string filterStatus = "";

                switch (filter.Status)
                {
                    case 1:
                        filterStatus = "AND Status = 'IN'";
                        break;
                    case 2:
                        filterStatus = "AND Status = 'OUT'";
                        break;
                    case 3:
                        filterStatus = "AND (Status = 'IN' OR Status = 'OUT')";
                        break;
                }

                string sql = $"DELETE FROM ScanHistory " +
                $"WHERE EmplNo = {emp} {filterStatus} AND ScaniTime BETWEEN {Convert.ToInt32(filter.StartTime.ToString("hhmmss"))} AND {Convert.ToInt32(filter.EndTime.ToString("hhmmss"))} " +
                $"AND ScanDate = {Convert.ToInt32(filter.Date.ToString("yyyyMMdd"))} AND PayWeekNo = {filter.PayWeekNo}";

                Console.WriteLine(sql);

                db.SendData(sql, null, CommandType.Text);
            }
        }

        public void GroupDeleteRawScansByJob(List<int> emps, ScanFilters filter)
        {
            foreach(int emp in emps)
            {
                string filterStatus = "";

                switch (filter.Status)
                {
                    case 1:
                        filterStatus = "AND Status = 'IN'";
                        break;
                    case 2:
                        filterStatus = "AND Status = 'OUT'";
                        break;
                    case 3:
                        filterStatus = "AND (Status = 'IN' OR Status = 'OUT')";
                        break;
                }

                string sql = $"DELETE FROM ScanHistory " +
                $"WHERE EmplNo = {emp} {filterStatus} AND ScaniTime BETWEEN {Convert.ToInt32(filter.StartTime.ToString("hhmmss"))} AND {Convert.ToInt32(filter.EndTime.ToString("hhmmss"))} " +
                $"AND ScanDate = {Convert.ToInt32(filter.Date.ToString("yyyyMMdd"))} AND JobNo = {filter.JobNo} AND PayWeekNo = {filter.PayWeekNo}";

                Console.WriteLine(sql);

                db.SendData(sql, null, CommandType.Text);
            }
        }

        public void RollBackWeek(List<int> emps, int payWeekNo, int scanDate, int scanTime)
        {
            foreach(int emp in emps)
            {
                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@EmplNo", SqlDbType.Int, 0, emp, ParameterDirection.Input),
                    new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input),
                    new ParmStruct("@ScanDate", SqlDbType.Int, 0, scanDate, ParameterDirection.Input),
                    new ParmStruct("@ScanTime", SqlDbType.Int, 0, scanTime, ParameterDirection.Input)
                };

                db.SendData("TT_spInsertRollBack", parms);
            }
        }

        public bool DeleteSingleScanException(int emplNo, int payWeekNo, int scaniTime, int scanDate)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input),
                new ParmStruct("@ScaniTime", SqlDbType.Int, 0, scaniTime, ParameterDirection.Input),
                new ParmStruct("@ScanDate", SqlDbType.Int, 0, scanDate, ParameterDirection.Input)
            };

            return db.SendData("TT_spDeleteSingleScanException", parms) > 0;
        }

        public bool DeleteAllScanExceptions()
        {
            return db.SendData("delete from ScanExceptions", null, CommandType.Text) > 0;
        }

        public void RollBackExceptions()
        {
            db.SendData("TT_sp_RollBackExceptions");
        }

        public List<ScanException> GetScanExceptions()
        {
            List<ScanException> scanExceptions = new List<ScanException>();

            DataTable dt = db.GetData("TT_spGetScanExceptions");

            foreach(DataRow row in dt.Rows)
            {
                scanExceptions.Add(
                        PopulateScanExceptionObj(row)
                    );
            }

            return scanExceptions;
        }
        #endregion

        #region Private Methods
        private Scan PopulateScanObj(DataRow row)
        {
            Scan scan = new Scan();

            if (row.IsNull("PayWeekNo"))
                scan.PayWeekNo = -1;
            else
                scan.PayWeekNo = Convert.ToInt32(row["PayWeekNo"]);
            if (row.IsNull("CardNo"))
                scan.CardNo = -1;
            else
                scan.CardNo = Convert.ToInt32(row["CardNo"]);
            if (row.IsNull("EmplNo"))
                scan.EmplNo = -1;
            else
                scan.EmplNo = Convert.ToInt32(row["EmplNo"]);
            //if (row.IsNull("Full_Name"))
            //    scan.EmplName = "";
            //else
            //    scan.EmplName = row["Full_Name"].ToString();
            if (row.IsNull("ClockNo"))
                scan.ClockNo = -1;
            else
                scan.ClockNo = Convert.ToInt32(row["ClockNo"]);
            if (row.IsNull("Status"))
                scan.Status = "";
            else
                scan.Status = row["Status"].ToString();
            if (row.IsNull("ScaniTime"))
                scan.ScaniTime = -1;
            else
                scan.ScaniTime = Convert.ToInt32(row["ScaniTime"]);

            string scanTime = scan.ScaniTime.ToString().PadLeft(6, '0');
            scan.DisplayScanTime = $"{scanTime.Substring(0, 2)}:{scanTime.Substring(2, 2)}:{scanTime.Substring(4, 2)}";

            if (row.IsNull("ScanDate"))
                scan.ScanDate = -1;
            else
                scan.ScanDate = Convert.ToInt32(row["ScanDate"]);

            scan.DisplayScanDate = $"{scan.ScanDate.ToString().Substring(0, 4)}-{scan.ScanDate.ToString().Substring(4, 2)}-{scan.ScanDate.ToString().Substring(6, 2)}";

            if (row.IsNull("JobNo"))
                scan.JobNo = -1;
            else
                scan.JobNo = Convert.ToInt32(row["JobNo"]);
            if (row.IsNull("IsActive"))
                scan.IsActive = "";
            else
                scan.IsActive = row["IsActive"].ToString();
            if (row.IsNull("Source"))
                scan.Source = -1;
            else
                scan.Source = Convert.ToInt32(row["Source"]);
            if (row.IsNull("InsDateTime"))
                scan.InsDateTime = "";
            else
                scan.InsDateTime = row["InsDateTime"].ToString();
            if (row.IsNull("State"))
                scan.State = -1;
            else
                scan.State = Convert.ToInt32(row["State"]);
            if (row.IsNull("WorkDay"))
                scan.WorkDay = -1;
            else
                scan.WorkDay = Convert.ToInt32(row["WorkDay"]);

            return scan;
        }

        private ScanException PopulateScanExceptionObj(DataRow row)
        {
            ScanException exception = new ScanException
            {
                EmplNo = Convert.ToInt32(row["EmplNo"]),
                PayWeekNo = Convert.ToInt32(row["PayWeekNo"]),
                ClockNo = Convert.ToInt32(row["ClockNo"]),
                RecNo = Convert.ToInt32(row["RecNo"]),
                Card = Convert.ToInt32(row["Card"]),
                JobNo = Convert.ToInt32(row["JobNo"]),
                ScanTime = row["ScanTime"].ToString(),
                ScanDate = Convert.ToInt32(row["ScanDate"]),
                ScaniTime = Convert.ToInt32(row["ScaniTime"]),
                Status = row["Status"].ToString(),
                Supervis = Convert.ToInt32(row["Supervis"])
            };

            if (row.IsNull("First_Name"))//firtstname
                exception.First_Name = "";
            else
                exception.First_Name = row["First_Name"].ToString();
            if (row.IsNull("Last_Name"))//lastname
                exception.Last_Name = "";
            else
                exception.Last_Name = row["Last_Name"].ToString();
            if (row.IsNull("RxDate"))//rxdate
                exception.RxDate = 0;
            else
                exception.RxDate = Convert.ToInt32(row["RxDate"]);
            if (row.IsNull("State"))//state
                exception.State = 0;
            else
                exception.State = Convert.ToInt32(row["State"]);
            if (row.IsNull("IP"))//ip
                exception.IP = "";
            else
                exception.IP = row["IP"].ToString();
            if (row.IsNull("Message"))//message
                exception.Message = "There is no error message.";
            else
                exception.Message = row["Message"].ToString();
            if (row.IsNull("ExceptCode"))//exceptcode
                exception.ExceptCode = 0;
            else
                exception.ExceptCode = Convert.ToInt32(row["ExceptCode"]);
            if (row.IsNull("InsDateTime"))//insdatetime
                exception.InsDateTime = DateTime.Now;
            else
                exception.InsDateTime = Convert.ToDateTime(row["InsDateTime"]);

            string scanTime = exception.ScaniTime.ToString().PadLeft(6, '0');
            exception.DisplayScanTime = $"{scanTime.Substring(0, 2)}:{scanTime.Substring(2, 2)}:{scanTime.Substring(4, 2)}";
            exception.DisplayScanDate = $"{exception.ScanDate.ToString().Substring(0, 4)}-{exception.ScanDate.ToString().Substring(4, 2)}-{exception.ScanDate.ToString().Substring(6, 2)}";

            return exception;
        }
        #endregion
    }
}
