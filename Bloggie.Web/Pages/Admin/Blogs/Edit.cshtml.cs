using Bloggie.Web.Data;
using Bloggie.Web.Models.Domain;
using Bloggie.Web.Models.ViewModels;
using Bloggie.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Bloggie.Web.Pages.Admin.Blogs
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly IBlogPostRepository _blogPostRepository;

        [BindProperty]
        public BlogPost BlogPost { get; set; }

        [BindProperty]
        public IFormFile FeaturedImage { get; set; }

        [BindProperty]
        public string Tags { get; set; }

        public EditModel(IBlogPostRepository blogPostRepository)
        {
            _blogPostRepository = blogPostRepository;
        }

        public async Task OnGet(Guid id)
        {

            BlogPost = await _blogPostRepository.GetAsync(id);

            // this if will display the tags that each blog post has in a comment seperated list if tags are present
            if(BlogPost != null && BlogPost.Tags != null)
            {
                Tags = string.Join(',', BlogPost.Tags.Select(x => x.Name));
            }

        }

        public async Task<IActionResult> OnPostEdit()
        {
            try
            {
                //throw new Exception();

                // This code below takes and all of the tags that are seperated by commas and splits them into individual tags and adds them to the list.
                BlogPost.Tags = new List<Tag>(Tags.Split(',').Select(x => new Tag() { Name = x.Trim() }));

                await _blogPostRepository.UpdateAsync(BlogPost);

                var notification = new Notification
                {
                    Message = "Blog successfully updated!",
                    Type = Enums.NotificationType.Success
                };

                //JsonSerializer is nessesary because "TempData" gets sent to another page as an Http request which can't pass complex objects like the notification variable above
                //The value in the quotation marks in TempData[""] or ViewData[""] is Notification because it has to match the class
                TempData["Notification"] = JsonSerializer.Serialize(notification);

                return RedirectToPage("/Admin/Blogs/List");
            }
            catch(Exception ex)
            {
                var notification = new Notification
                {
                    Message = "Something went wrong!",
                    Type = Enums.NotificationType.Error
                };

                //JsonSerializer is nessesary because "TempData" gets sent to another page as an Http request which can't pass complex objects like the notification variable above
                //The value in the quotation marks in TempData[""] or ViewData[""] is Notification because it has to match the class
                TempData["Notification"] = JsonSerializer.Serialize(notification);

                return RedirectToPage("/Admin/Blogs/List");
            }
           
        }

        public async Task<IActionResult> OnPostDelete()
        {

            var deletingBlog = await _blogPostRepository.DeleteAsync(BlogPost.Id);
            if (deletingBlog == true)
            {

                var notification = new Notification
                {
                    Message = "Blog successfully deleted!",
                    Type = Enums.NotificationType.Success
                };

                //JsonSerializer is nessesary because "TempData" gets sent to another page as an Http request which can't pass complex objects like the notification variable above
                TempData["Notification"] = JsonSerializer.Serialize(notification);

                return RedirectToPage("/Admin/Blogs/List");
            }
          
            return Page();
          
        }
    }
}
