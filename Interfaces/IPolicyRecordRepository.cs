using System.Collections.Generic;
using System.Threading.Tasks;
using InsuranceManagementSystem.Models;

namespace InsuranceManagementSystem.Interfaces
{
    public interface IPolicyRecordRepository : IRepository<PolicyRecord>
    {
        Task<IEnumerable<PolicyRecord>> GetAllWithDetailsAsync();
        Task<IEnumerable<PolicyRecord>> GetByCustomerIdWithDetailsAsync(int customerId);
        Task<IEnumerable<PolicyRecord>> GetByStatusWithDetailsAsync(string status);
        Task<PolicyRecord?> GetByIdWithDetailsAsync(int id);
    }
}
