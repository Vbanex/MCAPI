using AutoMapper;
using MCAPI.Core.Models;
using MCAPI;
using MCAPI.Application.DTOs;
using X.PagedList;

namespace MCAPI.Application.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile() { 
            CreateMap<Product, ProductDTO>();
           
            CreateMap<ProductDTO, Product>();
            CreateMap<PagedList<Product>, PagedList<ProductDTO>>();
            CreateMap<PagedList<ProductDTO>, PagedList<Product>>();

            //CreateMap<IPagedList<Product>, IPagedList<ProductDTO>>()
            //    .ConvertUsing<PagedListConverter<Product, ProductDTO>>();

        }
    }
}
