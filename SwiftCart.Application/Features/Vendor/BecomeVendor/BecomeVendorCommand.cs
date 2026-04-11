using MediatR;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Vendor.BecomeVendor
{
    public record BecomeVendorCommand(string UserId, BecomeVendorDto Dto) : IRequest<ServiceResponse<VendorProfileDto>>;
}
