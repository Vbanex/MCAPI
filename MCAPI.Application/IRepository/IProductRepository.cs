using MCAPI.Application.Pagination;
using MCAPI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using X.PagedList;

namespace MCAPI.Application.IRepository
{
    public interface IProductRepository
    {
         Task<Product> Add(Product product);



        Task<IEnumerable<Product>> GetProductAsync();

        Task<PagedList<Product>> GetProductAsync(PaginationParams paginationParams);

        Task<Product> GetAsync(int Id);
        
    }
}
