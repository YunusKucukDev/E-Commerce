using Entities.DTOs;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Concrete
{
    public interface IAuthService
    {
        IEnumerable<IdentityRole> Roles { get; }
        IEnumerable<IdentityUser> Users { get; }
        Task<IdentityResult> CreateUser(UserDTOForCreation userDTO);
        Task<IdentityUser> GetOneUser(string username);
        Task<UserDtoForUpdate> GetOneUserForUpdate(string username);
        Task Update(UserDtoForUpdate userDto);
        Task<IdentityResult> ResetPassword(ResetPasswordDto model);
        Task<IdentityResult> DeleteOneUser(string username);
    }
}
