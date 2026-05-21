namespace Backend.Services.IServices
{
	public interface IConvertUserService
	{
        Task ConvertToUserAsync(string domainUserId);
        Task ConvertUserToProducerAsync(string domainUserId);
	}
}
