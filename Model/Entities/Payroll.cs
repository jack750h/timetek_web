using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Payroll
    {
        public int StartDate { get; set; }

        public DateTime Date { get; set; }

        public int PayWeekNo { get; set; }

        public int EmplNo { get; set; }

        public string EmplName { get; set; }

        public decimal RegularHours { get; set; }

        public decimal OvertimeHours { get; set; }

        public decimal HolidayHours { get; set; }

        public decimal HolidayOvertimeHours { get; set; }

        public decimal RegularPay { get; set; }

        public decimal OvertimePay { get; set; }

        public decimal HolidayPay { get; set; }

        public decimal HolidayOvertimePay { get; set; }

        public decimal Rate1 { get; set; }

        public decimal Rate2 { get; set; }

        public decimal Rate3 { get; set; }

        public decimal Rate4 { get; set; }
    }
}
