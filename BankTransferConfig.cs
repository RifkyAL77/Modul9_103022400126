using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Modul9_103022400126
{
    public class transferConfig
    {
        public int threshold { get; set; }
        public int low_fee { get; set; }
        public int high_fee { get; set; }
        public transferConfig(int threshold, int low_fee, int high_fee)
        {
            this.threshold = threshold;
            this.low_fee = low_fee;
            this.high_fee = high_fee;
        }
    }

    public class confirmationConfig
    {
        public string en { get; set; }
        public string id { get; set; }
        public confirmationConfig(string en, string id)
        {
            this.en = en;
            this.id = id;
        }
    }

    public class config
    {
        public string lang { get; set; }

        public transferConfig transferConfig { get; set; }
        public List<string> methods { get; set; }
        public confirmationConfig confirmationConfig { get; set; }

        public config(string lang, transferConfig transferConfig,
            List<string> methods, confirmationConfig confirmationConfig)
        {
            this.lang = lang;
            this.transferConfig = transferConfig;
            this.methods = methods;
            this.confirmationConfig = confirmationConfig;

        }
    }
        public class BankTransferConfig
        {
            public config conf;
            private const string filepath = "D:\\Modul9_103022400126\\bank_transfer_config.json";

        public BankTransferConfig()
        {
            try
            {
                string jsonString = File.ReadAllText(filepath);
                conf = JsonSerializer.Deserialize<config>(jsonString);
            }
            catch 
            {
                conf = new config ("en", new transferConfig(25000000, 6500, 15000),
                    new List<string> {"RTO (real-time)", "SKN" ,"RTGS" ,"BI FAST"},
                    new confirmationConfig("yes", "ya"));
                JsonSerializerOptions options = new JsonSerializerOptions()
                {
                    WriteIndented = true
                };
                string jsonString = JsonSerializer.Serialize(conf, options);
                File.WriteAllText(filepath, jsonString);
            }
        }
        }
    }
