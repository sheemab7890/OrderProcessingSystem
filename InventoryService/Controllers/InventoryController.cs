using InventoryService.DTOs.Request;
using InventoryService.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Common;

namespace InventoryService.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _service;

        public InventoryController(IInventoryService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateInventoryRequest request)
        {
            await _service.CreateAsync(request);

            return Ok(ApiResponse<string>.SuccessResponse(string.Empty, "Inventory created successfully."));
        }

        [HttpPut("add-stock")]
        public async Task<IActionResult> AddStock(AddStockRequest request)
        {
            await _service.AddStockAsync(request);

            return Ok(ApiResponse<string>.SuccessResponse(string.Empty, "Stock added successfully."));
        }

        [HttpGet("{productId:int}")]
        public async Task<IActionResult> Get(int productId)
        {
            var result = await _service.GetByProductIdAsync(productId);

            return Ok(ApiResponse<object>.SuccessResponse(result, "Inventory fetched successfully."));
        }

        [HttpPost("reserve")]
        public async Task<IActionResult> Reserve(ReserveStockRequest request)
        {
            var result = await _service.ReserveStockAsync(request);

            return Ok(ApiResponse<object>.SuccessResponse(result, result.Message));
        }

        [HttpPost("release")]
        public async Task<IActionResult> Release(ReleaseStockRequest request)
        {
            await _service.ReleaseStockAsync(request);

            return Ok(ApiResponse<string>.SuccessResponse(string.Empty, "Stock released successfully."));
        }
    }
}
