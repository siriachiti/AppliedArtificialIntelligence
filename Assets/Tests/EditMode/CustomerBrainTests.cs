using NUnit.Framework;

namespace LanternHollow.Tests
{
    public class CustomerBrainTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void TenSecondsZeroMistakesProgressHalfWait_Patience110_ActionWait()
        {
            var decision = CustomerBrain.Decide(10f, 0, 0.5f, CustomerAction.Wait);
            Assert.AreEqual(110f, decision.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Wait, decision.Action);
        }

        [Test]
        public void TenSecondsTwoMistakesProgressHalfWait_Patience80_ActionImpatient()
        {
            var decision = CustomerBrain.Decide(10f, 2, 0.5f, CustomerAction.Wait);
            Assert.AreEqual(80f, decision.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Impatient, decision.Action);
        }

        [Test]
        public void ThirtySecondsSixMistakesProgressHalfWait_Patience0_ActionLeave()
        {
            var decision = CustomerBrain.Decide(30f, 6, 0.5f, CustomerAction.Wait);
            Assert.AreEqual(0f, decision.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Leave, decision.Action);
        }

        [Test]
        public void NinetyFiveSecondsZeroMistakesProgressHalfWait_Patience25_ActionImpatient()
        {
            var decision = CustomerBrain.Decide(95f, 0, 0.5f, CustomerAction.Wait);
            Assert.AreEqual(25f, decision.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Impatient, decision.Action);
        }

        [Test]
        public void OneHundredTwentyFiveSecondsZeroMistakesProgressHalfWait_PatienceClamped0_ActionLeave()
        {
            var decision = CustomerBrain.Decide(125f, 0, 0.5f, CustomerAction.Wait);
            Assert.AreEqual(0f, decision.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Leave, decision.Action);
        }

        [Test]
        public void TenSecondsZeroMistakesProgressOneWait_Patience110_ActionThank()
        {
            var decision = CustomerBrain.Decide(10f, 0, 1f, CustomerAction.Wait);
            Assert.AreEqual(110f, decision.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Thank, decision.Action);
        }

        [Test]
        public void CurrentLeaveProgressOne_StaysLeave()
        {
            var decision = CustomerBrain.Decide(10f, 0, 1f, CustomerAction.Leave);
            Assert.AreEqual(110f, decision.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Leave, decision.Action);
        }

        [Test]
        public void CurrentThankTwoHundredSeconds_StaysThank()
        {
            var decision = CustomerBrain.Decide(200f, 0, 0.5f, CustomerAction.Thank);
            Assert.AreEqual(0f, decision.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Thank, decision.Action);
        }

        [Test]
        public void OneHundredTwentySecondsProgressOneWait_Patience0_ActionThank()
        {
            var decision = CustomerBrain.Decide(120f, 0, 1f, CustomerAction.Wait);
            Assert.AreEqual(0f, decision.Patience, Tolerance);
            Assert.AreEqual(CustomerAction.Thank, decision.Action);
        }
    }
}
