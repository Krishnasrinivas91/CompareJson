using CompareJson.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompareJson
{
    public static class ComparisonService
    {
        public static List<ComparisonResult> Compare(List<Rule> newRules, List<Rule> oldRules)
        {
            var results = new List<ComparisonResult>();

            // join by composite key
            var allKeys = newRules.Select(x => (x.contactType, x.fieldName))
                                  .Union(oldRules.Select(x => (x.contactType, x.fieldName)));

            foreach (var key in allKeys)
            {
                var newRule = newRules.FirstOrDefault(r => r.contactType == key.contactType && r.fieldName == key.fieldName);
                var oldRule = oldRules.FirstOrDefault(r => r.contactType == key.contactType && r.fieldName == key.fieldName);

                var result = new ComparisonResult
                {
                    ContactType = key.contactType,
                    FieldName = key.fieldName,

                    RegExNew = newRule?.regEx,
                    RegExOld = oldRule?.regEx,

                    RequiredNew = newRule?.required,
                    RequiredOld = oldRule?.required,

                    MaxLengthNew = newRule?.maxLength,
                    MaxLengthOld = oldRule?.maxLength,

                    ValidationNew = newRule?.validationType,
                    ValidationOld = oldRule?.validationType
                };

                var changedFields = new List<string>();

                if (oldRule == null && newRule != null)
                {
                    result.Status = "New";
                    changedFields.Add("regEx,required,maxLength,validationType");
                }
                else
                {
                    if (result.RegExNew != result.RegExOld)
                        changedFields.Add("Regex");

                    if (result.RequiredNew != result.RequiredOld)
                        changedFields.Add("Required");

                    if (result.MaxLengthNew != result.MaxLengthOld)
                        changedFields.Add("MaxLength");

                    if (result.ValidationNew != result.ValidationOld)
                        changedFields.Add("ValidationType");

                    if (changedFields.Count == 0)
                        result.Status = "Matched";
                    else
                        result.Status = "Modified";
                }

                result.StatusFields = string.Join(",", changedFields);
                results.Add(result);
            }

            return results;
        }
    }
}
