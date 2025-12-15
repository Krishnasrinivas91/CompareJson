using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompareJson.Models
{
    public class Rule
    {
        public string contactType { get; set; }
        public string fieldName { get; set; }
        public string regEx { get; set; }
        public bool? required { get; set; }
        public int? maxLength { get; set; }
        public string validationType { get; set; }
    }

    public class RulesWrapper
    {
        public List<Rule> rules { get; set; }
    }
}
