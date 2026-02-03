using MCAPI.Application.DTOs;
using MCAPI.Application.Pagination;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.Features.Product.Queries.List
{
   public record ListProductQuery(PaginationParams PaginationParams) : IRequest<PagedList<ProductDTO>>;

}
