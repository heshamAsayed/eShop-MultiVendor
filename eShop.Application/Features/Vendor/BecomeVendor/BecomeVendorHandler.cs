using MediatR;
using eShop.Application.DTOs.Identity.Vendor;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Interfaces.Vendors;

namespace eShop.Application.Features.Vendor.BecomeVendor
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
