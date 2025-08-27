using NLog;
using NLog.Config;
using NLog.Targets;
using NUnit.Framework;

namespace Task1.SourceCode.Tests
{
    [SetUpFixture]
    public sealed class NLogTestSetup
    {
        [OneTimeSetUp]
        public void ConfigureLogging()
        {
            var config = new LoggingConfiguration();

            var console = new ConsoleTarget("console")
            {
                Layout = "${longdate} | ${level:uppercase=true} | ${logger} | ${message}"
            };

            config.AddRule(LogLevel.Info, LogLevel.Fatal, console);

            LogManager.Configuration = config;
        }
    }
}