using InsuranceManagementSystem.Models;

namespace InsuranceManagementSystem.ViewModels
{
    public class CustomerDashboardViewModel
    {
        public Customer Customer { get; set; } = null!;
        public int AvailablePoliciesCount { get; set; }
        public int AppliedPoliciesCount { get; set; }
        public int TotalCategoriesCount { get; set; }
        public int TotalQuestionsCount { get; set; }
    }
}
