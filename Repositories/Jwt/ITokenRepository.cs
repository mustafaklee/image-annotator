using App.Repositories.Entities;
using Microsoft.AspNetCore.Identity;

namespace App.Repositories.Jwt
{
    public interface ITokenRepository
    {
        string CreateJWTToken(Doctor doctor, IList<string> roles);
    }
}
