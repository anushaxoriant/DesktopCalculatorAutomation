using System.Collections.Generic;

namespace DesktopCalculatorAutomation.Models
{
    public class CalculatorTestData
    {
        public List<CalculatorScenario>
            AdditionScenarios { get; set; }
                = new();

        public List<CalculatorScenario>
            MultiplicationScenarios { get; set; }
                = new();
    }
}