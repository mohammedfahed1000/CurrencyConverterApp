using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public class DailyRate
    {
        public DateTime Date { get; set; }
        public string BaseCurrency { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }

        public DailyRate()
        {
            Rates = new Dictionary<string, decimal>();
        }
    }
}


