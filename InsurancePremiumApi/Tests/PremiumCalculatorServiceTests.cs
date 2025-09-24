using InsurancePremiumApi.Models;
using InsurancePremiumApi.Services;
using Xunit;

namespace InsurancePremiumApi.Tests
{
    public class PremiumCalculatorServiceTests
    {
        private readonly PremiumCalculatorService _service = new PremiumCalculatorService();

        [Theory]
        [InlineData(45, false, "Standard", 500, 500)]
        [InlineData(61, false, "Standard", 500, 600)]
        [InlineData(30, true, "Standard", 500, 700)]
        [InlineData(45, false, "Premium", 500, 450)]
        [InlineData(62, true, "Premium", 700, 1000)]
        public void CalculatePremium_Correctness(int age, bool hasPreExisting, string policyType, decimal basePremium, decimal expected)
        {
            var policy = new CustomerPolicy
            {
                Age = age,
                HasPreExistingConditions = hasPreExisting,
                PolicyType = policyType,
                BasePremium = basePremium
            };

            var premium = _service.CalculatePremium(policy);
            Assert.Equal(expected, premium);
        }

        [Fact]
        public void GetHighRiskPolicyIndices_CorrectDetection()
        {
            var premiums = new List<decimal> { 500, 1000, 600, 1200, 1100 };
            var expected = new List<int> { 1, 3 };

            var result = _service.GetHighRiskPolicyIndices(premiums);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetHighRiskPolicyIndices_NoHighRisk()
        {
            var premiums = new List<decimal> { 500, 600, 700, 800 };
            var result = _service.GetHighRiskPolicyIndices(premiums);
            Assert.Empty(result);
        }

        [Fact]
        public void GetHighRiskPolicyIndices_EmptyOrSmallList()
        {
            Assert.Empty(_service.GetHighRiskPolicyIndices(new List<decimal>()));
            Assert.Empty(_service.GetHighRiskPolicyIndices(new List<decimal> { 100 }));
            Assert.Empty(_service.GetHighRiskPolicyIndices(new List<decimal> { 100, 200 }));
        }

        [Theory]
        [InlineData(60, false, "Premium", 500, 450)]
        [InlineData(50, false, "Premium", 500, 450)]
        [InlineData(61, false, "Premium", 500, 600)]
        public void CalculatePremium_BoundaryAgeTests(int age, bool hasPreExisting, string policyType, decimal basePremium, decimal expected)
        {
            var policy = new CustomerPolicy
            {
                Age = age,
                HasPreExistingConditions = hasPreExisting,
                PolicyType = policyType,
                BasePremium = basePremium
            };

            var premium = _service.CalculatePremium(policy);
            Assert.Equal(expected, premium);
        }
    }
}
