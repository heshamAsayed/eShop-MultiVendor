using eShop.Application.DTOs.Subscribes;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Services.Interfaces.Subscribes
{
    public interface ISubscribeService
    {
        Task<ServiceResponse<GetSubscribeDto>> CreateSubscribeAsync(CreateSubscribeDto subscribeDto);
        Task<ServiceResponse<GetSubscribeDto>> GetSubscribeByIdAsync(string id);
        Task<ServiceResponse<IEnumerable<GetSubscribeDto>>> GetCategorySubscribersAsync(string categoryId);
        Task<ServiceResponse<IEnumerable<GetSubscribeDto>>> GetUserSubscriptionsAsync(string userId);
        Task<ServiceResponse<IEnumerable<GetSubscribeDto>>> GetAllSubscriptionsAsync();
        Task<ServiceResponse<GetSubscribeDto>> UpdateSubscribeAsync(string subscribeId, UpdateSubscribeDto subscribeDto);
        Task<ServiceResponse<bool>> UnsubscribeAsync(string subscribeId);
    }
}
