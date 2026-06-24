using Application.Common.Helper;
using Application.Common.Model;
using Application.Common.Services.Interfaces;
using Domain.Entities;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using WebApplicationMVC.Models;

namespace Application.Common.Services
{
    public class InsuredApiService : IInsuredApiService
    {
        private readonly HttpClient _httpClient;

        public InsuredApiService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("InsuranceApi");
        }

        public async Task<ApiResponse<int>> CreateAsync(InsuredDetailDTO model)
        {
            var response = await _httpClient.PostAsJsonAsync("Insert", model);

            return await ApiHelper.ReadResponseAsync<int>(response);
        }

        public async Task<ApiResponse<List<InsuredDetail>>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("GetAll");

            return await ApiHelper.ReadResponseAsync<List<InsuredDetail>>(response);
        }

        public async Task<ApiResponse<InsuredDetail>> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"GetById?id={id}");

            return await ApiHelper.ReadResponseAsync<InsuredDetail>(response);
        }

        public async Task<ApiResponse<int>> UpdateAsync(InsuredDetailDTO model)
        {
            var response = await _httpClient.PutAsJsonAsync("Update", model);

            return await ApiHelper.ReadResponseAsync<int>(response);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Delete?id={id}");

            return await ApiHelper.ReadResponseAsync<bool>(response);
        }

        public async Task<ApiResponse<List<StateDTO>>> GetStateAsync()
        {
            var response = await _httpClient.GetAsync("GetState");

            return await ApiHelper.ReadResponseAsync<List<StateDTO>>(response);
        }


        public async Task<ApiResponse<List<CityDTO>>> GetCityAsync(int stateId)
        {
            var response = await _httpClient.GetAsync($"GetAllCities?stateId={stateId}");
            return await ApiHelper.ReadResponseAsync<List<CityDTO>>(response);
        }

        public async Task<ApiResponse<bool>> ValidLoginAsync(string Username, string Password)
        {
            var response = await _httpClient.GetAsync($"Login?username={Username}&password={Password}");
            return await ApiHelper.ReadResponseAsync<bool>(response);
        }

    }
}
