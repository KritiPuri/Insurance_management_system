using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using InsuranceManagementSystem.Interfaces;
using InsuranceManagementSystem.Models;
using InsuranceManagementSystem.ViewModels;
using System;
using System.Threading.Tasks;

namespace InsuranceManagementSystem.Controllers
{
    [Authorize(Roles = "CUSTOMER")]
    public class CustomerController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICustomerRepository _customerRepository;
        private readonly IPolicyRepository _policyRepository;
        private readonly IPolicyRecordRepository _policyRecordRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IQuestionRepository _questionRepository;

        public CustomerController(
            UserManager<ApplicationUser> userManager,
            ICustomerRepository customerRepository,
            IPolicyRepository policyRepository,
            IPolicyRecordRepository policyRecordRepository,
            ICategoryRepository categoryRepository,
            IQuestionRepository questionRepository)
        {
            _userManager = userManager;
            _customerRepository = customerRepository;
            _policyRepository = policyRepository;
            _policyRecordRepository = policyRecordRepository;
            _categoryRepository = categoryRepository;
            _questionRepository = questionRepository;
        }

        private async Task<Customer> GetCurrentCustomerAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                throw new InvalidOperationException("User context not authenticated.");
            }
            var customer = await _customerRepository.GetByUserIdAsync(userId);
            if (customer == null)
            {
                throw new InvalidOperationException("Customer profile not found.");
            }
            return customer;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var customer = await GetCurrentCustomerAsync();
            var availablePoliciesCount = await _policyRepository.CountAsync();
            var appliedRecords = await _policyRecordRepository.GetByCustomerIdWithDetailsAsync(customer.Id);
            var totalCategoriesCount = await _categoryRepository.CountAsync();
            var customerQuestions = await _questionRepository.GetByCustomerIdWithCustomerAsync(customer.Id);

            var viewModel = new CustomerDashboardViewModel
            {
                Customer = customer,
                AvailablePoliciesCount = availablePoliciesCount,
                AppliedPoliciesCount = ((System.Collections.Generic.ICollection<PolicyRecord>)appliedRecords).Count,
                TotalCategoriesCount = totalCategoriesCount,
                TotalQuestionsCount = ((System.Collections.Generic.ICollection<Question>)customerQuestions).Count
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> ApplyPolicy()
        {
            var customer = await GetCurrentCustomerAsync();
            var policies = await _policyRepository.GetAllWithCategoryAsync();
            ViewBag.Customer = customer;
            return View(policies);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int id)
        {
            var customer = await GetCurrentCustomerAsync();
            var policy = await _policyRepository.GetByIdAsync(id);
            if (policy == null)
            {
                return NotFound();
            }

            var record = new PolicyRecord
            {
                CustomerId = customer.Id,
                PolicyId = policy.Id,
                Status = "Pending",
                CreationDate = DateTime.UtcNow
            };

            await _policyRecordRepository.AddAsync(record);
            return RedirectToAction(nameof(History));
        }

        [HttpGet]
        public async Task<IActionResult> History()
        {
            var customer = await GetCurrentCustomerAsync();
            var records = await _policyRecordRepository.GetByCustomerIdWithDetailsAsync(customer.Id);
            ViewBag.Customer = customer;
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> AskQuestion()
        {
            var customer = await GetCurrentCustomerAsync();
            ViewBag.Customer = customer;
            return View(new QuestionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AskQuestion(QuestionViewModel model)
        {
            var customer = await GetCurrentCustomerAsync();
            if (ModelState.IsValid)
            {
                var question = new Question
                {
                    CustomerId = customer.Id,
                    Description = model.Description,
                    AdminComment = "Nothing", // default comment
                    AskedDate = DateTime.UtcNow
                };

                await _questionRepository.AddAsync(question);
                return RedirectToAction(nameof(QuestionHistory));
            }
            ViewBag.Customer = customer;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> QuestionHistory()
        {
            var customer = await GetCurrentCustomerAsync();
            var questions = await _questionRepository.GetByCustomerIdWithCustomerAsync(customer.Id);
            ViewBag.Customer = customer;
            return View(questions);
        }
    }
}
