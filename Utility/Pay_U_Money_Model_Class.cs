using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Utility
{
    public class Pay_U_Money_Model_Class
    {
        public string key { get; set; }                             //mandatory:yes
        public Int64 txnid { get; set; }                           //mandatory:yes
        public float Amount { get; set; }                           //mandatory:yes
        public string productinfo { get; set; }                     //mandatory:yes
        public string firstname { get; set; }                       //mandatory:yes
        public string emailid { get; set; }                         //mandatory:yes
        public Int64 phone { get; set; }                            //mandatory:yes
        public string Success_URL { get; set; }                     //mandatory:yes
        public string Failure_URL { get; set; }                     //mandatory:yes
        public string hash_string { get; set; }                     //mandatory:yes
        public string hash { get; set; }                            //mandatory:yes
        public string service_provider { get; set; }                //mandatory:yes
        public string lastname { get; set; }                        //mandatory:no
        public string address1 { get; set; }                        //mandatory:no
        public string address2 { get; set; }                        //mandatory:no
        public string city { get; set; }                            //mandatory:no
        public string state { get; set; }                           //mandatory:no
        public string country { get; set; }                         //mandatory:no
        public string zipcode { get; set; }                         //mandatory:no
        public string udf1 { get; set; }                            //mandatory:no
        public string udf2 { get; set; }                            //mandatory:no
        public string udf3 { get; set; }                            //mandatory:no
        public string udf4 { get; set; }                            //mandatory:no
        public string udf5 { get; set; }                            //mandatory:no
        public string enforce_paymethod { get; set; }               //mandatory:no
    }
}
