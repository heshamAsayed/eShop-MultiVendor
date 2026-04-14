using MediatR;
using eShop.Application.DTOs.Identity.Vendor;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Vendor.GetVendorProfileByUser
{
    public record GetVendorProfileByUserQuery(string UserId) : IRequest<ServiceResponse<VendorProfileDto>>;
}
