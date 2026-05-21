using System.Diagnostics;
using Allure.Net.Commons;
using DesktopCalculatorAutomation.Models;
using DesktopCalculatorAutomation.Utilities;
using FlaUI.Core;
using FlaUI.UIA3;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace DesktopCalculatorAutomation.Base
{
    public class BaseTest
    {
        // Application

        protected Application? App;

        // Automation

        protected UIA3Automation? Automation;

        // Test data config

        protected IConfiguration? TestDataConfig;

        // Test data

        protected CalculatorTestData?
            CalculatorTestData;

        // Before all tests

        [OneTimeSetUp]
        public void GlobalSetup()
        {
            try
            {
                // Initialize automation

                Automation =
                    new UIA3Automation();

                // Load test data config

                TestDataConfig =
                    new ConfigurationBuilder()
                    .AddJsonFile(
                        "TestData/calculatorTestData.json")
                    .Build();

                // Deserialize test data

                CalculatorTestData =
                    TestDataConfig
                    .Get<CalculatorTestData>();

                if (CalculatorTestData == null)
                {
                    throw new Exception(
                        "Calculator test data not loaded");
                }

                LoggerHelper.Log(
                    "Calculator framework initialized");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"GlobalSetup failed: {ex.Message}");

                throw;
            }
        }

        // Before every test

        [SetUp]
        public void Setup()
        {
            try
            {
                LoggerHelper.Log(
                    $"Starting Test: " +
                    $"{TestContext.CurrentContext.Test.Name}");

                AllureApi.Step(
                    $"Executing Test: " +
                    $"{TestContext.CurrentContext.Test.Name}");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"Setup failed: {ex.Message}");

                throw;
            }
        }

        // Kill calculator processes

        protected void KillCalculatorProcesses()
        {
            try
            {
                // Modern calculator

                var calculatorProcesses =
                    Process.GetProcessesByName(
                        "CalculatorApp");

                foreach (var process in
                    calculatorProcesses)
                {
                    process.Kill(true);
                }

                // Legacy calc

                var calcProcesses =
                    Process.GetProcessesByName(
                        "calc");

                foreach (var process in
                    calcProcesses)
                {
                    process.Kill(true);
                }

                LoggerHelper.Log(
                    "Existing calculator processes killed");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"KillCalculatorProcesses failed: {ex.Message}");
            }
        }

        // After every test

        [TearDown]
        public void TearDown()
        {
            try
            {
                // Close application

                App?.Kill();

                // Cleanup orphan calculator processes

                KillCalculatorProcesses();

                LoggerHelper.Log(
                    $"Completed Test: " +
                    $"{TestContext.CurrentContext.Test.Name}");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"TearDown failed: {ex.Message}");
            }
        }

        // After all tests

        [OneTimeTearDown]
        public void GlobalTearDown()
        {
            try
            {
                // Dispose automation

                Automation?.Dispose();

                LoggerHelper.Log(
                    "Calculator framework cleanup completed");
            }
            catch (Exception ex)
            {
                LoggerHelper.Log(
                    $"GlobalTearDown failed: {ex.Message}");
            }
        }
    }
}