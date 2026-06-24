using Application.Common.Model;
using Application.Common.Repository.Interfaces;
using Dapper;
using Domain.Entities;
using Infrastructure.Interfaces;

namespace Infrastructure.Repositories
{
    internal class LoginRepository : ILoginRepository
    {
        private readonly IGenericRepository<InsuredDetail> _repository;
        public LoginRepository(IGenericRepository<InsuredDetail> repository)
        {
            _repository = repository;
        }
        public async Task<Users> UserDetails(string Username, string Password)
        {
            DynamicParameters parameters = new DynamicParameters();
            
            parameters.Add("Username", Username);
            parameters.Add("Password", Password);

            return await _repository.GetByValuesAsync<Users>("usp_ValidateUser", parameters);

        }

    }
}
