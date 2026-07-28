using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.DTOs.Request;
using ProductService.Interfaces.Services;
using Shared.Contracts.Common;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();

            return Ok(ApiResponse<object>.SuccessResponse(result, "Products fetched successfully."));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            return Ok(ApiResponse<object>.SuccessResponse(result, "Product fetched successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            await _service.CreateAsync(request);

            return Ok(ApiResponse<string>.SuccessResponse(string.Empty, "Product created successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateProductRequest request)
        {
            await _service.UpdateAsync(id, request);

            return Ok(ApiResponse<string>.SuccessResponse(string.Empty, "Product updated successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);

            return Ok(ApiResponse<string>.SuccessResponse(string.Empty, "Product deleted successfully."));
        }
    }
}
