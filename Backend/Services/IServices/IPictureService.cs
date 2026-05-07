namespace Backend.Services.IServices
{
    public interface IPictureService
    {
        Task UploadProfilePictureAsync(string userGuid, string pathToPicture);
        Task RemoveProfilePictureAsync(string userGuid);
        Task UploadUserBackgroundPictureAsync(string userGuid, string pathToPicture);
        Task RemoveUserBackgroundPictureAsync(string userGuid);
        Task UploadRekoRingBackgroundPictureAsync(string userGuid, string pathToPicture);
        Task RemoveRekoRingBackgroundPictureAsync(string userGuid);
        Task UploadProductPictureAsync(string userGuid, string pathToPicture);
        Task RemoveProductPictureAsync(string userGuid);
    }
}