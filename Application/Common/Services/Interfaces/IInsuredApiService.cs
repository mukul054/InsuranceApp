using Application.Common.Model;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using WebApplicationMVC.Models;


namespace Application.Common.Services.Interfaces
{
    public interface IInsuredApiService
    {
        Task<ApiResponse<int>> CreateAsync(InsuredDetailDTO model);
        Task<ApiResponse<List<InsuredDetail>>> GetAllAsync();
        Task<ApiResponse<InsuredDetail>> GetByIdAsync(int id);
        Task<ApiResponse<int>> UpdateAsync(InsuredDetailDTO model);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<List<StateDTO>>> GetStateAsync();
        Task<ApiResponse<List<CityDTO>>> GetCityAsync(int stateId);
        Task<ApiResponse<bool>> ValidLoginAsync(string Username, string Password);
    }
}
