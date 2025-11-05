using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Utility
{
   public class Useraddinf
    {
        public long UserId { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string EmailId { get; set; }
        public string PassCode { get; set; }
        public decimal MobileNo { get; set; }
        public Nullable<decimal> AlternateContactNumber { get; set; }
        public int RegStatus { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public System.DateTime CreatedOn { get; set; }
        public System.DateTime UpDatedOn { get; set; }
        public Nullable<decimal> MyAccountBalance { get; set; }

        public int CountryId { get; set; }
        public int StateId { get; set; }
        public string City { get; set; }
        public string StreetAddress1 { get; set; }
        public string StreetAddress2 { get; set; }
        public string LandMark { get; set; }
        public string PinCode { get; set; }
     
        public string StateName { get; set; }
    
        public virtual Country Country { get; set; }
        public virtual State State { get; set; }
        public int UserAddressId { get; set; }
    }
}
