using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InsuranceManagementSystem.Data;
using InsuranceManagementSystem.Interfaces;
using InsuranceManagementSystem.Models;

namespace InsuranceManagementSystem.Repositories
{
    public class PolicyRepository : Repository<Policy>, IPolicyRepository
    {
        public PolicyRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Policy>> GetAllWithCategoryAsync()
        {
            return await _context.Policies
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<Policy?> GetByIdWithCategoryAsync(int id)
        {
            return await _context.Policies
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
