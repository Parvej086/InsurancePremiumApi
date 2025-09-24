using InsurancePremiumApi.Models;

namespace InsurancePremiumApi.Services
{
    public class PremiumCalculatorService
    {
        public decimal CalculatePremium(CustomerPolicy policy)
        {
            decimal premium = policy.BasePremium;

            if (policy.Age > 60)
                premium += 100;

            if (policy.HasPreExistingConditions)
                premium += 200;

            if (policy.PolicyType.Equals("Premium", StringComparison.OrdinalIgnoreCase) && policy.Age < 50)
                premium *= 0.9m; // 10% discount

            return premium;
        }

        public List<int> GetHighRiskPolicyIndices(List<decimal> premiums)
        {
            var highRiskIndices = new List<int>();

            for (int i = 1; i < premiums.Count - 1; i++)
            {
                if (premiums[i] > premiums[i - 1] && premiums[i] > premiums[i + 1])
                {
                    highRiskIndices.Add(i);
                }
            }

            return highRiskIndices;
        }
    }
}