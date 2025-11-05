using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Utility
{
    public class Txn_CheckSum
    {
        public string checksum { get; set; }
        public string TxnId { get; set; }
        public string UserId { get; set; }
        public string merchantKey { get; set; }
        public string REQUEST_TYPE { get; set; }
        public string MID { get; set; }
        public string CHANNEL_ID { get; set; }
        public string INDUSTRY_TYPE_ID { get; set; }
        public string WEBSITE { get; set; }
        public string EMAIL { get; set; }
        public string MOBILE_NO { get; set; }
        public string TXN_AMOUNT { get; set; }
        public string CUST_ID { get; set; }
        public string ORDER_ID { get; set; }
        public string CALLBACK_URL { get; set; }
    }
}
