using Microsoft.VisualStudio.TestTools.UnitTesting;
using Smartsheet.Api;
using Smartsheet.Api.Models;

namespace mock_api_test_sdk_net80
{
    [TestClass]
    public class AutomationRuleAsyncTests
    {
        [TestMethod]
        public async Task ListAutomationRulesAsync()
        {
            SmartsheetClient smartsheet = HelperFunctions.SetupClient("List Automation Rules");
            PaginatedResult<AutomationRule> automationRules = await smartsheet.SheetResources.AutomationRuleResources.ListAutomationRulesAsync(324);

            Assert.IsNotNull(automationRules.TotalCount);
            Assert.AreEqual(2, (long)automationRules.TotalCount);
        }

        [TestMethod]
        public async Task GetAutomationRuleAsync()
        {
            SmartsheetClient smartsheet = HelperFunctions.SetupClient("Get Automation Rule");
            AutomationRule automationRule = await smartsheet.SheetResources.AutomationRuleResources.GetAutomationRuleAsync(324, 284);
            Assert.IsNotNull(automationRule.Id);
            Assert.AreEqual(284, (long)automationRule.Id);
        }

        [TestMethod]
        public async Task UpdateAutomationRuleAsync()
        {
            SmartsheetClient smartsheet = HelperFunctions.SetupClient("Update Automation Rule");
            AutomationAction autoRuleAction = new AutomationAction();
            Recipient recipient = new Recipient();
            recipient.Email = "jane@example.com";
            autoRuleAction.Recipients = new Recipient[] { recipient };
            autoRuleAction.Type = AutomationActionType.NOTIFICATION_ACTION;
            autoRuleAction.Frequency = AutomationActionFrequency.WEEKLY;
            AutomationRule autoRule = new AutomationRule();
            autoRule.Id = 284;
            autoRule.Action = autoRuleAction;
            AutomationRule automationRule = await smartsheet.SheetResources.AutomationRuleResources.UpdateAutomationRuleAsync(324, autoRule);
        }

        [TestMethod]
        public async Task DeleteAutomationRuleAsync()
        {
            SmartsheetClient smartsheet = HelperFunctions.SetupClient("Delete Automation Rule");
            await smartsheet.SheetResources.AutomationRuleResources.DeleteAutomationRuleAsync(324, 284);
        }
    }
}
