namespace InsurancePremiumApi.Models
{
    public class CustomerPolicy
    {
        public int Age { get; set; }
        public bool HasPreExistingConditions { get; set; }
        public string PolicyType { get; set; } = string.Empty;
        public decimal BasePremium { get; set; }
    }
}
