using Application.Common.Model;
using Domain.Entities;

namespace Application.Common.Services.Interfaces
{
    public interface IInsuredService
    {
        Task<ApiResponse<int>> InsertInsuredDetails(InsuredDetail insuredDetails);
        Task<ApiResponse<int>> UpdateInsuredDetails(InsuredDetail insuredDetails);
        Task<ApiResponse<bool>> DeleteInsuredDetails(int id);
        Task<ApiResponse<InsuredDetail>> GetInsuredDetailsById(int id);
        Task<ApiResponse<IEnumerable<InsuredDetail>>> GetAllInsuredDetails();
        Task<ApiResponse<IEnumerable<StateDTO>>> GetAllStates();
        Task<ApiResponse<IEnumerable<CityDTO>>> GetAllCities(int stateId);
    }
}
