using Application.Common.Model;

namespace Application.Common.Repository.Interfaces
{
    public interface ILoginRepository
    {
        Task<Users> UserDetails(string Username, string Password);
    }
}
