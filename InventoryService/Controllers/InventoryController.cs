using InventoryService.DTOs.Request;
using InventoryService.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Services;
using Shared.Contracts.Common;

namespace InventoryService.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _service;
        private readonly ICurrentUserService _currentUser;
        public InventoryController(IInventoryService service, ICurrentUserService currentUser)
        {
            _service = service;
            _currentUser = currentUser;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateInventoryRequest request)
        {
            if (_currentUser.Role != "Admin")
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse<string>.FailureResponse("Only Admin can perform this operation."));
            }

            await _service.CreateAsync(request);

            return Ok(ApiResponse<string>.SuccessResponse(string.Empty, "Inventory created successfully."));
        }

        [HttpPut("add-stock")]
        public async Task<IActionResult> AddStock(AddStockRequest request)
        {
            if (_currentUser.Role != "Admin")
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse<string>.FailureResponse("Only Admin can perform this operation."));
            }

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

            if (!result.Success)
            {
                return BadRequest(
                    ApiResponse<object>.FailureResponse(result.Message));
            }

            return Ok(
                ApiResponse<object>.SuccessResponse(
                    result,
                    result.Message));
        }

        [HttpPost("release")]
        public async Task<IActionResult> Release(ReleaseStockRequest request)
        {
            await _service.ReleaseStockAsync(request);

            return Ok(ApiResponse<string>.SuccessResponse(string.Empty, "Stock released successfully."));
        }
    }
}
