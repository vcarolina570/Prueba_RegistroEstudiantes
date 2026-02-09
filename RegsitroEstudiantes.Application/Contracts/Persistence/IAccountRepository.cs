using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RegsitroEstudiantes.Application.DTOs;
using RegsitroEstudiantes.Domain.Entities;


namespace RegsitroEstudiantes.Application.Contracts.Persistence
{
    public interface IAccountRepository
    {
        Task AddAsync(Account cuenta);
        Task<Account> GetByUsernameAsync(string username);
        Task<bool> ValidateExist(string email);
        Task<Account> GetByEmailAsync(string email);
        Task<Account> GetByIdAsync(int id);
        Task<ICollection<AccountDto>> ListAsync();
        Task UpdateAsync(Account cuenta);
        Task<int> CountSimilarUsernamesAsync(string baseUsername);
    }
}
