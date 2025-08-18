using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Bonus
    {
        public int Start_Date { get; set; }

        public int EmplNo { get; set; }

        public int Product { get; set; }

        public int? BonusType { get; set; }

        public string ProdName { get; set; }

        public decimal? ProdTarget { get; set; }

        public decimal? ProdRate { get; set; }

        public decimal? ProdConv { get; set; }

        public int? Total_Lbs { get; set; }

        public int? Sum_Units { get; set; }

        public decimal? AvgWgtPerUnit { get; set; }

        public decimal? Hrs_Worked { get; set; }

        public decimal? Empl_Units { get; set; }

        public decimal? EmplRate { get; set; }

        public decimal? BonusWgt { get; set; }

        public decimal? BonusAmount { get; set; }

        public decimal? TargetPay { get; set; }

        public decimal? BonusPay { get; set; }

        public DateTime? InsertedAt { get; set; }

        public DateTime? ModifiedAt { get; set; }

        public bool? DoRefresh { get; set; }
    }
}
