using Bloggie.Web.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Bloggie.Web.Pages
{
    public class RegisterModel : PageModel
    {

        private readonly UserManager<IdentityUser> _userManager;

        [BindProperty]
        public Register RegisterViewModel {  get; set; }

        public RegisterModel(UserManager<IdentityUser> userManager)
        {
              _userManager = userManager;      
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {

            var user = new IdentityUser
            {
                UserName = RegisterViewModel.Username,
                Email = RegisterViewModel.Email,
            };

            var IdentityResult = await _userManager.CreateAsync(user, RegisterViewModel.Password);

            if(IdentityResult.Succeeded)
            {
                var addRoleResult = await _userManager.AddToRoleAsync(user, "User");

                if(addRoleResult.Succeeded)
                {
                    ViewData["Notification"] = new Notification
                    {
                        Message = "User Succesfully Registered",
                        Type = Enums.NotificationType.Success

                    };

                    return Page();
                }

                
            }

            //if (IdentityResult.Succeeded)
            //{

            //   var addRoleResult = await _userManager.AddToRoleAsync(user, "User");

            //   if(addRoleResult.Succeeded)
            //   {
            //    ViewData["Notification"] = new Notification
            //    {
            //        Message = "User Succesfully Registered",
            //        Type = Enums.NotificationType.Success

            //    };

            //    JsonSerializer is nessesary because "TempData" gets sent to another page as an Http request which can't pass complex objects like the notification variable above
            //    TempData["Notification"] = JsonSerializer.Serialize(notification);

            //    return RedirectToPage("Index");
            //}


            //}


            ViewData["Notification"] = new Notification
            {
                Message = "Something went wrong",
                Type = Enums.NotificationType.Error

            };
            return Page();

        }
    }
}
