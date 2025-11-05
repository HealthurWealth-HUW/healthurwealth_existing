using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Utility
{
   public class Delhiveryresponse
    {
        public decimal charge_ROV { get; set; }
        public decimal charge_RTO { get; set; }
        public decimal charge_MPS { get; set; }
        public decimal charge_pickup { get; set; }
        public tax_datas tax_Data { get; set; }
        public decimal charge_AWB { get; set; }
        public string zone { get; set; }
        public decimal charge_DTO { get; set; }
        public decimal charge_COD { get; set; }
        public decimal charge_POD { get; set; }
        public decimal charge_CCOD { get; set; }
        public decimal gross_amount { get; set; }
        public string wt_rule_id { get; set; }
        public decimal charge_DL { get; set; }
        public decimal total_amount { get; set; }
        public decimal charge_FOD { get; set; }
        public decimal charge_WOD { get; set; }
        public decimal charge_INS { get; set; }
        public decimal charge_FS { get; set; }
        public decimal charge_CNC { get; set; }
        public decimal charge_FOV { get; set; }
        public decimal charged_weight { get; set; }
    }
}
