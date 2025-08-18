using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Shift
    {
        [Display(Name = "Shift #")]
        public int ShiftNo { get; set; }

        [Display(Name = "Shift Name")]
        [Required(ErrorMessage = "A shift name is required.")]
        public string Name { get; set; }

        [Display(Name = "Ignore Scans Before Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? No_In_Before { get; set; }

        [Display(Name = "Ignore Scans After Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? No_Out_After { get; set; }

        [Display(Name = "Paid Hours Start Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Rnd_DayIn_To { get; set; }

        [Display(Name = "Paid Hours End Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Rnd_DayOut_To { get; set; }

        [Display(Name = "Round Rule")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Rnd_DayIn_Rule { get; set; }

        [Display(Name = "Round Rule")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Rnd_DayOut_Rule { get; set; }

        [Display(Name = "Scan Out Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Out_To_Lunch { get; set; }

        [Display(Name = "Scan In Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? In_From_Lunch { get; set; }

        [Display(Name = "Scan Out Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Out_To_Supper { get; set; }

        [Display(Name = "Scan In Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? In_From_Supper { get; set; }

        [Display(Name = "Lunch Start Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Lunch_Start { get; set; }

        [Display(Name = "Lunch End Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Lunch_End { get; set; }

        [Display(Name = "Supper Start Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Supper_Start { get; set; }

        [Display(Name = "Supper End Time")]
        [Range(0, 240000, ErrorMessage = "Time must be between 0 and 240000 (24 hours).")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Supper_End { get; set; }

        [Display(Name = "Round Rule")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Rnd_LunchOut_Rule { get; set; }

        [Display(Name = "Round Rule")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Rnd_LunchIn_Rule { get; set; }

        [Display(Name = "Round Rule")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Rnd_BreakOut_Rule { get; set; }

        [Display(Name = "Round Rule")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Rnd_BreakIn_Rule { get; set; }

        [Display(Name = "Paid Overtime After (in Hours)")]
        [Range(0, int.MaxValue, ErrorMessage = "Time cannot be negative.")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? OT_After { get; set; }

        [Display(Name = "Scan OUT at End of Payweek")]
        [DisplayFormat(NullDisplayText = "-")]
        public string ENDWEEK_OUT { get; set; }

        [Display(Name = "Scan OUT at Midnight")]
        [DisplayFormat(NullDisplayText = "-")]
        public string ENDDAY_OUT { get; set; }

        [Display(Name = "Sunday Bonus")]
        [DisplayFormat(NullDisplayText = "-")]
        public string Pay_Sunday_Bonus { get; set; }

        [Display(Name = "OT Outside Shift")]
        [DisplayFormat(NullDisplayText = "-")]
        public bool? OT_OUTSIDE_SHIFT_START { get; set; }

        [Display(Name = "OT Outside Shift")]
        [DisplayFormat(NullDisplayText = "-")]
        public bool? OT_OUTSIDE_SHIFT_END { get; set; }

        [Display(Name = "OT Inside Lunch")]
        [DisplayFormat(NullDisplayText = "-")]
        public bool? OT_INSIDE_LUNCH_END { get; set; }

        [Display(Name = "OT Inside Lunch")]
        [DisplayFormat(NullDisplayText = "-")]
        public bool? OT_INSIDE_LUNCH_START { get; set; }

        [Display(Name = "Deduct Lunch After (in Hours)")]
        [Range(0, int.MaxValue, ErrorMessage = "Time cannot be negative.")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? Lunch_After { get; set; }

        [Display(Name = "Close Day if OUT for (in Hours)")]
        [Range(0, int.MaxValue, ErrorMessage = "Time cannot be negative.")]
        [DisplayFormat(NullDisplayText = "-")]
        public int? DAYOUT_AFTER { get; set; }

        [Display(Name = "Rate Formula")]
        [DisplayFormat(NullDisplayText = "-")]
        public string Rate_Formula { get; set; }

        [Display(Name = "Premium")]
        [DisplayFormat(NullDisplayText = "-")]
        public string Premium { get; set; }
    }
}
