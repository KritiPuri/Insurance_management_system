using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InsuranceManagementSystem.Data;
using InsuranceManagementSystem.Interfaces;
using InsuranceManagementSystem.Models;

namespace InsuranceManagementSystem.Repositories
{
    public class PolicyRecordRepository : Repository<PolicyRecord>, IPolicyRecordRepository
    {
        public PolicyRecordRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PolicyRecord>> GetAllWithDetailsAsync()
        {
            return await _context.PolicyRecords
                .Include(pr => pr.Policy)
                    .ThenInclude(p => p!.Category)
                .Include(pr => pr.Customer)
                    .ThenInclude(c => c!.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<PolicyRecord>> GetByCustomerIdWithDetailsAsync(int customerId)
        {
            return await _context.PolicyRecords
                .Include(pr => pr.Policy)
                    .ThenInclude(p => p!.Category)
                .Include(pr => pr.Customer)
                    .ThenInclude(c => c!.User)
                .Where(pr => pr.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<PolicyRecord>> GetByStatusWithDetailsAsync(string status)
        {
            return await _context.PolicyRecords
                .Include(pr => pr.Policy)
                    .ThenInclude(p => p!.Category)
                .Include(pr => pr.Customer)
                    .ThenInclude(c => c!.User)
                .Where(pr => pr.Status == status)
                .ToListAsync();
        }

        public async Task<PolicyRecord?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.PolicyRecords
                .Include(pr => pr.Policy)
                    .ThenInclude(p => p!.Category)
                .Include(pr => pr.Customer)
                    .ThenInclude(c => c!.User)
                .FirstOrDefaultAsync(pr => pr.Id == id);
        }
    }
}
