using Application.Common.Model;
using System.Net.Http.Json;

namespace Application.Common.Helper
{
    public static class ApiHelper
    {
        public static async Task<ApiResponse<T>> ReadResponseAsync<T>(
            HttpResponseMessage response)
        {
            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<ApiResponse<T>>()
                ?? throw new ApplicationException(
                    "Empty response received from API.");
        }
    }
}
