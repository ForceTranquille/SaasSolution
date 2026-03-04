using System;
using System.Collections.Generic;
using System.Text;

namespace Saas.Application.DTOs
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
    }

}
