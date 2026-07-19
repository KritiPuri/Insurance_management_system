using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InsuranceManagementSystem.Data;
using InsuranceManagementSystem.Interfaces;
using InsuranceManagementSystem.Models;

namespace InsuranceManagementSystem.Repositories
{
    public class QuestionRepository : Repository<Question>, IQuestionRepository
    {
        public QuestionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Question>> GetAllWithCustomerAsync()
        {
            return await _context.Questions
                .Include(q => q.Customer)
                    .ThenInclude(c => c!.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<Question>> GetByCustomerIdWithCustomerAsync(int customerId)
        {
            return await _context.Questions
                .Include(q => q.Customer)
                    .ThenInclude(c => c!.User)
                .Where(q => q.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<Question?> GetByIdWithCustomerAsync(int id)
        {
            return await _context.Questions
                .Include(q => q.Customer)
                    .ThenInclude(c => c!.User)
                .FirstOrDefaultAsync(q => q.Id == id);
        }
    }
}
