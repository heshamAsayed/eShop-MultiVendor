using MediatR;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwiftCart.Application.Features.Product.GetProductsByCategory
{
    public record GetProductsByCategoryQuery(string namecategory) : IRequest<ServiceResponse<IEnumerable<GetProduct>>>;
}
