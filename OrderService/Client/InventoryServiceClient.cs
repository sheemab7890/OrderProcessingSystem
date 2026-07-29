using OrderService.Client.Interface;
using Shared.Common.Exceptions;
using Shared.Contracts.DTOs;
using Shared.Contracts.Service;

namespace OrderService.Client
{
    public class InventoryServiceClient : IInventoryServiceClient
    {
        private readonly HttpClient _httpClient;

        public InventoryServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ReserveStockResponse> ReserveStockAsync(
            ReserveStockRequest request)
        {
            var httpResponse = await _httpClient.PostAsJsonAsync(
                "api/inventory/reserve",
                request);

            if (!httpResponse.IsSuccessStatusCode)
                throw new BadRequestException("Inventory service unavailable.");

            var response =
                await httpResponse.Content.ReadFromJsonAsync<ServiceResponse<ReserveStockResponse>>();

            if (response == null || !response.Success || response.Data == null)
                throw new BadRequestException("Unable to reserve stock.");

            return response.Data;
        }

        public async Task ReleaseStockAsync(ReleaseStockRequest request)
        {
            var response =
                await _httpClient.PostAsJsonAsync(
                    "api/inventory/release",
                    request);

            if (!response.IsSuccessStatusCode)
                throw new BadRequestException(
                    "Unable to release inventory.");
        }
    }
}
