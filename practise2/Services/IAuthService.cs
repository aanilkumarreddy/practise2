using practise2.DTO;
using practise2.Models;

namespace practise2.Services
{
    public interface IAuthService
    {

        Task<User?> RegisterAsync(UserDTO request);

        Task<TokenResponseDTO?> loginAsync(UserDTO request);

        Task<TokenResponseDTO?> RefreshTokensAsync(RefreshTokenRequestDTO request);
    }
}
