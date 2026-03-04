using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Saas.Application.DTOs;
using Saas.Application.Services;
using Saas.Domain.DTOs;
using Saas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Saas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _service;
        public CustomerController(CustomerService service) => _service = service;

 
        [HttpGet]
        [Authorize(Policy = "TenantAdminOrSuperAdmin")]
        public async Task<ActionResult<List<CustomerDto>>> Get()
        {
            var customers = await _service.GetCustomers();
            return Ok(customers);
        }

        [HttpPost]
        [Authorize(Policy = "TenantAdminOrSuperAdmin")]
        public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerDto dto)
        {
            var customer = await _service.CreateCustomer(dto);
            return Ok(customer);
        }
    }
}