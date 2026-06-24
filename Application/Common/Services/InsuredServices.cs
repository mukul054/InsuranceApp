using Application.Common.Model;
using Application.Common.Repository.Interfaces;
using Application.Common.Services.Interfaces;
using Domain.Entities;

namespace Application.Common.Services
{
    public class InsuredService : IInsuredService
    {
        private readonly IInsuredRepository _repository;

        public InsuredService(IInsuredRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponse<int>> InsertInsuredDetails(InsuredDetail insuredDetails)
        {
            try
            {
                var result = await _repository.InsertInsuredDetails(insuredDetails);

                return new ApiResponse<int>
                {
                    Success = result > 0,
                    Message = result > 0
                        ? "Record created successfully."
                        : "Failed to create record.",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<ApiResponse<int>> UpdateInsuredDetails(InsuredDetail insuredDetails)
        {
            try
            {
                var result = await _repository.UpdateInsuredDetails(insuredDetails);

                return new ApiResponse<int>
                {
                    Success = result > 0,
                    Message = result > 0
                        ? "Record updated successfully."
                        : "Failed to update record.",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteInsuredDetails(int id)
        {
            try
            {
                var result = await _repository.DeleteInsuredDetails(id);

                return new ApiResponse<bool>
                {
                    Success = result,
                    Message = result
                        ? "Record deleted successfully."
                        : "Failed to delete record.",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = false
                };
            }
        }

        public async Task<ApiResponse<InsuredDetail>> GetInsuredDetailsById(int id)
        {
            try
            {
                var result = await _repository.GetInsuredDetailsById(id);

                return new ApiResponse<InsuredDetail>
                {
                    Success = result != null,
                    Message = result != null
                        ? "Record found."
                        : "Record not found.",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<InsuredDetail>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = null
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<InsuredDetail>>> GetAllInsuredDetails()
        {
            try
            {
                var result = await _repository.GetAllInsuredDetails();

                return new ApiResponse<IEnumerable<InsuredDetail>>
                {
                    Success = true,
                    Message = "Records fetched successfully.",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<InsuredDetail>>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = Enumerable.Empty<InsuredDetail>()
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<StateDTO>>> GetAllStates()
        {
            try
            {
                var result = await _repository.GetStates();

                return new ApiResponse<IEnumerable<StateDTO>>
                {
                    Success = true,
                    Message = "States fetched successfully.",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<StateDTO>>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = Enumerable.Empty<StateDTO>()
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<CityDTO>>> GetAllCities(int stateId)
        {
            try
            {
                var result = await _repository.GetCitiesByStateId(stateId);

                return new ApiResponse<IEnumerable<CityDTO>>
                {
                    Success = true,
                    Message = "Cities fetched successfully.",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<CityDTO>>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = Enumerable.Empty<CityDTO>()
                };
            }
        }

    }
}
