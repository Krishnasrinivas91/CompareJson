using CompareJson.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompareJson
{
    public static class ApiService
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        public static async Task<List<Rule>> FetchRulesAsync(string apiUrl)
        {
            var json = await _httpClient.GetStringAsync(apiUrl);

            var wrapper = JsonConvert.DeserializeObject<RulesWrapper>(json);

            return wrapper?.rules ?? new List<Rule>();
        }
    }
}
