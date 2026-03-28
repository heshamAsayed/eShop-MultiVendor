using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwiftCart.Application.DTOs.Category
{
    public record GetCategory(
        string Name,string Description,string ImageUrl
        );
}
