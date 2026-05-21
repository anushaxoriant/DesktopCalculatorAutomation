using Allure.NUnit;
using DesktopCalculatorAutomation.Base;
using DesktopCalculatorAutomation.Pages;
using DesktopCalculatorAutomation.Utilities;
using NUnit.Framework;

namespace DesktopCalculatorAutomation.Tests
{
    [TestFixture]
    [AllureNUnit]
    public class CalculatorWorkflowTests
        : BaseTest
    {
        // TC_001
        // Verify addition

        [Test]
        [TestCase("5", "7", "12")]
        [TestCase("123", "456", "579")]
        [TestCase("10.5", "20.3", "30.8")]
        [Category("P0")]
        [Order(1)]
        [Description("TC_001 - Verify Addition")]
        public void VerifyAddition(
            string firstNumber,
            string secondNumber,
            string expectedResult)
        {
            try
            {
                // BEFORE TEST

                // Kill existing calculator processes

                KillCalculatorProcesses();

                // Launch calculator

                App =
                    FlaUI.Core.Application.Launch(
                        "calc.exe");

                // Page

                var calculatorPage =
                    new CalculatorPage(
                        App,
                        Automation!);

                // Validate calculator

                Assert.That(
                    calculatorPage,
                    Is.Not.Null);

                // TEST EXECUTION

                calculatorPage.ClearCalculator();

                string result =
                    calculatorPage.PerformAddition(
                        firstNumber,
                        secondNumber);

                // AFTER TEST

                Assert.That(
                    result,
                    Is.EqualTo(
                        expectedResult));

                LoggerHelper.Log(
                    "Addition validation completed");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"VerifyAddition failed: {ex.Message}");

                throw;
            }
        }

        // TC_002
        // Verify multiplication

        [Test]
        [TestCase("5", "5", "25")]
        [TestCase("12", "10", "120")]
        [TestCase("12.5", "2", "25")]
        [Category("P1")]
        [Order(2)]
        [Description("TC_002 - Verify Multiplication")]
        public void VerifyMultiplication(
            string firstNumber,
            string secondNumber,
            string expectedResult)
        {
            try
            {
                // BEFORE TEST

                // Kill existing calculator processes

                KillCalculatorProcesses();

                // Launch calculator

                App =
                    FlaUI.Core.Application.Launch(
                        "calc.exe");

                // Page

                var calculatorPage =
                    new CalculatorPage(
                        App,
                        Automation!);

                // Validate calculator

                Assert.That(
                    calculatorPage,
                    Is.Not.Null);

                // TEST EXECUTION

                calculatorPage.ClearCalculator();

                string result =
                    calculatorPage.PerformMultiplication(
                        firstNumber,
                        secondNumber);

                // AFTER TEST

                Assert.That(
                    result,
                    Is.EqualTo(
                        expectedResult));

                LoggerHelper.Log(
                    "Multiplication validation completed");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"VerifyMultiplication failed: {ex.Message}");

                throw;
            }
        }
    }
}