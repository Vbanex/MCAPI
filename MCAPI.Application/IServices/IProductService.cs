using MCAPI.Application.DTOs;
using MCAPI.Application.Pagination;
using MCAPI.Core.Models;
//using X.PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.IServices
{
    public interface IProductService
    {
        Task<Product> Add(Product product);



        Task<IEnumerable<ProductDTO>> GetProductAsync();

        Task<PagedList<ProductDTO>> GetProductAsync(PaginationParams paginationParams);

        Task<ProductDTO> GetAsync(int Id);
    }
}
