using Application.Common.Model;
using Domain.Entities;

namespace Application.Common.Repository.Interfaces
{
    public interface IInsuredRepository
    {
        Task<int> InsertInsuredDetails(InsuredDetail insuredDetails);
        Task<int> UpdateInsuredDetails(InsuredDetail insuredDetails);
        Task<InsuredDetail> GetInsuredDetailsById(int id);
        Task<bool> DeleteInsuredDetails(int id);
        Task<IEnumerable<InsuredDetail>> GetAllInsuredDetails();
        Task<IEnumerable<StateDTO>> GetStates();
        Task<IEnumerable<CityDTO>> GetCitiesByStateId(int stateId);
    }
}
