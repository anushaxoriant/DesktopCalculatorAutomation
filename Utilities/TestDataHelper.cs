using System.IO;
using System.Text.Json;
using DesktopCalculatorAutomation.Models;

namespace DesktopCalculatorAutomation.Utilities
{
    public static class TestDataHelper
    {
        // Load calculator data

        public static CalculatorTestData
            LoadCalculatorData()
        {
            try
            {
                string json =
                    File.ReadAllText(
                        "TestData/calculatorTestData.json");

                var data =
                    JsonSerializer.Deserialize
                        <CalculatorTestData>(
                            json);

                if (data == null)
                {
                    throw new Exception(
                        "Calculator test data deserialization failed");
                }

                LoggerHelper.Log(
                    "Calculator test data loaded");

                return data;
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"LoadCalculatorData failed: {ex.Message}");

                throw;
            }
        }
    }
}