using MediatR;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Response;
using eShop.Application.Services.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eShop.Application.Features.Product.GetProductsByCategory
{
    public record GetProductsByCategoryQuery(string namecategory) : IRequest<ServiceResponse<IEnumerable<GetProduct>>>;
}
