using System.Collections.Generic;
using System.Threading.Tasks;
using InsuranceManagementSystem.Models;

namespace InsuranceManagementSystem.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer?> GetByUserIdAsync(string userId);
        Task<IEnumerable<Customer>> GetAllWithUsersAsync();
        Task<Customer?> GetByIdWithUserAsync(int id);
    }
}
