using Backend.DTOs;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Identity.Client;

namespace Backend.Services.IServices
{
    public interface IProfileService
    {
        public Task<UserPageDTO> GetPageInfo(string guid);
    }
}