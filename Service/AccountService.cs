using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AccountService
    {
        private AccountRepo repo;

        public AccountService()
        {
            repo = new AccountRepo();
        }

        public List<Account> GetAccounts()
        {
            return repo.GetAccounts();
        }

        public Account GetAccount(int? id)
        {
            return repo.GetAccount(id);
        }

        public CommandStatus AddAccount(Account info)
        {
            return repo.AddAccount(info);
        }

        public CommandStatus EditAccount(Account info)
        {
            return repo.EditAccount(info);
        }

        public Login ValidateUser(string username, string password)
        {
            return repo.ValidateUser(username, password);
        }

        public bool UpdateLoginTime(int id)
        {
            return repo.UpdateLoginTime(id);
        }
    }
}
