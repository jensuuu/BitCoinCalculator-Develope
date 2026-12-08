namespace BitCoinCalculator
{
    // ----- Bitcoin: your app's shape -----
    public class BitCoinRates
    {
        public cpi cpi { get; set; }
    }

    public class cpi
    {
        public EUR EUR { get; set; }
        public USD USD { get; set; }
        public RUB RUB { get; set; }
    }

    public class EUR
    {
        public string code { get; set; }
        public float rate_float { get; set; }
    }

    public class USD
    {
        public string code { get; set; }
        public float rate_float { get; set; }
    }

    public class RUB
    {
        public string code { get; set; }
        public float rate_float { get; set; }
    }

    // ----- Dogecoin: your app's shape -----
    public class DogeCoinRates
    {
        public dpi dpi { get; set; }
    }

    public class dpi
    {
        public EUR EUR { get; set; }
        public USD USD { get; set; }
        public RUB RUB { get; set; }
    }

  



    // ----- CoinGecko responses -----
    // {"bitcoin":{"usd":..,"eur":..,"rub":..}}
    public class CoinGeckoBitcoinResponse
    {
        public CoinGeckoPrices Bitcoin { get; set; }
    }

    // {"dogecoin":{"usd":..,"eur":..,"rub":..}}
    public class CoinGeckoDogeResponse
    {
        public CoinGeckoPrices Dogecoin { get; set; }
    }

    public class CoinGeckoPrices
    {
        public float Usd { get; set; }

        public float Eur { get; set; }

        public float Rub { get; set; }
    }
}
