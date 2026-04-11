using MediatR;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.Vendors;

namespace SwiftCart.Application.Features.Vendor.BecomeVendor
{
    public class BecomeVendorHandler : IRequestHandler<BecomeVendorCommand, ServiceResponse<VendorProfileDto>>
    {
        private readonly IVendorProfileService _vendorProfileService;

        public BecomeVendorHandler(IVendorProfileService vendorProfileService)
        {
            _vendorProfileService = vendorProfileService;
        }

        public Task<ServiceResponse<VendorProfileDto>> Handle(BecomeVendorCommand request, CancellationToken cancellationToken)
        {
            return _vendorProfileService.BecomeVendorAsync(request.UserId, request.Dto);
        }
    }
}
