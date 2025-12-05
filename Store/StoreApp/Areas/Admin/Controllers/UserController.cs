using Entities.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Services.Concrete;
using System.Threading.Tasks;

namespace StoreApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IServiceManager _serviceManager;

        public UserController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public IActionResult Index()
        {
            var users = _serviceManager.AuthService.Users;
            return View(users);

        }

        public IActionResult Create()
        {
            var user = new UserDTOForCreation()
            {
                Roles = new HashSet<String>(
                    _serviceManager
                    .AuthService
                    .Roles
                    .Select(r => r.Name)
                    .ToList())
            };
            return View(user);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] UserDTOForCreation userDto)
        {
            var result = await _serviceManager.AuthService.CreateUser(userDto);
            if (result.Succeeded)
            {
                TempData["Success"] = "User was created Succesfully.";
                RedirectToAction("Index");
            }
            TempData["Error"] = "User was not created.";
            return  View();
        }

        public async Task<IActionResult> Update([FromRoute(Name = "id")] string id)
        {
            var user = await _serviceManager.AuthService.GetOneUserForUpdate(id);
            return View(user);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update([FromForm] UserDtoForUpdate userDto)
        {
            if (ModelState.IsValid)
            {
                await _serviceManager.AuthService.Update(userDto);
                TempData["Success"] = "User was updated Succesfully.";
                return RedirectToAction("Index");
            }
            TempData["Error"] = "User was not Updated.";
            return View(userDto);
        }

        public async Task<IActionResult> ResetPassword([FromRoute(Name = "id")] string id)
        {
            return View(new ResetPasswordDto()
            {
                UserName = id
            });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword([FromForm] ResetPasswordDto model)
        {
            var result = await _serviceManager.AuthService.ResetPassword(model);
            if (result.Succeeded)
            {
                TempData["Success"] = "User was Reseted Password Succesfully.";
                RedirectToAction("Index");
            }
            TempData["Error"] = "User was not Reseted Password.";
            return  View();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOneUser([FromForm] UserDTO userDto)
        {
            var result = await _serviceManager.AuthService
                .DeleteOneUser(userDto.UserName);

            if (result.Succeeded)
            {
                TempData["Success"] = "User was Deleted Seuccesfuly.";
                RedirectToAction("Index");
            }
            TempData["Error"] = "User was not Deleted.";
            return  View();
        }
    }
}
