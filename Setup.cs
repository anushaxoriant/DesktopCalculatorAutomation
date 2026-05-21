using NUnit.Framework;
using Allure.Net.Commons;

namespace DesktopCalculatorAutomation
{
    [SetUpFixture]
    public class Setup
    {
        [OneTimeSetUp]
        public void GlobalSetup()
        {
            AllureLifecycle.Instance
                .CleanupResultDirectory();
        }
    }
}