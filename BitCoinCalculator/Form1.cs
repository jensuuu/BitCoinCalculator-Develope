using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace BitCoinCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // CoinGecko requires TLS 1.2 (matters on older .NET Framework versions)
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // igaks juhuks peidame tulemuse, et see ei oleks tühi
            result2.Visible = false;
            result.Visible = false;
            resetBtn.Visible = false;
        }

        // ---------------- Bitcoin ----------------

       

        public static BitCoinRates GetRates()
        {
            const string url =
                "https://api.coingecko.com/api/v3/simple/price?ids=bitcoin&vs_currencies=usd,eur,rub";

            var data = new JavaScriptSerializer().Deserialize<CoinGeckoBitcoinResponse>(Download(url));

            // Map into the old shape
            return new BitCoinRates
            {
                cpi = new cpi
                {
                    USD = new USD { code = "USD", rate_float = data.Bitcoin.Usd },
                    EUR = new EUR { code = "EUR", rate_float = data.Bitcoin.Eur },
                    RUB = new RUB { code = "RUB", rate_float = data.Bitcoin.Rub }
                }
            };
        }

        // ---------------- Dogecoin & Bitcoin ----------------


        private void currency2_Click(object sender, EventArgs e)
        {
            if (currency2.SelectedItem == null)
            {
                MessageBox.Show("Vali valuuta!", "Hoiatus", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryParseAmount(amountOfDoge.Text, out float amount) && !TryParseAmount(amountOfBtc.Text, out float amount2))
            {
                MessageBox.Show("Sisesta summad!", "Hoiatus", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                BitCoinRates BTCrates = GetRates();
                DogeCoinRates dogeRates = GetDoge();
                float dogeRate;
                float BTCrate;
                string BTCcode;
                string dogeCode;

                switch (currency2.SelectedItem.ToString())
                {
                    case "EUR":
                        BTCrate = BTCrates.cpi.EUR.rate_float;
                        BTCcode = BTCrates.cpi.EUR.code;
                        dogeRate = dogeRates.dpi.EUR.rate_float;
                        dogeCode = dogeRates.dpi.EUR.code;
                        break;
                    case "USD":
                        BTCcode = BTCrates.cpi.USD.code;
                        BTCrate = BTCrates.cpi.USD.rate_float;
                        dogeRate = dogeRates.dpi.USD.rate_float;
                        dogeCode = dogeRates.dpi.USD.code;
                        break;
                    case "RUB":
                        BTCcode = BTCrates.cpi.RUB.code;
                        BTCrate = BTCrates.cpi.RUB.rate_float;
                        dogeRate = dogeRates.dpi.RUB.rate_float;
                        dogeCode = dogeRates.dpi.RUB.code;
                        break;
                    default:
                        return;
                }
                ResultsHeader1.Visible = true;
                ResultsHeader2.Visible = true;
                result.Visible = true;
                result.Text = $"{(amount * BTCrate):N1} {BTCcode}";
                result2.Visible = true;
                result2.Text = $"{(amount * dogeRate):N2} {dogeCode}";

                resetBtn.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not get rates: " + ex.Message);
            }


        }

        public static DogeCoinRates GetDoge()
        {
            const string url =
                "https://api.coingecko.com/api/v3/simple/price?ids=dogecoin&vs_currencies=usd,eur,rub";

            var data = new JavaScriptSerializer().Deserialize<CoinGeckoDogeResponse>(Download(url));

            return new DogeCoinRates
            {
                dpi = new dpi
                {
                    USD = new USD { code = "USD", rate_float = data.Dogecoin.Usd },
                    EUR = new EUR { code = "EUR", rate_float = data.Dogecoin.Eur },
                    RUB = new RUB { code = "RUB", rate_float = data.Dogecoin.Rub }
                }
            };
        }

        // ---------------- Helpers ----------------

        private static string Download(string url)
        {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.UserAgent = "ANONYMOUS";
            request.Timeout = 20000;

            using (var webResponse = request.GetResponse())
            using (var webStream = webResponse.GetResponseStream())
            using (var reader = new StreamReader(webStream))
            {
                return reader.ReadToEnd();
            }
        }

        private static bool TryParseAmount(string text, out float amount)
        {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out amount)
                   && amount >= 0;
        }

        // ---------------- Designer-wired empty handlers (kept so the Designer doesn't break) ----------------

        private void tulemus_TextChanged(object sender, EventArgs e) { }
        private void result1_TextChanged(object sender, EventArgs e) { }
        private void amountOfDoge_TextChanged(object sender, EventArgs e) { }
        private void result2_Click(object sender, EventArgs e) { }
        private void currencyMenu_SelectedIndexChanged(object sender, EventArgs e) { }

        private void amountOfDoge_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            // asjade puhastus
            result2.Visible = false;
            result.Visible = false;
            ResultsHeader1.Visible = false;
            ResultsHeader2.Visible = false;
            resetBtn.Visible = false;

            amountOfDoge.Text = "";
            amountOfBtc.Text = "";

            
            currency2.SelectedItem = null;

            

             
                    

        }
    }
}
