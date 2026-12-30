namespace CurrencyConverterApp.Services
{
    public interface ICurrencyService
    {
        decimal Convert(decimal amount, string fromCurrency, string toCurrency);
    }
}
