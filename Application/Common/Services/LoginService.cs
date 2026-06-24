using Application.Common.Model;
using Application.Common.Repository.Interfaces;
using Application.Common.Services.Interfaces;

namespace Application.Common.Services
{
    public class LoginService : ILoginService
    {

        private readonly ILoginRepository _repository;

        public LoginService(ILoginRepository repository)
        {
            _repository = repository;
        }
       
      
        public async Task<ApiResponse<bool>> ValidateUserAsync(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Username and password are required.",
                        Data = false
                    };
                }

                var user = await _repository.UserDetails(username, password);

                bool isValid = user != null;

                return new ApiResponse<bool>
                {
                    Success = isValid,
                    Message = isValid
                        ? "User validation successful."
                        : "Invalid username or password.",
                    Data = isValid
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while validating the user.",
                    Data = false
                };
            }
        }
    }
}
