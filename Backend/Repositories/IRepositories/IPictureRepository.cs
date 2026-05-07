namespace Backend.Repositories.IRepositories
{
    public interface IPictureRepostitory
    {
        Task UploadProfilePictureAsync(string userGuid, string pathToPicture);
        Task RemoveProfilePictureAsync(string userGuid);
        Task UploadUserBackgroundPictureAsync(string userGuid, string pathToPicture);
        Task RemoveUserBackgroundPictureAsync(string userGuid);
        Task UploadRekoRingBackgroundPicture(string userGuid, string pathToPicture);
        Task RemoveRekoRingBackgroundPicture(string userGuid);
        Task UploadProductPicture(string userGuid, string pathToPicture);
        Task RemoveProductPicture(string userGuid);
    }
}