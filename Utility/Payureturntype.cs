using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Utility
{
   public  class Payureturntype
    {
        public int status { get; set; }

        public string responseCode { get; set; }

        public string message { get; set; }

        public int? errorCode { get; set; }
        public List<Result> result { get; set; }
    }
    public class Result
    {
        public string merchantTransactionId { get; set; }

        public Postback postBackParam { get; set; }
    }
    public class Postback
    {
        public string addedon { get; set; }
        public string additionalCharges { get; set; }

        public string amount { get; set; }
        public string status { get; set; }

        public string paymentId { get; set; }

        public string mihpayid { get; set; }
    }
}
