using OrderService.Client.Interface;
using Shared.Common.Exceptions;
using Shared.Contracts.DTOs;
using Shared.Contracts.Service;

namespace OrderService.Client
{
    public class ProductServiceClient : IProductServiceClient
    {
        private readonly HttpClient _httpClient;

        public ProductServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProductDto> GetProductAsync(int productId)
        {
            var response = await _httpClient.GetFromJsonAsync<ServiceResponse<ProductDto>>
            (
                $"api/products/{productId}"
            );

            if (response == null || !response.Success || response.Data == null)
                throw new BadRequestException("Unable to fetch product.");

            return response.Data;
        }
    }
}
