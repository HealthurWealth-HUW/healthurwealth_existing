using System.Collections.Generic;
using System.Web;

namespace Utility
{
    public class CustomResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public object Result { get; set; }
        public string CartSum { get; set; }
        public object ShippingAmount { get; set; }
        public object PageRedirect { get; set; }
        public object price { get; set; }
    }
    public class Fulldetails
    {
        public Details Details { get; set; }
    }
    public class Details
    {
        public List<Tbl_Margpayload> pro_N { get; set; }
    }

    public class NrmlMessage
    {
        public string message { get; set; }
        //public  string id { get; set; }
    }
    public class MediaMessage
    {
        public string pdf { get; set; }
        public  string caption { get; set; }
        //public  string id { get; set; }
    }
    public static class Utility
    {
        public static string SetSelectCountry = "Select";
        public static string SetSelectState = "Select";
        public static string SetSelectCity = "Select";
        public static string SetOtherCity = "other";
        public static string SetSelectGender = "--Select--";
        public static string SetSelectVisastatus = "--Select--";
        public static string SetSelectMaritalstatus = "--Select--";
        public static string SetSelectRelationship = "--Select--";
        public static string SetSelectEmployer = "Select";
        public static string ReqBDetails = "Please enter your account number";
        public static string ValBDetails = "Account Number must be in numerics";
        public static string ReqRouting = "Please enter routing number";
        public static string ValRouting = "Routing number must be in number";
        public static string ReqBName = "Please enter Bank Name";
        public static string ValBName = "Bank Name must be in characters";
        public static string ReqAName = "Please enter your Account Name";
        public static string ValAName = "Account Name must be in characters";
        public static string ReqAType = "Please select Account type";
        public static string ReqNEmailId = "Please enter your e-mail address";
        public static string ValNEmailId = "Please enter valid e-mail address";
        public static string ReqCEmailId = "Please enter confirm e-mail address";
        public static string MatchEmailId = "Your EmailIds does not match";
        public static string ReqPwd = "Please enter Password";
        public static string ValPwd = "Password must contain atleast 6 characters long and contain atleast one character and one number";
        public static string ReqNPwd = "Please enter new password";
        public static string ValNPwd = "New Password must contain atleast 6 characters long and contain atleast one character and one number";
        public static string ReqCPwd = " Passwords should not be empty";
        public static string MatchPwd = "Your Passwords does not Match";
        public static string ReqEmp = "Please Select Employer";
        public static string ReqClientName = "Please enter Client Name";
        public static string ValClientName = "Client Name must be in characters";
        public static string ReqSDate = "Please enter Start Date";
        public static string ValSDate = "Please enter Start date in MM/DD/YYYY format";
        public static string ReqEDate = "Please enter End Date";
        public static string ValEDate = "Please enter End date in MM/DD/YYYY format";
        public static string LessSeDate = "Start Date Should be less than End Date";
        public static string ReqCountry = "Please Select Country";
        public static string ReqState = "Please Select State";
        public static string ReqCity = "Please Select City";
        public static string ReqFName = "Please enter your first name";
        public static string ValFName = "Firstname must be in characters";
        public static string ReqMName = "Please enter your middle name";
        public static string ValMName = "Middlename must be in characters";
        public static string ReqLName = "Please enter your last name";
        public static string ValLName = "Lastname must be in characters";
        public static string ReqGender = "Please Select Gender";
        public static string ReqZip = "Please enter Zipcode";
        public static string ValZip = "Please Enter Valid ZipCode";
        public static string ReqMobileNo = "Please enter your Mobile Number";
        public static string ValMobileNo = "Please Enter Valid Mobile Number";
        public static string ReqWorkNo = "Please enter your Work Number";
        public static string ValWorkNo = "Please enter Valid Work Number";
        public static string ReqHomeNo = "Please enter your Home Number";
        public static string ValHomeNo = "Please enter Valid Home Number";
        public static string ReqLandNo = "Please enter LandNumber";
        public static string ValLandNo = "Please enter Valid Land Number";
        public static string ReqEmpName = "Please enter employer name";
        public static string ValEmpName = "Employee name must be in Characters";
        public static string ReqRefbyName = "Please enter Referrer name";
        public static string ValRefbyName = "Referrer name must be in Characters";
        public static string ReqReferralName = "Please enter your Referalname";
        public static string ValReferralName = "Referral name must be in Characters";
        public static string ReqDob = "Please enter DOB";
        public static string ValDob = "Please enter DOB in MM/DD/YYYY format";
        public static string ReqRelationship = "Please Select Relationship";
        public static string ReqSsn = "Please enter SSN number";
        public static string ValSsn = "Please Enter Valid SSN Number";
        public static string ReqVisaStatus = "Please Select VisaStatus";
        public static string ReqDoe = "Please enter date of entry";
        public static string ValDoe = "Please enter DOE in MM/DD/YYYY format";
        public static string ReqOccupation = "Please enter Occupation details";
        public static string ValOccupation = "Occupation must be in characters";
        public static string ReqStreetNo = "Please enter Street Number";
        public static string ValStreetNo = "Please enter a valid StreetNumber";
        public static string ReqAptNo = "Please enter Appartment Number";
        public static string ValAptNo = "Please enter a valid Appartment Number";
        public static string ReqMaritalStatus = "Plese select Marital status";
        public static string ReqDoc = "Please enter Form Name";
        public static string ReqExpence = "Please enter your ExpenceType";
        public static string ValExpence = "ExpenceType must be in Characters";
        public static string ReqMaritalType = "Please enter your MaritalType";
        public static string ValMaritalType = "MaritalType must be in  Characters";
        public static string ReqReferralTypes = "Please enter your ReferralType";
        public static string ValReferralTypes = "ReferralType must be in Characters";
        public static string ReqRelationshipType = "Please enter your RelationshipType";
        public static string ValRelationshipType = "RelationshipType must be in Characters";
        public static string ValVisaStatus = "Enter Valid Visa Status";
        public static string ReqStateName = "Please enter State Name";
        public static string ValStateName = "State Name must be in Characters";
        public static string ReqCityName = "Please enter your City Name";
        public static string ValCityName = "City Name must be in Characters";
        public static string ReqDurationOc = "Please enter your Durationofconsent";
        public static string ValDurationOc = "Please enter valid Numbers";
        public static string ReqSign = "Please enter TaxPayer signature";
        public static string ValSign = "Signature must be in Characters";
        public static string ValFilenumber = "Please enter valid Numbers";
        public static string Requsername = "Please enter recipient email address";
        public static string Valusername = "Please enter valid email address";
        public static string ReqSubject = "Please enter subject";
        public static string ReqMessage = "Please enter Message";
        public static string ReqAnyField = "Please enter atleast one field";
        public static string ReqEnterCity = "Please Enter City";

       
    }
}