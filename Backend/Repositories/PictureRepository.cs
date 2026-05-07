using Backend.Repositories.IRepositories;
using Maaker.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories
{
    public class PictureRepository : IPictureRepostitory
    {
        public MaakerDbContext dbContext;

        public PictureRepository(MaakerDbContext DbContext)
        {
            dbContext = DbContext;
        }

        public async Task UploadProfilePictureAsync(string userGuid, string pathToPicture)
        {
            var user = await dbContext.DomainUsers
                .SingleAsync(u => u.UserGuid == userGuid);

            user.PathToProfilePicture = pathToPicture;

            await dbContext.SaveChangesAsync();
        }

        public async Task RemoveProfilePictureAsync(string userGuid)
        {
            var user = await dbContext.DomainUsers
                .SingleAsync(u => u.UserGuid == userGuid);

            user.PathToProfilePicture = null;

            await dbContext.SaveChangesAsync();
        }

        public async Task UploadUserBackgroundPictureAsync(string userGuid, string pathToPicture)
        {
            var user = await dbContext.DomainUsers
                .SingleAsync(u => u.UserGuid == userGuid);

            user.PathToBackgroundPicture = pathToPicture;

            await dbContext.SaveChangesAsync();
        }

        public async Task RemoveUserBackgroundPictureAsync(string userGuid)
        {
            var user = await dbContext.DomainUsers
                .SingleAsync(u => u.UserGuid == userGuid);

            user.PathToBackgroundPicture = null;

            await dbContext.SaveChangesAsync();
        }

        public async Task UploadRekoRingBackgroundPicture(string rekoRingGuid, string pathToPicture)
        {
            var rekoRing = await dbContext.RekoRings
                .SingleAsync(r => r.PlaceOfBusinessGuid == rekoRingGuid);

            rekoRing.PathToBackgroundPicture = pathToPicture;

            await dbContext.SaveChangesAsync();
        }

        public async Task RemoveRekoRingBackgroundPicture(string rekoRingGuid)
        {
            var rekoRing = await dbContext.RekoRings
                .SingleAsync(r => r.PlaceOfBusinessGuid == rekoRingGuid);

            rekoRing.PathToBackgroundPicture = null;

            await dbContext.SaveChangesAsync();
        }

        public async Task UploadProductPicture(string productGuid, string pathToPicture)
        {
            var product = await dbContext.Products
                .SingleAsync(p => p.ProductGuid == productGuid);

            product.PathToDisplayImage = pathToPicture;

            await dbContext.SaveChangesAsync();
        }

        public async Task RemoveProductPicture(string productGuid)
        {
            var product = await dbContext.Products
                .SingleAsync(p => p.ProductGuid == productGuid);

            product.PathToDisplayImage = null;

            await dbContext.SaveChangesAsync();
        }
    }
}