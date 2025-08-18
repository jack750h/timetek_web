using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ScanException
    {
        public int EmplNo { get; set; }

        public string First_Name { get; set; }

        public string Last_Name { get; set; }

        public int PayWeekNo { get; set; }

        public int ClockNo { get; set; }

        public int RxDate { get; set; }

        public int RecNo { get; set; }

        public int Card { get; set; }

        public int JobNo { get; set; }

        public string ScanTime { get; set; }

        public int ScanDate { get; set; }

        public int ScaniTime { get; set; }

        public string DisplayScanTime { get; set; }

        public string DisplayScanDate { get; set; }

        public int State { get; set; }

        public string Status { get; set; }

        public string IP { get; set; }

        public int Supervis { get; set; }

        public string Message { get; set; }

        public int ExceptCode { get; set; }

        public DateTime InsDateTime { get; set; }
    }
}
