using System.Collections.Generic;
using System.Threading.Tasks;
using InsuranceManagementSystem.Models;

namespace InsuranceManagementSystem.Interfaces
{
    public interface IQuestionRepository : IRepository<Question>
    {
        Task<IEnumerable<Question>> GetAllWithCustomerAsync();
        Task<IEnumerable<Question>> GetByCustomerIdWithCustomerAsync(int customerId);
        Task<Question?> GetByIdWithCustomerAsync(int id);
    }
}
