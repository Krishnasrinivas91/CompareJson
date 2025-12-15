using CompareJson;
using CompareJson.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        //Console.WriteLine("Enter path for OLD JSON:");
        string oldPath = "Rule1.json";

        //Console.WriteLine("Enter path for NEW JSON:");
        string newPath = "Rule2.json";

        var oldRules = JsonConvert.DeserializeObject<RulesWrapper>(File.ReadAllText(oldPath)).rules;
        var newRules = JsonConvert.DeserializeObject<RulesWrapper>(File.ReadAllText(newPath)).rules;

        var results = ComparisonService.Compare(newRules, oldRules);

        string output = "ComparisonOutput.xlsx";
        ExcelExportService.Export(output, results);

        Console.WriteLine("Comparison Excel generated successfully!");
        Console.WriteLine("File saved at: " + Path.GetFullPath(output));
    }
}
