using AutoMapper;
using SwiftCart.Application.DTOs.Subscribes;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Subscribes;
using SwiftCart.Core.Entities.SubscribeOffers;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation.Subscribes
{
    public class SubscribeService(IUnitOfWork _unitOfWork, IMapper _mapper) : ISubscribeService
    {
        public async Task<ServiceResponse<GetSubscribeDto>> CreateSubscribeAsync(CreateSubscribeDto subscribeDto)
        {
            try
            {
                var category = await _unitOfWork.Categories.GetByIDAsync(subscribeDto.CategoryId);
                if (category == null)
                    return ServiceResponse<GetSubscribeDto>.Failure("Category not found");

                var subscribe = new Subscribe
                {
                    Email = subscribeDto.Email,
                    Category = category,
                    IsSubscribe = true
                };

                if (!string.IsNullOrEmpty(subscribeDto.UserId))
                {
                    var user = await _unitOfWork.users.GetByIDAsync(subscribeDto.UserId);
                    if (user != null)
                        subscribe.User = user;
                }

                await _unitOfWork.Subscribes.AddAsync(subscribe);
                var result = await _unitOfWork.CommitChangeAsync();

                if (result > 0)
                    return ServiceResponse<GetSubscribeDto>.Success(_mapper.Map<GetSubscribeDto>(subscribe), "Subscription created successfully");

                return ServiceResponse<GetSubscribeDto>.Failure("Failed to create subscription");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetSubscribeDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetSubscribeDto>> GetSubscribeByIdAsync(string id)
        {
            try
            {
                var subscribes = await _unitOfWork.Subscribes.GetAllWithIncludesAsync(s => s.Category, s => s.User);
                var subscribe = subscribes?.FirstOrDefault(s => s.Id == id);
                if (subscribe == null)
                    return ServiceResponse<GetSubscribeDto>.Failure("Subscription not found");

                return ServiceResponse<GetSubscribeDto>.Success(_mapper.Map<GetSubscribeDto>(subscribe));
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetSubscribeDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetSubscribeDto>>> GetCategorySubscribersAsync(string categoryId)
        {
            try
            {
                var subscribes = await _unitOfWork.Subscribes.GetAllWithIncludesAsync(s => s.Category);
                var categorySubscribers = subscribes?
                    .Where(s => s.Category.Id == categoryId)
                    .ToList() ?? new List<Subscribe>();

                if (!categorySubscribers.Any())
                    return ServiceResponse<IEnumerable<GetSubscribeDto>>.Success(new List<GetSubscribeDto>(), "No subscribers found");

                return ServiceResponse<IEnumerable<GetSubscribeDto>>.Success(
                    _mapper.Map<IEnumerable<GetSubscribeDto>>(categorySubscribers),
                    "Subscribers retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetSubscribeDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetSubscribeDto>>> GetUserSubscriptionsAsync(string userId)
        {
            try
            {
                var subscribes = await _unitOfWork.Subscribes.GetAllWithIncludesAsync(s => s.Category);
                var userSubscribes = subscribes?
                    .Where(s => s.User != null && s.User.Id == userId)
                    .ToList() ?? new List<Subscribe>();

                if (!userSubscribes.Any())
                    return ServiceResponse<IEnumerable<GetSubscribeDto>>.Success(new List<GetSubscribeDto>(), "No subscriptions found");

                return ServiceResponse<IEnumerable<GetSubscribeDto>>.Success(
                    _mapper.Map<IEnumerable<GetSubscribeDto>>(userSubscribes),
                    "Subscriptions retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetSubscribeDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<IEnumerable<GetSubscribeDto>>> GetAllSubscriptionsAsync()
        {
            try
            {
                var subscribes = await _unitOfWork.Subscribes.GetAllWithIncludesAsync(s => s.Category, s => s.User);
                if (subscribes == null || !subscribes.Any())
                    return ServiceResponse<IEnumerable<GetSubscribeDto>>.Success(new List<GetSubscribeDto>(), "No subscriptions found");

                return ServiceResponse<IEnumerable<GetSubscribeDto>>.Success(
                    _mapper.Map<IEnumerable<GetSubscribeDto>>(subscribes),
                    "All subscriptions retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetSubscribeDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetSubscribeDto>> UpdateSubscribeAsync(string subscribeId, UpdateSubscribeDto subscribeDto)
        {
            try
            {
                var subscribes = await _unitOfWork.Subscribes.GetAllWithIncludesAsync(s => s.Category);
                var subscribe = subscribes?.FirstOrDefault(s => s.Id == subscribeId);
                if (subscribe == null)
                    return ServiceResponse<GetSubscribeDto>.Failure("Subscription not found");

                subscribe.Email = subscribeDto.Email ?? subscribe.Email;
                subscribe.IsSubscribe = subscribeDto.IsSubscribe ?? subscribe.IsSubscribe;

                _unitOfWork.Subscribes.UpdateAsync(subscribe);
                await _unitOfWork.CommitChangeAsync();

                return ServiceResponse<GetSubscribeDto>.Success(_mapper.Map<GetSubscribeDto>(subscribe), "Subscription updated successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetSubscribeDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> UnsubscribeAsync(string subscribeId)
        {
            try
            {
                var subscribe = await _unitOfWork.Subscribes.GetByIDAsync(subscribeId);
                if (subscribe == null)
                    return ServiceResponse<bool>.Failure("Subscription not found");

                await _unitOfWork.Subscribes.DeleteByIdAsync(subscribeId);
                var result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<bool>.Success(true, "Unsubscribed successfully")
                    : ServiceResponse<bool>.Failure("Failed to unsubscribe");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }
    }
}
