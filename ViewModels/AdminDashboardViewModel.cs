namespace InsuranceManagementSystem.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalCustomers { get; set; }
        public int TotalPolicies { get; set; }
        public int TotalCategories { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalPolicyHolders { get; set; }
        public int ApprovedPolicyHolders { get; set; }
        public int DisapprovedPolicyHolders { get; set; }
        public int WaitingPolicyHolders { get; set; }
    }
}
