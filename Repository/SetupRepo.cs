using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using Types;

namespace Repository
{
    public class SetupRepo
    {
        private readonly DataAccess db;

        public SetupRepo()
        {
            db = new DataAccess();
        }

        #region Jobs
        public List<Job> GetJobs()
        {
            List<Job> info = new List<Job>();

            DataTable dt = db.GetData("TT_spGetJobs");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateJobObj(row));
            }

            return info;
        }

        public Job GetJob(int jobNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@JobID", SqlDbType.Int, 0, jobNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetJob", parms);

            if (dt.Rows.Count == 0)
                return null;

            return PopulateJobObj(dt.Rows[0]);
        }

        public bool EditJob(Job info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@JobNo", SqlDbType.Int, 0, info.JobID, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.VarChar, 20, info.Description, ParameterDirection.Input),
                new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, info.DepartmentNo, ParameterDirection.Input),
                new ParmStruct("@FKeyNo", SqlDbType.Int, 0, info.FKeyNo, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationId, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Char, 1, (info.Enabled ? "Y" : "N"), ParameterDirection.Input)
            };

            return db.SendData("TT_spEditJob", parms) > 0;
        }

        //public int AddJob(Job info)
        //{
        //    var _newJobID = new ParmStruct("@JobNo", SqlDbType.Int, 0, null, ParameterDirection.Output);

        //    List<ParmStruct> parms = new List<ParmStruct>
        //    {
        //        _newJobID,
        //        new ParmStruct("@Description", SqlDbType.VarChar, 20, info.Description, ParameterDirection.Input),
        //        new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, info.DepartmentNo, ParameterDirection.Input),
        //        new ParmStruct("@FKeyNo", SqlDbType.Int, 0, info.FKeyNo, ParameterDirection.Input),
        //        new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationId, ParameterDirection.Input),
        //        new ParmStruct("@Enabled", SqlDbType.Char, 1, (info.Enabled ? "Y" : "N"), ParameterDirection.Input)
        //    };

        //    db.SendData("TT_spAddJob", parms);

        //    return (int)_newJobID.Value;
        //}

        public int AddJob(Job info)
        {
            var _newJobID = new ParmStruct("@JobNo", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _newJobID,
                 new ParmStruct("@JobID", SqlDbType.Int, 0, info.JobID, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.VarChar, 20, info.Description, ParameterDirection.Input),
                new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, info.DepartmentNo, ParameterDirection.Input),
                new ParmStruct("@FKeyNo", SqlDbType.Int, 0, info.FKeyNo, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationId, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Char, 1, (info.Enabled ? "Y" : "N"), ParameterDirection.Input)
            };

            db.SendData("TT_spAddJob", parms);

            return (int)_newJobID.Value;
        }
        public int GetNextAvailableJobID()
        {
            var _newJobID = new ParmStruct("@JobNo", SqlDbType.Int, 0, null, ParameterDirection.Output);

            db.SendData("TT_spGetNextAvailableJobID", new List<ParmStruct> { _newJobID });

            if (_newJobID.Value != null && _newJobID.Value != DBNull.Value)
            {
                return (int)_newJobID.Value;
            }

            return 0; 
        }

        #endregion

        #region Departments
        public List<Department> GetDepartments()
        {
            List<Department> info = new List<Department>();

            DataTable dt = db.GetData("TT_spGetDepartments");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateDepartmentObj(row));
            }

            return info;
        }

        public Department GetDepartment(int? departmentNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, departmentNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetDepartment", parms);

            if (dt.Rows.Count == 0)
                return null;

            return PopulateDepartmentObj(dt.Rows[0]);
        }

        public bool EditDepartment(Department info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, info.DepartmentNo, ParameterDirection.Input),
                new ParmStruct("@Descript", SqlDbType.VarChar, 20, info.Descript, ParameterDirection.Input),

                new ParmStruct("@FKeyNo", SqlDbType.Int, 0, info.FKeyNo, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Char, 1, (info.Enabled ? "Y" : "N"), ParameterDirection.Input)
            };

            return db.SendData("TT_spEditDepartment", parms) > 0;
        }

        public int AddDepartment(Department info)
        {
            var _departmentIDOutput = new ParmStruct("@DepartmentNo", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _departmentIDOutput,
                new ParmStruct("@Descript", SqlDbType.VarChar, 20, info.Descript, ParameterDirection.Input),
                new ParmStruct("@FKeyNo", SqlDbType.Int, 0, info.FKeyNo, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Char, 1, (info.Enabled ? "Y" : "N"), ParameterDirection.Input)
            };

            db.SendData("TT_spAddDepartment", parms);

            return (int)_departmentIDOutput.Value;
        }
        #endregion

        #region Pay Rates
        public List<PayRate> GetPayRates()
        {
            List<PayRate> info = new List<PayRate>();

            DataTable dt = db.GetData("TT_spGetPayRates");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulatePayRateObj(row));
            }

            return info;
        }

        public PayRate GetPayRate(string payCode)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayCode", SqlDbType.VarChar, 10, payCode, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetPayRate", parms);

            if (dt.Rows.Count == 0)
                return null;

            return PopulatePayRateObj(dt.Rows[0]);
        }

        public CommandStatus EditPayRate(PayRate info, string oldPayCode)
        {
            var _status = new ParmStruct("@StatusCode", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _status,
                new ParmStruct("@PayCode", SqlDbType.VarChar, 6, info.PayCode.Trim(), ParameterDirection.Input),
                new ParmStruct("@Wage", SqlDbType.Money, 0, info.Wage, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Char, 1, (info.Enabled ? "Y" : "N"), ParameterDirection.Input),
                new ParmStruct("@OldPayCode", SqlDbType.VarChar, 6, oldPayCode, ParameterDirection.Input)
            };

            db.SendData("TT_spEditPayRate", parms);

            return (CommandStatus)_status.Value;
        }

        public CommandStatus AddPayRate(PayRate info)
        {
            var _status = new ParmStruct("@StatusCode", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _status,
                new ParmStruct("@PayCode", SqlDbType.VarChar, 6, info.PayCode.Trim(), ParameterDirection.Input),
                new ParmStruct("@Wage", SqlDbType.Money, 0, info.Wage, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Char, 1, (info.Enabled ? "Y" : "N"), ParameterDirection.Input)
            };

            db.SendData("TT_spAddPayRate", parms);

            return (CommandStatus)_status.Value;
        }
        #endregion

        #region Employees
        public List<Employee> GetEmployees()
        {
            List<Employee> info = new List<Employee>();

            DataTable dt = db.GetData("TT_spGetEmployees");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateEmployeeObj(row));
            }

            return info;
        }

        public Employee GetEmployee(int emplNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmployeeID", SqlDbType.Int, 0, emplNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetEmployee", parms);

            if (dt.Rows.Count == 0)
                return null;

            return PopulateEmployeeObj(dt.Rows[0]);
        }

        public bool EditEmployee(Employee info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmployeeID", SqlDbType.Int, 0, info.EmployeeID, ParameterDirection.Input),
                new ParmStruct("@FirstName", SqlDbType.VarChar, 20, info.FirstName, ParameterDirection.Input),
                new ParmStruct("@LastName", SqlDbType.VarChar, 20, info.LastName, ParameterDirection.Input),
                new ParmStruct("@Facility", SqlDbType.Int, 0, info.Facility, ParameterDirection.Input),
                new ParmStruct("@CardNo", SqlDbType.Int, 0, info.CardNumber, ParameterDirection.Input),
                new ParmStruct("@EmailAddress", SqlDbType.VarChar, 100, info.EmailAddress, ParameterDirection.Input),
                new ParmStruct("@PhoneNumber", SqlDbType.VarChar, 20, info.PhoneNumber, ParameterDirection.Input),
                new ParmStruct("@PayrollNumber", SqlDbType.VarChar, 10, info.PayrollNumber, ParameterDirection.Input),
                new ParmStruct("@Gender", SqlDbType.VarChar, 8, info.Gender, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@Category", SqlDbType.VarChar, 8, info.Category, ParameterDirection.Input),
                new ParmStruct("@JobID", SqlDbType.Int, 0, info.JobID, ParameterDirection.Input),
                new ParmStruct("@SupervisorID", SqlDbType.Int, 0, info.SupervisorID, ParameterDirection.Input),
                new ParmStruct("@LogoURL", SqlDbType.VarChar, 200, info.LogoURL, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Char, 1, (info.Enabled ? "Y" : "N"), ParameterDirection.Input),
                new ParmStruct("@Shift", SqlDbType.Int, 0, info.Shift, ParameterDirection.Input),
                new ParmStruct("@RegularRate", SqlDbType.Money, 0, info.RegularRate, ParameterDirection.Input),
                new ParmStruct("@OvertimeRate", SqlDbType.Money, 0, info.OvertimeRate, ParameterDirection.Input),
                new ParmStruct("@BonusRate", SqlDbType.Money, 0, info.BonusRate, ParameterDirection.Input),
                new ParmStruct("@SundayRate", SqlDbType.Money, 0, info.SundayRate, ParameterDirection.Input),
                new ParmStruct("@DblOvertimeRate", SqlDbType.Money, 0, info.DblOvertimeRate, ParameterDirection.Input),
                new ParmStruct("@HolidayRate", SqlDbType.Money, 0, info.HolidayRate, ParameterDirection.Input),
                new ParmStruct("@RegularCode", SqlDbType.VarChar, 6, info.RegularCode, ParameterDirection.Input),
                new ParmStruct("@OvertimeCode", SqlDbType.VarChar, 6, info.OvertimeCode, ParameterDirection.Input),
                new ParmStruct("@BonusCode", SqlDbType.VarChar, 6, info.BonusCode, ParameterDirection.Input),
                new ParmStruct("@SundayCode", SqlDbType.VarChar, 6, info.SundayCode, ParameterDirection.Input),
                new ParmStruct("@DblOvertimeCode", SqlDbType.VarChar, 6, info.DblOvertimeCode, ParameterDirection.Input),
                new ParmStruct("@HolidayCode", SqlDbType.VarChar, 6, info.HolidayCode, ParameterDirection.Input),
                new ParmStruct("@PayrollFilter", SqlDbType.Int, 0, info.PayrollFilter, ParameterDirection.Input),
                new ParmStruct("@AccessGroupNumber", SqlDbType.Int, 0, info.AccessGroupNumber, ParameterDirection.Input),
                new ParmStruct("@CalcHours", SqlDbType.Bit, 0, info.CalcHours, ParameterDirection.Input),
                new ParmStruct("@UseInOut", SqlDbType.Bit, 0, info.UseInOut, ParameterDirection.Input),
                new ParmStruct("@StoresCardLogin", SqlDbType.Bit, 0, info.StoresCardLogin, ParameterDirection.Input),
                new ParmStruct("@NoCostPPE", SqlDbType.Bit, 0, info.NoCostPPE, ParameterDirection.Input),
                new ParmStruct("@EmployeePIN", SqlDbType.Int, 0, info.EmployeePin, ParameterDirection.Input)
            };

            return db.SendData("TT_spEditEmployee", parms) > 0;
        }

        public int AddEmployee(Employee info)
        {
            var _employeeIDOutput = new ParmStruct("@NewEmployeeID", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _employeeIDOutput,
                new ParmStruct("@FirstName", SqlDbType.VarChar, 20, info.FirstName, ParameterDirection.Input),
                new ParmStruct("@LastName", SqlDbType.VarChar, 20, info.LastName, ParameterDirection.Input),
                new ParmStruct("@EmailAddress", SqlDbType.VarChar, 100, info.EmailAddress, ParameterDirection.Input),
                new ParmStruct("@PhoneNumber", SqlDbType.VarChar, 20, info.PhoneNumber, ParameterDirection.Input),
                new ParmStruct("@PayrollNumber", SqlDbType.VarChar, 10, info.PayrollNumber, ParameterDirection.Input),
                new ParmStruct("@Gender", SqlDbType.VarChar, 8, info.Gender, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@Category", SqlDbType.VarChar, 8, info.Category, ParameterDirection.Input),
                new ParmStruct("@JobID", SqlDbType.Int, 0, info.JobID, ParameterDirection.Input),
                new ParmStruct("@SupervisorID", SqlDbType.Int, 0, info.SupervisorID, ParameterDirection.Input),
                new ParmStruct("@LogoURL", SqlDbType.VarChar, 200, info.LogoURL, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Char, 1, (info.Enabled ? "Y" : "N"), ParameterDirection.Input),
                new ParmStruct("@Shift", SqlDbType.Int, 0, info.Shift, ParameterDirection.Input),
                new ParmStruct("@RegularRate", SqlDbType.Money, 0, info.RegularRate, ParameterDirection.Input),
                new ParmStruct("@OvertimeRate", SqlDbType.Money, 0, info.OvertimeRate, ParameterDirection.Input),
                new ParmStruct("@BonusRate", SqlDbType.Money, 0, info.BonusRate, ParameterDirection.Input),
                new ParmStruct("@SundayRate", SqlDbType.Money, 0, info.SundayRate, ParameterDirection.Input),
                new ParmStruct("@DblOvertimeRate", SqlDbType.Money, 0, info.DblOvertimeRate, ParameterDirection.Input),
                new ParmStruct("@HolidayRate", SqlDbType.Money, 0, info.HolidayRate, ParameterDirection.Input),
                new ParmStruct("@RegularCode", SqlDbType.VarChar, 6, info.RegularCode, ParameterDirection.Input),
                new ParmStruct("@OvertimeCode", SqlDbType.VarChar, 6, info.OvertimeCode, ParameterDirection.Input),
                new ParmStruct("@BonusCode", SqlDbType.VarChar, 6, info.BonusCode, ParameterDirection.Input),
                new ParmStruct("@SundayCode", SqlDbType.VarChar, 6, info.SundayCode, ParameterDirection.Input),
                new ParmStruct("@DblOvertimeCode", SqlDbType.VarChar, 6, info.DblOvertimeCode, ParameterDirection.Input),
                new ParmStruct("@HolidayCode", SqlDbType.VarChar, 6, info.HolidayCode, ParameterDirection.Input),
                new ParmStruct("@PayrollFilter", SqlDbType.Int, 0, info.PayrollFilter, ParameterDirection.Input),
                new ParmStruct("@AccessGroupNumber", SqlDbType.Int, 0, info.AccessGroupNumber, ParameterDirection.Input),
                new ParmStruct("@CalcHours", SqlDbType.Bit, 0, info.CalcHours, ParameterDirection.Input),
                new ParmStruct("@UseInOut", SqlDbType.Bit, 0, info.UseInOut, ParameterDirection.Input),
                new ParmStruct("@StoresCardLogin", SqlDbType.Bit, 0, info.StoresCardLogin, ParameterDirection.Input),
                new ParmStruct("@NoCostPPE", SqlDbType.Bit, 0, info.NoCostPPE, ParameterDirection.Input),
                new ParmStruct("@EmployeePIN", SqlDbType.Int, 0, info.EmployeePin, ParameterDirection.Input)
            };

            db.SendData("TT_spAddEmployee", parms);

            return _employeeIDOutput.Value != DBNull.Value ? (int)_employeeIDOutput.Value : -1;
        }

        public bool ToggleEmployee(Employee emp)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmployeeID", SqlDbType.Int, 0, emp.EmployeeID, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Char, 1, (emp.Enabled ? 'Y' : 'N'), ParameterDirection.Input)
            };

            return db.SendData("TT_spToggleEmployee", parms) > 0;
        }
        #endregion

        #region Cards
        public List<Card> GetCards()
        {
            List<Card> info = new List<Card>();

            DataTable dt = db.GetData("TT_spGetCards");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new Card
                        {
                            CardNumber = Convert.ToInt32(row["Card"]),
                            EmployeeID = Convert.ToInt32(row["EmplNo"]),
                            EmployeeName = row["Name"].ToString(),
                            Facility = row["HIDCardLocation"] != DBNull.Value ? Convert.ToInt32(row["HIDCardLocation"]) : (int?)null
                        }
                    );
            }

            return info;
        }

        public CommandStatus AddCard(Card card)
        {
            var _status = new ParmStruct("@StatusCode", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _status,
                new ParmStruct("@CardNo", SqlDbType.Int, 0, card.CardNumber, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, card.EmployeeID, ParameterDirection.Input),
                new ParmStruct("@HIDCardLocation", SqlDbType.Int, 0, card.Facility, ParameterDirection.Input)
            };

            db.SendData("TT_spAddCard", parms);

            return (CommandStatus)_status.Value;
        }

        public CommandStatus EditCard(Card card)
        {
            var _status = new ParmStruct("@StatusCode", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _status,
                new ParmStruct("@CardNo", SqlDbType.Int, 0, card.CardNumber, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, card.EmployeeID, ParameterDirection.Input),
                new ParmStruct("@HIDCardLocation", SqlDbType.Int, 0, card.Facility, ParameterDirection.Input)
            };

            db.SendData("TT_spEditCard", parms);

            return (CommandStatus)_status.Value;
        }

        public bool DeleteCard(int cardNo, int emplNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@CardNo", SqlDbType.Int, 0, cardNo, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input)
            };

            return db.SendData("TT_spDeleteCard", parms) > 0;
        }

        #endregion

        #region Locations
        public List<Location> GetLocations()
        {
            List<Location> info = new List<Location>();

            DataTable dt = db.GetData("TT_spGetLocations");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new Location
                        {
                            LocationID = Convert.ToInt32(row["LocationId"]),
                            LocationName = row["LocationName"].ToString(),
                            Description = row["Description"].ToString()
                        }
                    );
            }

            return info;
        }

        public Location GetLocation(int locationID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationID", SqlDbType.Int, 0, locationID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetLocation", parms);

            return new Location
            {
                LocationID = Convert.ToInt32(dt.Rows[0]["LocationId"]),
                LocationName = dt.Rows[0]["LocationName"].ToString(),
                Description = dt.Rows[0]["Description"].ToString()
            };
        }

        public bool AddLocation(Location info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationName", SqlDbType.VarChar, 20, info.LocationName, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.VarChar, 100, info.Description, ParameterDirection.Input)
            };

            return db.SendData("TT_spAddLocation", parms) > 0;
        }

        public bool EditLocation(Location info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@LocationName", SqlDbType.VarChar, 20, info.LocationName, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.VarChar, 100, info.Description, ParameterDirection.Input)
            };

            return db.SendData("TT_spEditLocation", parms) > 0;
        }
        #endregion

        #region Shifts
        public List<Shift> GetShifts()
        {
            List<Shift> info = new List<Shift>();

            DataTable dt = db.GetData("TT_spGetShifts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(new Shift
                {
                    ShiftNo = Convert.ToInt32(row["ShiftNo"]),
                    Name = row["Name"].ToString()
                });
            }

            return info;
        }

        public Shift GetShift(int shiftID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ShiftNo", SqlDbType.Int, 0, shiftID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetShift", parms);

            if (dt.Rows.Count == 0)
                return null;

            return new Shift
            {
                ShiftNo = Convert.ToInt32(dt.Rows[0]["ShiftNo"]),
                Name = dt.Rows[0]["Name"].ToString(),
                No_In_Before = dt.Rows[0].IsNull("No_In_Before") ? (int?)null : Convert.ToInt32(dt.Rows[0]["No_In_Before"]),
                No_Out_After = dt.Rows[0].IsNull("No_Out_After") ? (int?)null : Convert.ToInt32(dt.Rows[0]["No_Out_After"]),
                Rnd_DayIn_To = dt.Rows[0].IsNull("Rnd_DayIn_To") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_DayIn_To"]),
                Rnd_DayOut_To = dt.Rows[0].IsNull("Rnd_DayOut_To") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_DayOut_To"]),
                Rnd_DayIn_Rule = dt.Rows[0].IsNull("Rnd_DayIn_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_DayIn_Rule"]),
                Rnd_DayOut_Rule = dt.Rows[0].IsNull("Rnd_DayOut_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_DayOut_Rule"]),
                Out_To_Lunch = dt.Rows[0].IsNull("Out_To_Lunch") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Out_To_Lunch"]),
                In_From_Lunch = dt.Rows[0].IsNull("In_From_Lunch") ? (int?)null : Convert.ToInt32(dt.Rows[0]["In_From_Lunch"]),
                Out_To_Supper = dt.Rows[0].IsNull("Out_To_Supper") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Out_To_Supper"]),
                In_From_Supper = dt.Rows[0].IsNull("In_From_Supper") ? (int?)null : Convert.ToInt32(dt.Rows[0]["In_From_Supper"]),
                Lunch_Start = dt.Rows[0].IsNull("Lunch_Start") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Lunch_Start"]),
                Lunch_End = dt.Rows[0].IsNull("Lunch_End") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Lunch_End"]),
                Supper_Start = dt.Rows[0].IsNull("Supper_Start") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Supper_Start"]),
                Supper_End = dt.Rows[0].IsNull("Supper_End") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Supper_End"]),
                Rnd_LunchOut_Rule = dt.Rows[0].IsNull("Rnd_LunchOut_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_LunchOut_Rule"]),
                Rnd_LunchIn_Rule = dt.Rows[0].IsNull("Rnd_LunchIn_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_LunchIn_Rule"]),
                Rnd_BreakOut_Rule = dt.Rows[0].IsNull("Rnd_BreakOut_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_BreakOut_Rule"]),
                Rnd_BreakIn_Rule = dt.Rows[0].IsNull("Rnd_BreakIn_Rule") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Rnd_BreakIn_Rule"]),
                OT_After = dt.Rows[0].IsNull("OT_After") ? (int?)null : Convert.ToInt32(dt.Rows[0]["OT_After"]),
                ENDWEEK_OUT = dt.Rows[0].IsNull("ENDWEEK_OUT") ? "" : dt.Rows[0]["ENDWEEK_OUT"].ToString(),
                ENDDAY_OUT = dt.Rows[0].IsNull("ENDDAY_OUT") ? "" : dt.Rows[0]["ENDDAY_OUT"].ToString(),
                Pay_Sunday_Bonus = dt.Rows[0].IsNull("Pay_Sunday_Bonus") ? "" : dt.Rows[0]["Pay_Sunday_Bonus"].ToString(),
                OT_OUTSIDE_SHIFT_START = dt.Rows[0].IsNull("OT_OUTSIDE_SHIFT_START") ? (bool?)null : Convert.ToBoolean(dt.Rows[0]["OT_OUTSIDE_SHIFT_START"]),
                OT_OUTSIDE_SHIFT_END = dt.Rows[0].IsNull("OT_OUTSIDE_SHIFT_END") ? (bool?)null : Convert.ToBoolean(dt.Rows[0]["OT_OUTSIDE_SHIFT_END"]),
                OT_INSIDE_LUNCH_START = dt.Rows[0].IsNull("OT_INSIDE_LUNCH_START") ? (bool?)null : Convert.ToBoolean(dt.Rows[0]["OT_INSIDE_LUNCH_START"]),
                OT_INSIDE_LUNCH_END = dt.Rows[0].IsNull("OT_INSIDE_LUNCH_END") ? (bool?)null : Convert.ToBoolean(dt.Rows[0]["OT_INSIDE_LUNCH_END"]),
                Lunch_After = dt.Rows[0].IsNull("Lunch_After") ? (int?)null : Convert.ToInt32(dt.Rows[0]["Lunch_After"]),
                DAYOUT_AFTER = dt.Rows[0].IsNull("DAYOUT_AFTER") ? (int?)null : Convert.ToInt32(dt.Rows[0]["DAYOUT_AFTER"]),
                Rate_Formula = dt.Rows[0].IsNull("Rate_Formula") ? "" : dt.Rows[0]["Rate_Formula"].ToString(),
                Premium = dt.Rows[0].IsNull("Premium") ? "" : dt.Rows[0]["Premium"].ToString()
            };
        }

        public bool AddShift(Shift info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Name", SqlDbType.VarChar, 15, info.Name, ParameterDirection.Input),
                new ParmStruct("@No_In_Before", SqlDbType.Int, 0, info.No_In_Before, ParameterDirection.Input),
                new ParmStruct("@No_Out_After", SqlDbType.Int, 0, info.No_Out_After, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayIn_To", SqlDbType.Int, 0, info.Rnd_DayIn_To, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayOut_To", SqlDbType.Int, 0, info.Rnd_DayOut_To, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayIn_Rule", SqlDbType.Int, 0, info.Rnd_DayIn_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayOut_Rule", SqlDbType.Int, 0, info.Rnd_DayOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Out_To_Lunch", SqlDbType.Int, 0, info.Out_To_Lunch, ParameterDirection.Input),
                new ParmStruct("@In_From_Lunch", SqlDbType.Int, 0, info.In_From_Lunch, ParameterDirection.Input),
                new ParmStruct("@Out_To_Supper", SqlDbType.Int, 0, info.Out_To_Supper, ParameterDirection.Input),
                new ParmStruct("@In_From_Supper", SqlDbType.Int, 0, info.In_From_Supper, ParameterDirection.Input),
                new ParmStruct("@Lunch_Start", SqlDbType.Int, 0, info.Lunch_Start, ParameterDirection.Input),
                new ParmStruct("@Lunch_End", SqlDbType.Int, 0, info.Lunch_End, ParameterDirection.Input),
                new ParmStruct("@Supper_Start", SqlDbType.Int, 0, info.Supper_Start, ParameterDirection.Input),
                new ParmStruct("@Supper_End", SqlDbType.Int, 0, info.Supper_End, ParameterDirection.Input),
                new ParmStruct("@Rnd_LunchOut_Rule", SqlDbType.Int, 0, info.Rnd_LunchOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_LunchIn_Rule", SqlDbType.Int, 0, info.Rnd_LunchIn_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_BreakOut_Rule", SqlDbType.Int, 0, info.Rnd_BreakOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_BreakIn_Rule", SqlDbType.Int, 0, info.Rnd_BreakIn_Rule, ParameterDirection.Input),
                new ParmStruct("@OT_After", SqlDbType.Int, 0, info.OT_After, ParameterDirection.Input),
                new ParmStruct("@ENDWEEK_OUT", SqlDbType.VarChar, 1, info.ENDWEEK_OUT, ParameterDirection.Input),
                new ParmStruct("@ENDDAY_OUT", SqlDbType.VarChar, 1, info.ENDDAY_OUT, ParameterDirection.Input),
                new ParmStruct("@Pay_Sunday_Bonus", SqlDbType.VarChar, 1, info.Pay_Sunday_Bonus, ParameterDirection.Input),
                new ParmStruct("@OT_OUTSIDE_SHIFT_START", SqlDbType.Bit, 0, info.OT_OUTSIDE_SHIFT_START, ParameterDirection.Input),
                new ParmStruct("@OT_OUTSIDE_SHIFT_END", SqlDbType.Bit, 0, info.OT_OUTSIDE_SHIFT_END, ParameterDirection.Input),
                new ParmStruct("@OT_INSIDE_LUNCH_END", SqlDbType.Bit, 0, info.OT_INSIDE_LUNCH_END, ParameterDirection.Input),
                new ParmStruct("@OT_INSIDE_LUNCH_START", SqlDbType.Bit, 0, info.OT_INSIDE_LUNCH_START, ParameterDirection.Input),
                new ParmStruct("@Lunch_After", SqlDbType.Int, 0, info.Lunch_After, ParameterDirection.Input),
                new ParmStruct("@DAYOUT_AFTER", SqlDbType.Int, 0, info.DAYOUT_AFTER, ParameterDirection.Input),
                new ParmStruct("@Rate_Formula", SqlDbType.VarChar, 20, info.Rate_Formula, ParameterDirection.Input),
                new ParmStruct("@Premium", SqlDbType.VarChar, 10, info.Premium, ParameterDirection.Input)
            };

            return db.SendData("TT_spAddShift", parms) > 0;
        }

        public bool EditShift(Shift info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@ShiftNo", SqlDbType.Int, 0, info.ShiftNo, ParameterDirection.Input),
                new ParmStruct("@Name", SqlDbType.VarChar, 15, info.Name, ParameterDirection.Input),
                new ParmStruct("@No_In_Before", SqlDbType.Int, 0, info.No_In_Before, ParameterDirection.Input),
                new ParmStruct("@No_Out_After", SqlDbType.Int, 0, info.No_Out_After, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayIn_To", SqlDbType.Int, 0, info.Rnd_DayIn_To, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayOut_To", SqlDbType.Int, 0, info.Rnd_DayOut_To, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayIn_Rule", SqlDbType.Int, 0, info.Rnd_DayIn_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_DayOut_Rule", SqlDbType.Int, 0, info.Rnd_DayOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Out_To_Lunch", SqlDbType.Int, 0, info.Out_To_Lunch, ParameterDirection.Input),
                new ParmStruct("@In_From_Lunch", SqlDbType.Int, 0, info.In_From_Lunch, ParameterDirection.Input),
                new ParmStruct("@Out_To_Supper", SqlDbType.Int, 0, info.Out_To_Supper, ParameterDirection.Input),
                new ParmStruct("@In_From_Supper", SqlDbType.Int, 0, info.In_From_Supper, ParameterDirection.Input),
                new ParmStruct("@Lunch_Start", SqlDbType.Int, 0, info.Lunch_Start, ParameterDirection.Input),
                new ParmStruct("@Lunch_End", SqlDbType.Int, 0, info.Lunch_End, ParameterDirection.Input),
                new ParmStruct("@Supper_Start", SqlDbType.Int, 0, info.Supper_Start, ParameterDirection.Input),
                new ParmStruct("@Supper_End", SqlDbType.Int, 0, info.Supper_End, ParameterDirection.Input),
                new ParmStruct("@Rnd_LunchOut_Rule", SqlDbType.Int, 0, info.Rnd_LunchOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_LunchIn_Rule", SqlDbType.Int, 0, info.Rnd_LunchIn_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_BreakOut_Rule", SqlDbType.Int, 0, info.Rnd_BreakOut_Rule, ParameterDirection.Input),
                new ParmStruct("@Rnd_BreakIn_Rule", SqlDbType.Int, 0, info.Rnd_BreakIn_Rule, ParameterDirection.Input),
                new ParmStruct("@OT_After", SqlDbType.Int, 0, info.OT_After, ParameterDirection.Input),
                new ParmStruct("@ENDWEEK_OUT", SqlDbType.VarChar, 1, info.ENDWEEK_OUT, ParameterDirection.Input),
                new ParmStruct("@ENDDAY_OUT", SqlDbType.VarChar, 1, info.ENDDAY_OUT, ParameterDirection.Input),
                new ParmStruct("@Pay_Sunday_Bonus", SqlDbType.VarChar, 1, info.Pay_Sunday_Bonus, ParameterDirection.Input),
                new ParmStruct("@OT_OUTSIDE_SHIFT_START", SqlDbType.Bit, 0, info.OT_OUTSIDE_SHIFT_START, ParameterDirection.Input),
                new ParmStruct("@OT_OUTSIDE_SHIFT_END", SqlDbType.Bit, 0, info.OT_OUTSIDE_SHIFT_END, ParameterDirection.Input),
                new ParmStruct("@OT_INSIDE_LUNCH_END", SqlDbType.Bit, 0, info.OT_INSIDE_LUNCH_END, ParameterDirection.Input),
                new ParmStruct("@OT_INSIDE_LUNCH_START", SqlDbType.Bit, 0, info.OT_INSIDE_LUNCH_START, ParameterDirection.Input),
                new ParmStruct("@Lunch_After", SqlDbType.Int, 0, info.Lunch_After, ParameterDirection.Input),
                new ParmStruct("@DAYOUT_AFTER", SqlDbType.Int, 0, info.DAYOUT_AFTER, ParameterDirection.Input),
                new ParmStruct("@Rate_Formula", SqlDbType.VarChar, 20, info.Rate_Formula, ParameterDirection.Input),
                new ParmStruct("@Premium", SqlDbType.VarChar, 10, info.Premium, ParameterDirection.Input)
            };

            return db.SendData("TT_spEditShift", parms) > 0;
        }
        #endregion

        #region Supervisors
        public List<Supervisor> GetSupervisors()
        {
            List<Supervisor> info = new List<Supervisor>();

            DataTable dt = db.GetData("TT_spGetSupervisors2");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        new Supervisor
                        {
                            EmplNo = Convert.ToInt32(row["EmplNo"]),
                            FullName = row["Name"].ToString()
                        }
                    );
            }

            return info;
        }

        public bool CreateSupervisor(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            return db.SendData("TT_spCreateSupervisor", parms) > 0;
        }

        public bool DemoteSupervisor(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            return db.SendData("TT_spDemoteSupervisor", parms) > 0;
        }
        #endregion

        #region Private Methods
        private static Employee PopulateEmployeeObj(DataRow row)
        {
            return new Employee
            {
                EmployeeID = Convert.ToInt32(row["EmplNo"]),
                FirstName = row["First_Name"].ToString().Trim(),
                LastName = row["Last_Name"].ToString().Trim(),
                FullName = row["Name"].ToString().Trim(),
                Gender = row["Gender"] != DBNull.Value ? row["Gender"].ToString().Trim() : null,
                EmailAddress = row["EMail"] != DBNull.Value ? row["EMail"].ToString().Trim() : null,
                PhoneNumber = row["PhoneNumber"] != DBNull.Value ? row["PhoneNumber"].ToString().Trim() : null,
                PayrollFilter = row["PayRollFilter"] != DBNull.Value ? Convert.ToInt32(row["PayRollFilter"]) : (int?)null,

                Status = row["Status"] != DBNull.Value ? row["Status"].ToString() : null,
                Facility = row["HIDCardLocation"] != DBNull.Value ? Convert.ToInt32(row["HIDCardLocation"]) : (int?)null,
                CardNumber = row["Card"] != DBNull.Value ? Convert.ToInt32(row["Card"]) : (int?)null,
                PayrollNumber = row["PayRoll"] != DBNull.Value ? row["PayRoll"].ToString().Trim() : null,
                LocationID = row["LocationID"] != DBNull.Value ? Convert.ToInt32(row["LocationID"]) : (int?)null,
                Shift = row["Shift"] != DBNull.Value ? Convert.ToInt32(row["Shift"]) : (int?)null,
                Category = row["Category"] != DBNull.Value ? row["Category"].ToString().Trim() : null,
                JobID = row["Reg_Dept"] != DBNull.Value ? Convert.ToInt32(row["Reg_Dept"]) : (int?)null,
                SupervisorID = row["Supervisor"] != DBNull.Value ? Convert.ToInt32(row["Supervisor"]) : (int?)null,

                RegularRate = row["Reg_Rate"] != DBNull.Value ? Math.Round(Convert.ToDecimal(row["Reg_Rate"]), 2) : (decimal?)null,
                OvertimeRate = row["OT_Rate"] != DBNull.Value ? Math.Round(Convert.ToDecimal(row["OT_Rate"]), 2) : (decimal?)null,
                SundayRate = row["Oth_Rate"] != DBNull.Value ? Math.Round(Convert.ToDecimal(row["Oth_Rate"]), 2) : (decimal?)null,
                BonusRate = row["Bonus"] != DBNull.Value ? Math.Round(Convert.ToDecimal(row["Bonus"]), 2) : (decimal?)null,
                DblOvertimeRate = row["DOT_Rate"] != DBNull.Value ? Math.Round(Convert.ToDecimal(row["DOT_Rate"]), 2) : (decimal?)null,
                HolidayRate = row["Hol_Rate"] != DBNull.Value ? Math.Round(Convert.ToDecimal(row["Hol_Rate"]), 2) : (decimal?)null,

                RegularCode = row["Reg_Code"] != DBNull.Value ? row["Reg_Code"].ToString().Trim() : null,
                OvertimeCode = row["OT_Code"] != DBNull.Value ? row["OT_Code"].ToString().Trim() : null,
                SundayCode = row["Oth_Code"] != DBNull.Value ? row["Oth_Code"].ToString().Trim() : null,
                BonusCode = row["Bon_Code"] != DBNull.Value ? row["Bon_Code"].ToString().Trim() : null,
                DblOvertimeCode = row["DOT_Code"] != DBNull.Value ? row["DOT_Code"].ToString().Trim() : null,
                HolidayCode = row["Hol_Code"] != DBNull.Value ? row["Hol_Code"].ToString().Trim() : null,

                Enabled = row["Enabled"] != DBNull.Value ? Convert.ToChar(row["Enabled"]) == 'Y' : false,
                LastScanDateTime = row["LastScanDateTime"] != DBNull.Value ? row["LastScanDateTime"].ToString() : null,
                AccessGroupNumber = row["AccessGroupNo"] != DBNull.Value ? Convert.ToInt32(row["AccessGroupNo"]) : (int?)null,
                LogoURL = row["EmplLogo"] != DBNull.Value ? row["EmplLogo"].ToString() : null,
                CalcHours = row["CalcHours"] != DBNull.Value ? Convert.ToBoolean(row["CalcHours"]) : false,
                UseInOut = row["UseInOut"] != DBNull.Value ? Convert.ToBoolean(row["UseInOut"]) : false,

                StoresBalance = row["Stores_Balance"] != DBNull.Value ? Convert.ToDecimal(row["Stores_Balance"]) : (decimal?)null,
                StoresCardLogin = row["StoresCardLogin"] != DBNull.Value ? Convert.ToBoolean(row["StoresCardLogin"]) : false,
                NoCostPPE = row["NoCostPPE"] != DBNull.Value ? Convert.ToBoolean(row["NoCostPPE"]) : false,
                EmployeePin = row["EmplPin"] != DBNull.Value ? Convert.ToInt32(row["EmplPin"]) : (int?)null,

                WorkDay = row["WorkDay"] != DBNull.Value ? Convert.ToInt32(row["WorkDay"]) : (int?)null,
                LastInDate = row["Last_In_Date"] != DBNull.Value ? Convert.ToInt32(row["Last_In_Date"]) : (int?)null,
                LastInTime = row["Last_In_Time"] != DBNull.Value ? Convert.ToInt32(row["Last_In_Time"]) : (int?)null,
                LastInDept = row["Last_In_Dept"] != DBNull.Value ? Convert.ToInt32(row["Last_In_Dept"]) : (int?)null,
                LastOutDate = row["Last_Out_Date"] != DBNull.Value ? Convert.ToInt32(row["Last_Out_Date"]) : (int?)null,
                LastOutTime = row["Last_Out_Time"] != DBNull.Value ? Convert.ToInt32(row["Last_Out_Time"]) : (int?)null,
                LastOutDept = row["Last_Out_Dept"] != DBNull.Value ? Convert.ToInt32(row["Last_Out_Dept"]) : (int?)null,
            };
        }



        private static PayRate PopulatePayRateObj(DataRow row)
        {
            PayRate info = new PayRate
            {
                PayCode = row["PayCode"].ToString().Trim(),
                Wage = Convert.ToDecimal(row["Wage"]),
                Enabled = Convert.ToChar(row["Enabled"]) == 'Y'
            };

            info.DisplayName = $"{info.PayCode.Trim()} - {Math.Round(info.Wage, 2)}";

            return info;
        }

        private static Department PopulateDepartmentObj(DataRow row)
        {
            Department info = new Department
            {
                DepartmentNo = Convert.ToInt32(row["DepartmentNo"]),
                Descript = row["Descript"].ToString(),
                Enabled = Convert.ToChar(row["Enabled"]) == 'Y',
                FKeyNo = row["FKeyNo"] != DBNull.Value ? Convert.ToInt32(row["FKeyNo"]) : (int?)null
            };

            return info;
        }

        private static Job PopulateJobObj(DataRow row)
        {
            Job info = new Job
            {
                JobID = Convert.ToInt32(row["FunctionNo"]),
                Description = row["Description"].ToString(),
                Enabled = Convert.ToChar(row["Enabled"]) == 'Y',
                DepartmentNo = Convert.ToInt32(row["DepartmentNo"]),
                Department = row["Department"].ToString(),
                LocationId = row.IsNull("LocationId") ? (int?)null : Convert.ToInt32(row["LocationId"]),
                Location = row.IsNull("Location") ? null : row["Location"].ToString(),
                FKeyNo = row["FKeyNo"] != DBNull.Value ? Convert.ToInt32(row["FKeyNo"]) : (int?)null
            };

            return info;
        }
        #endregion
    }
}
