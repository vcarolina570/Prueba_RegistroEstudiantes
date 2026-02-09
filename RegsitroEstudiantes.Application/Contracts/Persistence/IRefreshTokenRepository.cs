using RegsitroEstudiantes.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegsitroEstudiantes.Application.Contracts.Persistence
{
    public interface IRefreshTokenRepository
    {

        Task<bool> AddAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetByTokenAsync(string vlrJwt);
        Task<List<RefreshToken>> GetAllByAccountIdAsync(int IdAccount);
        Task<bool> SaveRotatedAsync(RefreshToken revokedToken, RefreshToken newToken);
        Task<bool> UpdateAsync(RefreshToken refreshToken);
    }
}
