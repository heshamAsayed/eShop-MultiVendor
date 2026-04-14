using MediatR;
using eShop.Application.DTOs.Identity.Vendor;
using eShop.Application.DTOs.Response;

namespace eShop.Application.Features.Vendor.BecomeVendor
{
    public record BecomeVendorCommand(string UserId, BecomeVendorDto Dto) : IRequest<ServiceResponse<VendorProfileDto>>;
}
