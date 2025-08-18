using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public enum CommandStatus
    {
        Success = 1,
        IDTaken = -2,
        EmployeeAlreadyHas = -3
    }

    public static class CommandStatusExtensions
    {
        public static string GetMessage(this CommandStatus status, string field, string extraMessage = null)
        {

            switch (status)
            {
                case CommandStatus.Success:
                    return $"Operation completed successfully. {extraMessage}".Trim();
                case CommandStatus.IDTaken:
                    return $"This {(field != null ? field : "ID")} is already taken. {extraMessage}".Trim();
                case CommandStatus.EmployeeAlreadyHas:
                    return $"This employee already has an assigned {(field != null ? field : "ID")}. {extraMessage}".Trim();
                default:
                    return "An error occurred.";
            }

        }
    }

}
