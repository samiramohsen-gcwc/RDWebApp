using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using App.Extensions;
using App.IO.Extensions;
using App.UI;
using App.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Template.Authorization.Users.Profile;
using Template.Authorization.Users.Profile.Dto;
using Template.Dto;
using Template.Storage;
using Template.Helpers;
using Template.Net.MimeTypes;
using Template.Graphics;

namespace Template.Controllers
{
    public abstract class ProfileControllerBase : TemplateControllerBase
    {
        private readonly ITempFileCacheManager _tempFileCacheManager;
        private readonly IProfileAppService _profileAppService;
        private readonly IImageValidator _imageValidator;

        private const int MaxProfilePictureSize = 5242880; //5MB

        protected ProfileControllerBase(
            ITempFileCacheManager tempFileCacheManager, 
            IProfileAppService profileAppService,
            IImageValidator imageValidator)
        {
            _tempFileCacheManager = tempFileCacheManager;
            _profileAppService = profileAppService;
            _imageValidator = imageValidator;
        }

        public void UploadProfilePicture(FileDto input)
        {
            var profilePictureFile = Request.Form.Files.First();

            //Check input
            if (profilePictureFile == null)
            {
                throw new UserFriendlyException(L("ProfilePicture_Change_Error"));
            }

            if (profilePictureFile.Length > MaxProfilePictureSize)
            {
                throw new UserFriendlyException(L("ProfilePicture_Warn_SizeLimit",
                    AppConsts.MaxProfilePictureBytesUserFriendlyValue));
            }

            byte[] fileBytes;
            using (var stream = profilePictureFile.OpenReadStream())
            {
                fileBytes = stream.GetAllBytes();
                _imageValidator.Validate(fileBytes);
            }

            _tempFileCacheManager.SetFile(input.FileToken, fileBytes);
        }

        public void UploadSignature(FileDto input)
        {
            var signaturePictureFile = Request.Form.Files.First();

            //Check input
            if (signaturePictureFile == null)
            {
                throw new UserFriendlyException(L("ProfilePicture_Change_Error"));
            }

            if (signaturePictureFile.Length > MaxProfilePictureSize)
            {
                throw new UserFriendlyException(L("ProfilePicture_Warn_SizeLimit", AppConsts.MaxProfilePictureBytesUserFriendlyValue));
            }

            byte[] fileBytes;
            using (var stream = signaturePictureFile.OpenReadStream())
            {
                fileBytes = stream.GetAllBytes();
                _imageValidator.Validate(fileBytes);
            }

            _tempFileCacheManager.SetFile(input.FileToken, fileBytes);
        }


        [AllowAnonymous]
        public FileResult GetDefaultProfilePicture()
        {
            return GetDefaultProfilePictureInternal();
        }
        [HttpGet]
        public async Task<FileResult> GetProfilePictureByUser(long userId)
        {
            var output = await _profileAppService.GetProfilePictureByUser(userId);
            if (output.ProfilePicture.IsNullOrEmpty())
            {
                return GetDefaultProfilePictureInternal();
            }

            return File(Convert.FromBase64String(output.ProfilePicture), MimeTypeNames.ImageJpeg);
        }
        
        protected FileResult GetDefaultProfilePictureInternal()
        {
            return File(Path.Combine("Common", "Images", "default-profile-picture.png"), MimeTypeNames.ImagePng);
        }
    }
}
