using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class AccountRepo
    {
        private DataAccess db;

        public AccountRepo()
        {
            db = new DataAccess();
        }

        public List<Account> GetAccounts()
        {
            List<Account> info = new List<Account>();

            DataTable dt = db.GetData("TT_spGetAccounts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateAccount(row));
            }

            return info;
        }

        public Account GetAccount(int? id)
        {
            if (id == null)
                return null;

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@AccountID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spGetAccount", parms);

            if (dt.Rows.Count > 0)
            {
                return PopulateAccount(dt.Rows[0]);
            }

            return null;
        }

        public CommandStatus AddAccount(Account info)
        {
            var _status = new ParmStruct("@StatusCode", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _status,
                new ParmStruct("@Username", SqlDbType.VarChar, 50, info.Username.Trim(), ParameterDirection.Input),
                new ParmStruct("@Password", SqlDbType.VarChar, 255, info.Password.Trim(), ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@Role", SqlDbType.Int, 0, info.Role, ParameterDirection.Input),

            };

            db.SendData("TT_spAddAccount", parms);

            return (CommandStatus)_status.Value;
        }

        public CommandStatus EditAccount(Account info)
        {
            var _status = new ParmStruct("@StatusCode", SqlDbType.Int, 0, null, ParameterDirection.Output);

            List<ParmStruct> parms = new List<ParmStruct>
            {
                _status,
                new ParmStruct("@AccountID", SqlDbType.Int, 0, info.AccountID, ParameterDirection.Input),
                new ParmStruct("@Username", SqlDbType.VarChar, 50, info.Username.Trim(), ParameterDirection.Input),
                new ParmStruct("@NewPassword", SqlDbType.VarChar, 255, (info.Password != null ? info.Password.Trim() : null), ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@Role", SqlDbType.Int, 0, info.Role, ParameterDirection.Input),

            };

            db.SendData("TT_spEditAccount", parms);

            return (CommandStatus)_status.Value;
        }

        public Login ValidateUser(string userName, string password)
        {
            Login user = null;

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Username", SqlDbType.VarChar, 50, userName, ParameterDirection.Input),
                new ParmStruct("@Password", SqlDbType.VarChar, 255, HashPassword(password), ParameterDirection.Input)
            };

            DataTable dt = db.GetData("TT_spValidateUser", parms);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                user = PopulateLogin(row);
            }

            return user;
        }

        public bool UpdateLoginTime(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DateTime", SqlDbType.DateTime, 0, DateTime.Now, ParameterDirection.Input),
                new ParmStruct("@ID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            return db.SendData("TT_spUpdateLoginTime", parms) > 0;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private static Login PopulateLogin(DataRow row)
        {
            Login login = new Login
            {
                ID = Convert.ToInt32(row["ID"]),
                Username = row["Username"].ToString(),
                Password = row["Password"].ToString(),
                Access = Convert.ToInt32(row["Access"]),
            };

            if (row.IsNull("LastLoggedIn"))
                login.LastLoggedIn = null;
            else
                login.LastLoggedIn = Convert.ToDateTime(row["LastLoggedIn"]);

            return login;
        }

        private static Account PopulateAccount(DataRow row)
        {
            return new Account
            {
                AccountID = Convert.ToInt32(row["ID"]),
                Username = row["Username"].ToString(),
                LocationID = Convert.ToInt32(row["LocationID"]),
                LocationName = row["LocationName"].ToString(),
                Role = (UserRole)Convert.ToInt32(row["Access"]),
                LastLoggedIn = row["LastLoggedIn"] != DBNull.Value ? Convert.ToDateTime(row["LastLoggedIn"]) : (DateTime?)null
            };
        }
    }
}
