using InsurancePremiumApi.Models;
using InsurancePremiumApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InsurancePremiumApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PremiumController : ControllerBase
    {
        private readonly PremiumCalculatorService _service;

        public PremiumController(PremiumCalculatorService service)
        {
            _service = service;
        }

        // POST api/premium/calculate
        [HttpPost("calculate")]
        public ActionResult<PremiumCalculationResponse> CalculatePremiums([FromBody] List<CustomerPolicy> policies)
        {
            if (policies == null || policies.Count == 0)
                return BadRequest("Policies list cannot be empty.");

            var premiums = new List<decimal>();
            foreach (var policy in policies)
            {
                var premium = _service.CalculatePremium(policy);
                premiums.Add(premium);
            }

            var highRiskIndices = _service.GetHighRiskPolicyIndices(premiums);

            var response = new PremiumCalculationResponse
            {
                CalculatedPremiums = premiums,
                HighRiskPolicyIndices = highRiskIndices
            };

            return Ok(response);
        }
    }

    public class PremiumCalculationResponse
    {
        public List<decimal> CalculatedPremiums { get; set; } = new();
        public List<int> HighRiskPolicyIndices { get; set; } = new();
    }
}
