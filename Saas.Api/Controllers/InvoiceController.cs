using Microsoft.AspNetCore.Mvc;
using Saas.Application.Services;
using Saas.Domain.DTOs;
using Saas.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Saas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly InvoiceService _service;
        public InvoiceController(InvoiceService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<List<Invoice>>> GetInvoices() => Ok(await _service.GetInvoices(HttpContext));
    }
}