using Application.Common.Model;
using Application.Common.Repository.Interfaces;
using Dapper;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Repositories
{
    public class InsuredRepository : IInsuredRepository
    {
        private readonly IGenericRepository<InsuredDetail> _repository;
        private readonly IConfiguration _configuration;
        public InsuredRepository(IGenericRepository<InsuredDetail> repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }
        public async Task<int> InsertInsuredDetails(InsuredDetail insuredDetails)
        {

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("PolicyNo", insuredDetails.PolicyNo);
            parameters.Add("InsuredName", insuredDetails.InsuredName);
            parameters.Add("MobileNo", insuredDetails.MobileNo);
            parameters.Add("EmailId", insuredDetails.EmailId);
            parameters.Add("Address", insuredDetails.Address);
            parameters.Add("DateOfLoss", insuredDetails.DateOfLoss);
            parameters.Add("State", insuredDetails.State);
            parameters.Add("City", insuredDetails.City);
            return await _repository.InsertUpdateAsync("SP_InsertInsuredDetails", parameters);
        }
        public async Task<int> UpdateInsuredDetails(InsuredDetail insuredDetails)
        {

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("InsuredName", insuredDetails.InsuredName);
            parameters.Add("MobileNo", insuredDetails.MobileNo);
            parameters.Add("EmailId", insuredDetails.EmailId);
            parameters.Add("Address", insuredDetails.Address);
            parameters.Add("DateOfLoss", insuredDetails.DateOfLoss);
            parameters.Add("State", insuredDetails.State);
            parameters.Add("City", insuredDetails.City);
            parameters.Add("Id", insuredDetails.Id);
            return await _repository.InsertUpdateAsync("SP_UpdateInsuredsDetails", parameters);

        }
        public async Task<InsuredDetail> GetInsuredDetailsById(int id)
        {

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Id", id);

            return await _repository.GetByValuesAsync<InsuredDetail>("SP_GetInsuredDetailsById", parameters);

        }


        public async Task<IEnumerable<InsuredDetail>> GetAllInsuredDetails()
        {

            DynamicParameters parameters = new DynamicParameters();

            return await _repository.GetListByValuesAsync<InsuredDetail>("SP_GetAllInsuredDetails", parameters);

        }

        public async Task<bool> DeleteInsuredDetails(int id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("Id", id);

            var result = await _repository.DeleteAsync("SP_DeleteInsuredDetails", parameters);

            return true;

        }

        public async Task<IEnumerable<StateDTO>> GetStates()
        {

            DynamicParameters parameters = new DynamicParameters();
            return await _repository.GetListByValuesAsync<StateDTO>("SP_GetStates", parameters);

        }

        public async Task<IEnumerable<CityDTO>> GetCitiesByStateId(int stateId)
        {

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("StateId", stateId);
            return await _repository.GetListByValuesAsync<CityDTO>("SP_GetCitiesByStateId", parameters);

        }


    }

}
