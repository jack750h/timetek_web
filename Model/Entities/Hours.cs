using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Hours
    {
        public DateTime Date { get; set; }
        public decimal RegHours { get; set; }
        public decimal OTHours { get; set; }
        public decimal SunHours { get; set; }
        public decimal BonHours { get; set; }
        public decimal DOTHours { get; set; }
        public decimal HolHours { get; set; }
        public decimal TotalHours { get; set; }
    }
}
