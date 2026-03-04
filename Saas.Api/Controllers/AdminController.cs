using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Saas.Application.Interfaces;
using Saas.Domain.Entities;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Saas.Api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Policy = "SuperAdminOnly")]
    public class AdminController : ControllerBase
    {
        private readonly ISubscriptionRepository _subRepo;
        private readonly ITenantRepository _tenantRepo;

        public AdminController(ISubscriptionRepository subRepo, ITenantRepository tenantRepo)
        {
            _subRepo = subRepo;
            _tenantRepo = tenantRepo;
        }

        [HttpGet("tenants")]
        public async Task<ActionResult<IEnumerable<Tenant>>> GetTenants()
        {
            var tenants = await _tenantRepo.GetAllAsync();
            return Ok(tenants);
        }

        [HttpPost("tenants/{tenantId}/subscription")]
        public async Task<ActionResult> SetSubscription(Guid tenantId, [FromBody] string plan)
        {
            var sub = await _subRepo.GetByTenantIdAsync(tenantId);
            if (sub != null)
            {
                sub.Plan = plan;
                sub.ExpiresAt = DateTime.UtcNow.AddMonths(1);
            }
            else
            {
                await _subRepo.AddAsync(new Subscription
                {
                    Id = Guid.NewGuid(),
                    TenantId = tenantId,
                    Plan = plan,
                    StartedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddMonths(1),
                    IsActive = true
                });
            }

            await _subRepo.SaveChangesAsync();
            return Ok();
        }
    }
}