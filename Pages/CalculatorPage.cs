using DesktopCalculatorAutomation.Utilities;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.UIA3;

namespace DesktopCalculatorAutomation.Pages
{
    public class CalculatorPage
    {
        // Window

        private readonly Window _window;

        // Constructor

        public CalculatorPage(
            Application app,
            UIA3Automation automation)
        {
            try
            {
                WaitHelper.WaitUntil(
                    () =>
                        automation.GetDesktop()
                        .FindFirstDescendant(
                            cf => cf.ByName(
                                "Calculator"))
                        != null,
                    10,
                    "Calculator window not found");

                _window =
                    automation.GetDesktop()
                    .FindFirstDescendant(
                        cf => cf.ByName(
                            "Calculator"))

                    ?.AsWindow()

                    ?? throw new Exception(
                        "Calculator window not found");

                _window.Focus();

                LoggerHelper.Log(
                    "Calculator attached successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"CalculatorPage initialization failed: {ex.Message}");

                throw;
            }
        }

        // Get button

        private Button GetButton(
            string automationId,
            string name)
        {
            try
            {
                var button =
                    _window.FindFirstDescendant(
                        cf => cf.ByAutomationId(
                            automationId))

                    ?.AsButton()

                    ?? _window.FindFirstDescendant(
                        cf => cf.ByName(
                            name))

                    ?.AsButton()

                    ?? _window.FindFirstDescendant(
                        cf => cf.ByControlType(
                            FlaUI.Core.Definitions.ControlType.Button))

                    ?.AsButton();

                if (button == null)
                {
                    throw new Exception(
                        $"Button not found: {automationId}");
                }

                return button;
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"GetButton failed: {ex.Message}");

                throw;
            }
        }

        // Click button

        private void ClickButton(
            string automationId,
            string name)
        {
            try
            {
                var button =
                    GetButton(
                        automationId,
                        name);

                WaitHelper.WaitForElement(
                    button);

                // Invoke preferred

                if (button.Patterns.Invoke.IsSupported)
                {
                    LoggerHelper.Log(
                        "Using InvokePattern");

                    button.Patterns
                        .Invoke.Pattern
                        .Invoke();
                }
                else
                {
                    LoggerHelper.Log(
                        "Using mouse fallback");

                    var clickablePoint =
                        button.GetClickablePoint();

                    Mouse.Click(
                        clickablePoint);
                }

                Task.Delay(500)
                    .Wait();

                LoggerHelper.Log(
                    $"Clicked button: {automationId}");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"ClickButton failed: {ex.Message}");

                throw;
            }
        }

        // Get result text

        public string GetResultText()
        {
            try
            {
                var result =
                    _window.FindFirstDescendant(
                        cf => cf.ByAutomationId(
                            "CalculatorResults"))

                    ?.AsTextBox()

                    ?? _window.FindFirstDescendant(
                        cf => cf.ByName(
                            "Display is 0"))

                    ?.AsTextBox()

                    ?? throw new Exception(
                        "Result element not found");

                string resultText =
                    result.Name
                    .Replace(
                        "Display is",
                        "")
                    .Trim();

                LoggerHelper.Log(
                    $"Calculator Result: {resultText}");

                return resultText;
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"GetResultText failed: {ex.Message}");

                throw;
            }
        }

        // Clear calculator

        public void ClearCalculator()
        {
            try
            {
                ClickButton(
                    "clearButton",
                    "Clear");

                WaitHelper.WaitUntil(
                    () =>
                        GetResultText() == "0",
                    5,
                    "Calculator not cleared");

                LoggerHelper.Log(
                    "Calculator cleared");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"ClearCalculator failed: {ex.Message}");

                throw;
            }
        }

        // Enter number

        public void EnterNumber(
            string number)
        {
            try
            {
                foreach (char digit in number.Trim())
                {
                    if (digit == '.')
                    {
                        ClickButton(
                            "decimalSeparatorButton",
                            "Decimal separator");
                    }
                    else
                    {
                        ClickButton(
                            $"num{digit}Button",
                            digit.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"EnterNumber failed: {ex.Message}");

                throw;
            }
        }

        // Perform addition

        public string PerformAddition(
            string firstNumber,
            string secondNumber)
        {
            try
            {
                LoggerHelper.Log(
                    $"Addition: {firstNumber} + {secondNumber}");

                EnterNumber(
                    firstNumber);

                ClickButton(
                    "plusButton",
                    "Plus");

                EnterNumber(
                    secondNumber);

                ClickButton(
                    "equalButton",
                    "Equals");

                return GetResultText();
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"PerformAddition failed: {ex.Message}");

                throw;
            }
        }

        // Perform multiplication

        public string PerformMultiplication(
            string firstNumber,
            string secondNumber)
        {
            try
            {
                LoggerHelper.Log(
                    $"Multiplication: {firstNumber} x {secondNumber}");

                EnterNumber(
                    firstNumber);

                ClickButton(
                    "multiplyButton",
                    "Multiply by");

                EnterNumber(
                    secondNumber);

                ClickButton(
                    "equalButton",
                    "Equals");

                return GetResultText();
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"PerformMultiplication failed: {ex.Message}");

                throw;
            }
        }

        // Close calculator

        public void CloseCalculator()
        {
            try
            {
                _window.Close();

                LoggerHelper.Log(
                    "Calculator closed");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"CloseCalculator failed: {ex.Message}");
            }
        }
    }
}