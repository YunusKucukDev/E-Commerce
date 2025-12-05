using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public record ResetPasswordDto
    {
        public string? UserName { get; init; }


        [DataType(DataType.Password)]
        [Required(ErrorMessage ="Password is Required")]
        public string?  Password { get; init; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "ConfirmPassword is Required")]
        [Compare("Password",ErrorMessage ="Password and ConfirmPassword must match.")]
        public string? ConfirmPassword { get; init; }

    }
}
