using CloudinaryDotNet;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Runtime.CompilerServices;

namespace Bloggie.Web.Repositories
{
    public class ImageRepositoryCloudinary : IImageRepository
    {

        private readonly Account account; 

        public ImageRepositoryCloudinary(IConfiguration configuration) 
        {
            // the account variable gets set to all of the Cloudinary information inside the appsettings.json file
            account = new Account(configuration.GetSection("Cloudinary")["CloudName"],
                configuration.GetSection("Cloudinary")["ApiKey"],
                configuration.GetSection("Cloudinary")["ApiSecret"]);
        }

        public async Task<string> UploadAsync(IFormFile file)
        {
           var client = new Cloudinary(account);
           var uploadFileResult = await client.UploadAsync(
                new CloudinaryDotNet.Actions.ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, file.OpenReadStream()),
                    DisplayName = file.FileName
                });

           if(uploadFileResult != null && uploadFileResult.StatusCode == System.Net.HttpStatusCode.OK )
            {
                return uploadFileResult.SecureUrl.ToString();
            }
            return null;
        }
    }
}
