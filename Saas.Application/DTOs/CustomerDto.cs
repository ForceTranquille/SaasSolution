using System;
using System.Collections.Generic;
using System.Text;

namespace Saas.Application.DTOs
{

    public class CustomerDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
    }
}
