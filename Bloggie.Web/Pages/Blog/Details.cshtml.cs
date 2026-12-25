using Bloggie.Web.Models.Domain;
using Bloggie.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Bloggie.Web.Pages.Blog
{
    public class DetailsModel : PageModel
    {

        private readonly IBlogPostRepository _blogPostRepository;

        public BlogPost BlogPost { get; set; }
        public Tag Tags { get; set; }

        public DetailsModel(IBlogPostRepository blogPostRepository)
        {
            _blogPostRepository = blogPostRepository;
        }

        public async Task<IActionResult> OnGet(string urlHandle)
        {
           BlogPost = await _blogPostRepository.GetAsync(urlHandle);
           return Page();
        }
    }
}
