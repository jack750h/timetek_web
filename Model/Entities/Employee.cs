using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Model
{
    public class Employee
    {
        #region Personal Information

        [Display(Name = "Emp. #")]
        public int? EmployeeID { get; set; } // EmplNo in db

        [Display(Name = "First Name")]
        [Required(ErrorMessage = "First name is required.")]
        [MaxLength(50, ErrorMessage = "First name must be less than 50 characters.")]
        public string FirstName { get; set; } // First_Name in db

        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "Last name is required.")]
        [MaxLength(50, ErrorMessage = "Last name must be less than 50 characters.")]
        public string LastName { get; set; } // Last_Name in db

        private string _fullName;

        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                return _fullName?.Replace(",", ", ");
            }
            set
            {
                _fullName = value;
            }
        } // Name in db

        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Display(Name = "Email Address")]
        [DataType(DataType.EmailAddress)]
        public string EmailAddress { get; set; } // EMail in db

        [Display(Name = "Phone #")]
        [RegularExpression("^\\(\\d{3}\\) \\d{3}-\\d{4}$", ErrorMessage = "Phone number is invalid or incomplete.")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Payroll Filter")]
        public int? PayrollFilter { get; set; } // PayRollFilter in db

        #endregion

        public string Status { get; set; }

        [DisplayFormat(NullDisplayText = "N/A")]
        public int? Facility { get; set; } // HIDCardLocation in db
        
        [Display(Name = "Card #")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public int? CardNumber { get; set; } // Card in db, UNIQUE

        [Display(Name = "Payroll")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public string PayrollNumber { get; set; } // PayRoll in db

        [Display(Name = "Location")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public int? LocationID { get; set; }

        [Display(Name = "Shift")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public int? Shift { get; set; }

        [DisplayFormat(NullDisplayText = "N/A")]
        public string Category { get; set; }

        [Display(Name = "Job")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public int? JobID { get; set; } // Reg_Dept in db

        [Display(Name = "Supervisor")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public int? SupervisorID { get; set; } // Supervisor in db

        #region Rates

        [Display(Name = "Regular Rate")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public decimal? RegularRate { get; set; }

        [Display(Name = "Overtime Rate")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public decimal? OvertimeRate { get; set; }

        [Display(Name = "Sunday Rate")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public decimal? SundayRate { get; set; }

        [Display(Name = "Bonus Rate")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public decimal? BonusRate { get; set; }

        [Display(Name = "Double Overtime Rate")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public decimal? DblOvertimeRate { get; set; }

        [Display(Name = "Holiday Rate")]
        [DisplayFormat(NullDisplayText = "N/A")]
        public decimal? HolidayRate { get; set; }

        #endregion

        #region Codes

        [Display(Name = "Regular Code")]
        public string RegularCode { get; set; }

        [Display(Name = "Overtime Code")]
        public string OvertimeCode { get; set; }

        [Display(Name = "Sunday Code")]
        public string SundayCode { get; set; }

        [Display(Name = "Bonus Code")]
        public string BonusCode { get; set; }

        [Display(Name = "Double Overtime Code")]
        public string DblOvertimeCode { get; set; }

        [Display(Name = "Holiday Code")]
        public string HolidayCode { get; set; }

        #endregion

        [Display(Name = "Enabled?")]
        [UIHint("Enabled")]
        public bool Enabled { get; set; }

        [Display(Name = "Last Scan Date / Time")]
        public string LastScanDateTime { get; set; }

        [Display(Name = "Access Group #")]
        public int? AccessGroupNumber { get; set; }

        [Display(Name = "Upload Logo")]
        public HttpPostedFileBase LogoUpload { get; set; }

        public string LogoURL { get; set; } // EmplLogo in db

        [Display(Name = "Calculate Hours?")]
        public bool CalcHours { get; set; }

        [Display(Name = "Use IN/OUT?")]
        public bool UseInOut { get; set; }

        #region Stores

        public decimal? StoresBalance { get; set; } // Stores_Balance in db

        [Display(Name = "Uses Card Login?")]
        public bool StoresCardLogin { get; set; }

        [Display(Name = "No Cost PPE?")]
        public bool NoCostPPE { get; set; }

        [Display(Name = "Employee PIN")]
        public int? EmployeePin { get; set; }

        #endregion

        #region No Entry

        public int? WorkDay { get; set; }
        public int? LastInDate { get; set; }
        public int? LastInTime { get; set; }
        public int? LastInDept { get; set; }
        public int? LastOutDate { get; set; }
        public int? LastOutTime { get; set; }
        public int? LastOutDept { get; set; }

        #endregion
    }
}
