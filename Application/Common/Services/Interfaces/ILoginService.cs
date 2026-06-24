using Application.Common.Model;

namespace Application.Common.Services.Interfaces
{
    public interface ILoginService
    {
        Task<ApiResponse<bool>> ValidateUserAsync(string username, string password);
    }
}
