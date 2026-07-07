using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MCAPI.Application.DTOs;
using MediatR;
using AutoMapper;
using MCAPI.Application.IRepository;
using MCAPI.Application.Pagination;

namespace MCAPI.Application.Features.Product.Queries.List
{
    public class ListProductQueryHandler(IProductRepository productRepository, IMapper mapper) : IRequestHandler<ListProductQuery, PagedList<ProductDTO>>
    {
        public async Task<PagedList<ProductDTO>> Handle(ListProductQuery request, CancellationToken cancellationToken)
        {
            var product = await productRepository.GetProductAsync(request.PaginationParams);

            var productDTO =  mapper.Map<List<ProductDTO>> (product);
            return new PagedList<ProductDTO>(productDTO, product.MetaData.TotalCount, request.PaginationParams.PageNumber, request.PaginationParams.PageSize);

        }
    }
}
