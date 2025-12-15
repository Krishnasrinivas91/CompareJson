using CompareJson;
using CompareJson.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("Enter OLD Rules API URL:");
        string oldApiUrl = Console.ReadLine();

        Console.WriteLine("Enter NEW Rules API URL:");
        string newApiUrl = Console.ReadLine();

        Console.WriteLine("Fetching OLD rules...");
        var oldRules = await ApiService.FetchRulesAsync(oldApiUrl);

        Console.WriteLine("Fetching NEW rules...");
        var newRules = await ApiService.FetchRulesAsync(newApiUrl);

        Console.WriteLine("Comparing rules...");        
        var results = ComparisonService.Compare(newRules, oldRules);

        string output = $"ComparisonOutput-{DateTime.Today.ToString("MMddyyyy")}.xlsx";
        ExcelExportService.Export(output, results);

        Console.WriteLine("Comparison Excel generated successfully!");
        Console.WriteLine("File saved at: " + Path.GetFullPath(output));
    }
}
