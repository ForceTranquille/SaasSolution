using System;

namespace Saas.Domain.DTOs
{
    public class CreateInvoiceDto
    {
        public Guid CustomerId { get; set; }
        public decimal Total { get; set; }
    }
}