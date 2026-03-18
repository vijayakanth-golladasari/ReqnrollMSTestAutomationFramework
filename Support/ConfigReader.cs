using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace ReqnrollMSTestAutomationFramework.Support
{
    public static class ConfigReader
    {
        private static readonly IConfigurationRoot config;
        private static readonly string reportPathAppSettings = Path.Combine(AppDomain.CurrentDomain.BaseDirectory.Replace("bin\\Debug\\net8.0", ""));

        static ConfigReader() => config = new ConfigurationBuilder()
            .SetBasePath(reportPathAppSettings)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

        public static string Browser => config["TestSettings:Browser"];
        public static string YouTubeUrl => config["TestSettings:YouTubeUrl"];
        public static string PHPUrl => config["TestSettings:PHPUrl"];
        public static int DefaultTimeout => int.Parse(config["TestSettings:DefaultTimeout"]);
    }
}
