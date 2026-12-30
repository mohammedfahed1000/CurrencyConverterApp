using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class CurrencyManager : BaseRateService
    {
        private readonly List<Tuple<string, string>> _favorites;

        public CurrencyManager()
        {
            _favorites = new List<Tuple<string, string>>();
        }

        private class JsonRateDto
        {
            public string date { get; set; }
            public string @base { get; set; }
            public Dictionary<string, decimal> rates { get; set; }
        }

        public void LoadFromFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath)) return;

            string[] files = Directory.GetFiles(folderPath, "*.json");
            foreach (string file in files)
            {
                try
                {
                    LoadSingleFile(file);
                }
                catch
                {
                }
            }
        }

        public void LoadSingleFile(string filePath)
        {
            string jsonText = File.ReadAllText(filePath);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            JsonRateDto dto = serializer.Deserialize<JsonRateDto>(jsonText);

            if (dto == null || string.IsNullOrWhiteSpace(dto.date) || dto.rates == null)
                throw new Exception("بنية ملف JSON غير صالحة.");

            DateTime parsedDate;
            if (!DateTime.TryParseExact(dto.date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                throw new Exception("صيغة التاريخ في الملف غير صحيحة.");

            if (!dto.rates.ContainsKey("USD") || dto.rates["USD"] != 1.0m)
                throw new Exception("الملف يجب أن يحتوي على USD بسعر 1.");

            foreach (var item in dto.rates)
            {
                if (item.Value <= 0)
                    throw new Exception("جميع أسعار الصرف يجب أن تكون قيماً موجبة.");
            }

            DailyRate dailyRate = new DailyRate
            {
                Date = parsedDate.Date,
                BaseCurrency = dto.@base ?? "USD",
                Rates = new Dictionary<string, decimal>(dto.rates)
            };

            Archive[dailyRate.Date] = dailyRate;
        }

        public override decimal Convert(decimal amount, string fromCurrency, string toCurrency)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً.");

            DailyRate latest = GetLatestRate();
            if (latest == null)
                throw new InvalidOperationException("لا توجد بيانات أسعار متاحة.");

            if (!latest.Rates.ContainsKey(fromCurrency) || !latest.Rates.ContainsKey(toCurrency))
                throw new ArgumentException("العملة المختارة غير متوفرة.");

            decimal fromRate = latest.Rates[fromCurrency];
            decimal toRate = latest.Rates[toCurrency];

            return amount * (toRate / fromRate);
        }

        public IEnumerable<string> GetAvailableCurrencyCodes()
        {
            DailyRate latest = GetLatestRate();
            if (latest == null) return Enumerable.Empty<string>();
            return latest.Rates.Keys;
        }

        public List<Tuple<DateTime, decimal>> GetHistory(string currencyCode, int? days)
        {
            var result = new List<Tuple<DateTime, decimal>>();
            if (Archive.Count == 0 || string.IsNullOrEmpty(currencyCode)) return result;

            DateTime latestDate = Archive.Keys[Archive.Count - 1];
            DateTime? minDate = days.HasValue ? latestDate.AddDays(-(days.Value - 1)) : (DateTime?)null;

            foreach (var entry in Archive)
            {
                if (minDate.HasValue && entry.Key < minDate.Value)
                    continue;

                if (entry.Value.Rates.ContainsKey(currencyCode))
                {
                    result.Add(new Tuple<DateTime, decimal>(entry.Key, entry.Value.Rates[currencyCode]));
                }
            }

            return result;
        }

        public IReadOnlyList<Tuple<string, string>> GetFavorites()
        {
            return _favorites.AsReadOnly();
        }

        public bool AddFavorite(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrEmpty(fromCurrency) || string.IsNullOrEmpty(toCurrency))
                return false;

            foreach (var pair in _favorites)
            {
                if (pair.Item1 == fromCurrency && pair.Item2 == toCurrency)
                    return false;
            }

            _favorites.Add(new Tuple<string, string>(fromCurrency, toCurrency));
            return true;
        }

        public void RemoveFavorite(string fromCurrency, string toCurrency)
        {
            _favorites.RemoveAll(p => p.Item1 == fromCurrency && p.Item2 == toCurrency);
        }

        public void ClearSessionData()
        {
            _favorites.Clear();
        }
    }
}
