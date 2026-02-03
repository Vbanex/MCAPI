using MCAPI.Application.Features.Product.Queries.List;
using MCAPI.Application.IServices;
using MCAPI.Application.Pagination;
using MCAPI.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;


namespace MCAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IProductService _productService;
        //public IActionResult Index()
        //{
        //    return View();
        //}
        public ProductController(IMediator mediator, IProductService productService)
        {
            _mediator = mediator;
            _productService = productService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetProductList([FromQuery] PaginationParams paginationParams)
        {
             var productList = await _mediator.Send(new ListProductQuery(paginationParams));

            if (productList == null)
            {
                return NotFound();
            }

            Response.Headers.Append("X-Pagination", System.Text.Json.JsonSerializer.Serialize(productList.MetaData));
            return Ok(productList);
        }



        [HttpGet("{productId}")]
        public async Task<IActionResult> GetProductById(int productId)
        {
            var product = await _productService.GetAsync(productId);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }


    }
}
