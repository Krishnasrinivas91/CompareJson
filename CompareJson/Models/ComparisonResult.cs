using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompareJson.Models
{
    public class ComparisonResult
    {
        public string ContactType { get; set; }
        public string FieldName { get; set; }

        public string RegExNew { get; set; }
        public string RegExOld { get; set; }

        public bool? RequiredNew { get; set; }
        public bool? RequiredOld { get; set; }

        public int? MaxLengthNew { get; set; }
        public int? MaxLengthOld { get; set; }

        public string ValidationNew { get; set; }
        public string ValidationOld { get; set; }

        public string Status { get; set; }
        public string StatusFields { get; set; }
    }

}
