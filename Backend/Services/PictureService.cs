using Backend.Repositories.IRepositories;
using Backend.Services.IServices;

namespace Backend.Services
{
    public class PictureService : IPictureService
    {
        private readonly IPictureRepostitory _pictureRepostitory;

        public PictureService(IPictureRepostitory pictureRepostitory)
        {
            _pictureRepostitory = pictureRepostitory;
        }

        public async Task UploadProfilePictureAsync(string userGuid, string pathToPicture)
        {
            await _pictureRepostitory.UploadProfilePictureAsync(userGuid, pathToPicture);
        }

        public async Task RemoveProfilePictureAsync(string userGuid)
        {
            await _pictureRepostitory.RemoveProfilePictureAsync(userGuid);
        }

        public async Task UploadUserBackgroundPictureAsync(string userGuid, string pathToPicture)
        {
            await _pictureRepostitory.UploadUserBackgroundPictureAsync(userGuid, pathToPicture);
        }

        public async Task RemoveUserBackgroundPictureAsync(string userGuid)
        {
            await _pictureRepostitory.RemoveUserBackgroundPictureAsync(userGuid);
        }

        public async Task UploadRekoRingBackgroundPictureAsync(string userGuid, string pathToPicture)
        {
            await _pictureRepostitory.UploadRekoRingBackgroundPicture(userGuid, pathToPicture);
        }

        public async Task RemoveRekoRingBackgroundPictureAsync(string userGuid)
        {
            await _pictureRepostitory.RemoveRekoRingBackgroundPicture(userGuid);
        }

        public async Task UploadProductPictureAsync(string userGuid, string pathToPicture)
        {
            await _pictureRepostitory.UploadProductPicture(userGuid, pathToPicture);
        }

        public async Task RemoveProductPictureAsync(string userGuid)
        {
            await _pictureRepostitory.RemoveProductPicture(userGuid);
        }
    }
}