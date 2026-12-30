using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public abstract class BaseRateService : ICurrencyService
    {
        // الأرشيف الزمني مرتب تلقائياً حسب التاريخ
        protected SortedList<DateTime, DailyRate> Archive { get; private set; }

        protected BaseRateService()
        {
            Archive = new SortedList<DateTime, DailyRate>();
        }

        public DailyRate GetLatestRate()
        {
            if (Archive.Count == 0) return null;
            return Archive.Values[Archive.Count - 1];
        }

        public IList<DateTime> GetAvailableDates()
        {
            return Archive.Keys;
        }

        public DailyRate GetRateByDate(DateTime date)
        {
            if (Archive.ContainsKey(date.Date))
                return Archive[date.Date];
            return null;
        }

        public abstract decimal Convert(decimal amount, string fromCurrency, string toCurrency);
    }
}
