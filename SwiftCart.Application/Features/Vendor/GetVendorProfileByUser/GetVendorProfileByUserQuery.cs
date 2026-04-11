using MediatR;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Response;

namespace SwiftCart.Application.Features.Vendor.GetVendorProfileByUser
{
    public record GetVendorProfileByUserQuery(string UserId) : IRequest<ServiceResponse<VendorProfileDto>>;
}
