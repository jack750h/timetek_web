using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ScanQueue
    {
        [Display(Name = "Pay Week Number")]
        public int PayWeekNo { get; set; }

        [Display(Name = "Card Number")]
        public int CardNo { get; set; }

        [Display(Name = "Employee Number")]
        public int EmplNo { get; set; }

        [Display(Name = "Employee Name")]
        public string EmplName { get; set; }

        [Display(Name = "Clock Number")]
        public int ClockNo { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Scan Time")]
        public int ScaniTime { get; set; }

        [Display(Name = "Scan Date")]
        public int ScanDate { get; set; }

        [Display(Name = "Job Number")]
        public int JobNo { get; set; }

        [Display(Name = "Is Active?")]
        public string IsActive { get; set; }

        [Display(Name = "Source")]
        public int Source { get; set; }

        [Display(Name = "Insert Date/Time")]
        public string InsDateTime { get; set; }

        [Display(Name = "State")]
        public int State { get; set; }

        [Display(Name = "Work Day")]
        public int WorkDay { get; set; }
    }
}
