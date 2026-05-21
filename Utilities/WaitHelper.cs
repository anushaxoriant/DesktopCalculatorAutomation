using System;
using System.Threading;
using FlaUI.Core.AutomationElements;

namespace DesktopCalculatorAutomation.Utilities
{
    public static class WaitHelper
    {
        // Generic wait

        public static void WaitUntil(
            Func<bool> condition,
            int timeoutInSeconds = 10,
            string errorMessage =
                "Condition not met")
        {
            var startTime =
                DateTime.Now;

            while (
                DateTime.Now - startTime <
                TimeSpan.FromSeconds(
                    timeoutInSeconds))
            {
                if (condition())
                {
                    return;
                }

                // Polling interval

                Thread.Sleep(100);
            }

            throw new Exception(
                errorMessage);
        }

        // Wait for element

        public static void WaitForElement(
            AutomationElement element,
            int timeoutInSeconds = 10)
        {
            WaitUntil(
                () =>
                    element != null &&
                    element.IsEnabled,
                timeoutInSeconds,
                "Element not enabled");
        }
    }
}