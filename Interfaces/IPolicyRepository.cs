using System.Collections.Generic;
using System.Threading.Tasks;
using InsuranceManagementSystem.Models;

namespace InsuranceManagementSystem.Interfaces
{
    public interface IPolicyRepository : IRepository<Policy>
    {
        Task<IEnumerable<Policy>> GetAllWithCategoryAsync();
        Task<Policy?> GetByIdWithCategoryAsync(int id);
    }
}
