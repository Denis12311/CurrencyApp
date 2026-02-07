using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace WeatherWPF.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private readonly string _apiKey;

        public CurrencyService()
        {
            _apiKey = App.Configuration["ApiKeys:CurrencyApi"];
        }

        //Get Rates
        public async Task<Dictionary<string, decimal>> GetRatesAsync(string baseCurrency = "USD")
        {
            string url = $"https://api.currencyapi.com/v3/latest?apikey={_apiKey}";
            var response = await _httpClient.GetStringAsync(url);

            var json = JsonSerializer.Deserialize<CurrencyApiResponse>(response);

            // Преобразуем JSON в словарь code → rate
            return json?.data
                       .ToDictionary(x => x.Key,
                                     x => (decimal)x.Value.value)
                       ?? new Dictionary<string, decimal>();
        }


        //Get Currencies
        public async Task<List<string>> GetCurrenciesAsync()
        {
            string url = $"https://api.currencyapi.com/v3/currencies?apikey={_apiKey}";
            var response = await _httpClient.GetStringAsync(url);

            var json = JsonSerializer.Deserialize<CurrenciesListResponse>(response);

            return json?.data.Keys.ToList() ?? new List<string>();



        }




        //Convert
        public decimal Convert(decimal amount, decimal rateFrom, decimal rateTo)
        {
            return amount / rateFrom * rateTo;
        }



    }



    public class CurrencyApiResponse
    {
        public Dictionary<string, RateInfo> data { get; set; }
    }


    public class RateInfo
    {
        public string code { get; set; }
        public decimal value { get; set; }
    }

    public class CurrenciesListResponse
    {
        public Dictionary<string, CurrencyInfo> data { get; set; }
    }


    public class CurrencyInfo
    {
        public string code { get; set; }
        public string name { get; set; }
    }



    public class ExchangeApiResponse
    {
        public bool Success { get; set; }
        public string Source { get; set; }
        public Dictionary<string, decimal> Quotes { get; set; }
    }
}


    

