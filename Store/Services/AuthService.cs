using AutoMapper;
using Entities.DTOs;
using Microsoft.AspNetCore.Identity;
using Services.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AuthService : IAuthService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IMapper _mapper;


        public AuthService(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _mapper = mapper;
        }


        public IEnumerable<IdentityRole> Roles => _roleManager.Roles;
        public IEnumerable<IdentityUser> Users => _userManager.Users;

        public async Task<IdentityResult> CreateUser(UserDTOForCreation userDTO)
        {
            var user = _mapper.Map<IdentityUser>(userDTO);
            var result = await _userManager.CreateAsync(user, userDTO.Password);

            if (!result.Succeeded)
            {
                var errorMessages = string.Join(" | ", result.Errors.Select(e => e.Description));
                throw new Exception($"User not created: {errorMessages}");
            }

            if (userDTO.Roles.Count > 0)
            {
                foreach (var role in userDTO.Roles)
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, role);
                    if (!roleResult.Succeeded)
                    {
                        var roleErrors = string.Join(" | ", roleResult.Errors.Select(e => e.Description));
                        throw new Exception($"Role assign error: {roleErrors}");
                    }
                }
            }

            return result;
        }


        public async Task<IdentityResult> DeleteOneUser(string username)
        {
            var user = await GetOneUser(username);
            return await _userManager.DeleteAsync(user);
        }


        public async Task<IdentityUser> GetOneUser(string username)
        {
            var user = await _userManager.FindByNameAsync(username);
            if (user is not null)
            {
                return user;
            }
            throw new Exception("An error Accourd");
        }

        public async Task<UserDtoForUpdate> GetOneUserForUpdate(string username)
        {
            var user = await GetOneUser(username);
          
            
                var userDto = _mapper.Map<UserDtoForUpdate>(user);
                userDto.Roles = new HashSet<string>(Roles.Select(r => r.Name).ToList());
                userDto.UserRoles = new HashSet<string>(await _userManager.GetRolesAsync(user));
                return userDto;
           
        }


        public async Task<IdentityResult> ResetPassword(ResetPasswordDto model)
        {
            var user = await GetOneUser(model.UserName);
            
           
                await _userManager.RemovePasswordAsync(user);
                var result = await _userManager.AddPasswordAsync(user,model.Password);
                return result;
          
        }


        public async Task Update(UserDtoForUpdate userDto)
        {
            var user = await GetOneUser(userDto.UserName);
            user.PhoneNumber = userDto.PhoneNumber;
            user.Email = userDto.Email;

            
           
                var result = await _userManager.UpdateAsync(user);

                if (userDto.Roles.Count > 0)
                {
                    var existingRoles = await _userManager.GetRolesAsync(user);
                    var r1 = await _userManager.RemoveFromRolesAsync(user, existingRoles);
                    var r2 = await _userManager.AddToRolesAsync(user, userDto.Roles);
                }
                return;
            
            
        }

        
    }
}
