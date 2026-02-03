using AutoMapper;
using MCAPI.Application.DTOs;
using MCAPI.Core.Models;
//using MCAPI.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using MCAPI.Application.IServices;
using MCAPI.Application.IRepository;
using MCAPI.Application.Pagination;
//using X.PagedList;

namespace MCAPI.Application.Services
{
   public class ProductService : IProductService
    {
        private IProductRepository _repository;
        private IMapper _mapper;
        public ProductService(IProductRepository productRepository, IMapper mapper) {
        _repository = productRepository;
            _mapper = mapper;
        }


        public async Task<Product> Add(Product product)
        {
           return await _repository.Add(product);
        }

        public async Task<IEnumerable<ProductDTO>> GetProductAsync()
        {
            var product = await _repository.GetProductAsync();
             return _mapper.Map<IEnumerable<ProductDTO>> (product);
        }


        public async Task<PagedList<ProductDTO>> GetProductAsync(PaginationParams paginationParams)
        {
            try
            {
                var product = await _repository.GetProductAsync(paginationParams);

                var productDTO = _mapper.Map<List<ProductDTO>>(product);
                return new PagedList<ProductDTO>(productDTO, product.MetaData.TotalCount, paginationParams.PageNumber, paginationParams.PageSize);
            }

            catch { throw; }

        }

        public async Task<ProductDTO> GetAsync(int Id)
        {
            var product = await _repository.GetAsync(Id);
            return _mapper.Map<ProductDTO> (product);
        }
    }
}
