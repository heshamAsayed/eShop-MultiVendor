using MediatR;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Vendors;

namespace SwiftCart.Application.Features.Vendor.GetVendorProfileByUser
{
    public class GetVendorProfileByUserHandler : IRequestHandler<GetVendorProfileByUserQuery, ServiceResponse<VendorProfileDto>>
    {
        private readonly IVendorProfileService _vendorProfileService;

        public GetVendorProfileByUserHandler(IVendorProfileService vendorProfileService)
        {
            _vendorProfileService = vendorProfileService;
        }

        public Task<ServiceResponse<VendorProfileDto>> Handle(GetVendorProfileByUserQuery request, CancellationToken cancellationToken)
        {
            return _vendorProfileService.GetVendorProfileByUserIdAsync(request.UserId);
        }
    }
}
