using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Modulo.DTOs
{
    public class ResetSenhaDto
    {
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }
}