using MCAPI.Application.IRepository;
using MCAPI.Application.Pagination;
using MCAPI.Core.Models;
using MCAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using X.PagedList;
using X.PagedList.Extensions;

namespace MCAPI.Infrastructure.Repository
{
    public class ProductRepository : IProductRepository
    {
        private MCApiContext _context;

        public ProductRepository(MCApiContext context)
        {
            _context = context;
        }

        public async Task<Product> Add(Product product)
        {
            try {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
            }
            catch { throw; }
            return product;
        }


        public async Task<IEnumerable<Product>> GetProductAsync()
        {
            try
            {
                return await _context.Products.ToListAsync();
            }

            catch { throw; }
           
        }


        public async Task<PagedList<Product>> GetProductAsync(PaginationParams paginationParams)
        {
            try
            {
                var query = _context.Products.AsQueryable();
                return PagedList<Product>.ToPagedList(query, paginationParams.PageNumber, paginationParams.PageSize);
            }
            catch { throw; }
        }



        public async Task<Product> GetAsync(int Id)
        {
            try
            {
                return await _context.Products.Where(x => x.Id == Id).FirstOrDefaultAsync();
            }

            catch { throw; }

        }

    }
}
