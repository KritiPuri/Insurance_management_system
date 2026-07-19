using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using InsuranceManagementSystem.Interfaces;
using InsuranceManagementSystem.Models;
using InsuranceManagementSystem.ViewModels;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace InsuranceManagementSystem.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICustomerRepository _customerRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IPolicyRepository _policyRepository;
        private readonly IPolicyRecordRepository _policyRecordRepository;
        private readonly IQuestionRepository _questionRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            ICustomerRepository customerRepository,
            ICategoryRepository categoryRepository,
            IPolicyRepository policyRepository,
            IPolicyRecordRepository policyRecordRepository,
            IQuestionRepository questionRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _customerRepository = customerRepository;
            _categoryRepository = categoryRepository;
            _policyRepository = policyRepository;
            _policyRecordRepository = policyRecordRepository;
            _questionRepository = questionRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        // ==========================================
        // MODULE 6: ADMIN DASHBOARD ACTION
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var totalCustomers = await _customerRepository.CountAsync();
            var totalPolicies = await _policyRepository.CountAsync();
            var totalCategories = await _categoryRepository.CountAsync();
            var totalQuestions = await _questionRepository.CountAsync();
            var totalRecords = await _policyRecordRepository.CountAsync();

            var approved = (await _policyRecordRepository.GetByStatusWithDetailsAsync("Approved")).Count();
            var disapproved = (await _policyRecordRepository.GetByStatusWithDetailsAsync("Disapproved")).Count();
            var pending = (await _policyRecordRepository.GetByStatusWithDetailsAsync("Pending")).Count();

            var model = new AdminDashboardViewModel
            {
                TotalCustomers = totalCustomers,
                TotalPolicies = totalPolicies,
                TotalCategories = totalCategories,
                TotalQuestions = totalQuestions,
                TotalPolicyHolders = totalRecords,
                ApprovedPolicyHolders = approved,
                DisapprovedPolicyHolders = disapproved,
                WaitingPolicyHolders = pending
            };
            return View(model);
        }

        // ==========================================
        // MODULE 6: CUSTOMER MANAGEMENT ACTIONS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Customers()
        {
            var customers = await _customerRepository.GetAllWithUsersAsync();
            return View(customers);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCustomer(int id)
        {
            var customer = await _customerRepository.GetByIdWithUserAsync(id);
            if (customer == null || customer.User == null)
            {
                return NotFound();
            }

            var model = new AdminUpdateCustomerViewModel
            {
                Id = customer.Id,
                FirstName = customer.User.FirstName,
                LastName = customer.User.LastName,
                Username = customer.User.UserName ?? string.Empty,
                Address = customer.Address,
                Mobile = customer.Mobile,
                ExistingProfilePic = customer.ProfilePic
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCustomer(int id, AdminUpdateCustomerViewModel model)
        {
            var customer = await _customerRepository.GetByIdWithUserAsync(id);
            if (customer == null || customer.User == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                customer.User.FirstName = model.FirstName;
                customer.User.LastName = model.LastName;
                customer.User.UserName = model.Username;
                customer.User.Email = model.Username + "@gmail.com";

                var updateResult = await _userManager.UpdateAsync(customer.User);
                if (!updateResult.Succeeded)
                {
                    foreach (var error in updateResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }

                if (!string.IsNullOrEmpty(model.Password))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(customer.User);
                    var passResult = await _userManager.ResetPasswordAsync(customer.User, token, model.Password);
                    if (!passResult.Succeeded)
                    {
                        foreach (var error in passResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        return View(model);
                    }
                }

                if (model.ProfilePic != null && model.ProfilePic.Length > 0)
                {
                    if (!string.IsNullOrEmpty(customer.ProfilePic))
                    {
                        var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, customer.ProfilePic);
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "profile_pic", "Customer");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.ProfilePic.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ProfilePic.CopyToAsync(fileStream);
                    }
                    customer.ProfilePic = "profile_pic/Customer/" + uniqueFileName;
                }

                customer.Address = model.Address;
                customer.Mobile = model.Mobile;

                await _customerRepository.UpdateAsync(customer);
                return RedirectToAction(nameof(Customers));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _customerRepository.GetByIdWithUserAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            var user = customer.User;

            if (!string.IsNullOrEmpty(customer.ProfilePic))
            {
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, customer.ProfilePic);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            await _customerRepository.DeleteAsync(customer);

            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }

            return RedirectToAction(nameof(Customers));
        }

        // ==========================================
        // MODULE 6: POLICY HOLDER / RECORD APPROVALS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> PolicyHolders(string? status)
        {
            System.Collections.Generic.IEnumerable<PolicyRecord> records;
            if (string.IsNullOrEmpty(status))
            {
                records = await _policyRecordRepository.GetAllWithDetailsAsync();
            }
            else
            {
                records = await _policyRecordRepository.GetByStatusWithDetailsAsync(status);
            }
            ViewBag.CurrentStatusFilter = status;
            return View(records);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveRecord(int id)
        {
            var record = await _policyRecordRepository.GetByIdAsync(id);
            if (record == null)
            {
                return NotFound();
            }
            record.Status = "Approved";
            await _policyRecordRepository.UpdateAsync(record);
            return RedirectToAction(nameof(PolicyHolders));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRecord(int id)
        {
            var record = await _policyRecordRepository.GetByIdAsync(id);
            if (record == null)
            {
                return NotFound();
            }
            record.Status = "Disapproved";
            await _policyRecordRepository.UpdateAsync(record);
            return RedirectToAction(nameof(PolicyHolders));
        }

        // ==========================================
        // MODULE 6: QUESTION MANAGEMENT ACTIONS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Questions()
        {
            var questions = await _questionRepository.GetAllWithCustomerAsync();
            return View(questions);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateQuestion(int id)
        {
            var question = await _questionRepository.GetByIdWithCustomerAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            var model = new AdminUpdateQuestionViewModel
            {
                Id = question.Id,
                Description = question.Description,
                AdminComment = question.AdminComment == "Nothing" ? string.Empty : question.AdminComment
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuestion(int id, AdminUpdateQuestionViewModel model)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                question.AdminComment = model.AdminComment;
                await _questionRepository.UpdateAsync(question);
                return RedirectToAction(nameof(Questions));
            }

            model.Description = question.Description;
            return View(model);
        }

        // ==========================================
        // MODULE 5: CATEGORY MANAGEMENT ACTIONS
        // ==========================================

        [HttpGet]
        public IActionResult Categories()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ViewCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return View(categories);
        }

        [HttpGet]
        public IActionResult AddCategory()
        {
            return View(new CategoryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCategory(CategoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                var category = new Category
                {
                    CategoryName = model.CategoryName,
                    CreationDate = DateTime.UtcNow
                };

                await _categoryRepository.AddAsync(category);
                return RedirectToAction(nameof(ViewCategories));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var model = new CategoryViewModel
            {
                CategoryName = category.CategoryName
            };

            ViewBag.CategoryId = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCategory(int id, CategoryViewModel model)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                category.CategoryName = model.CategoryName;
                await _categoryRepository.UpdateAsync(category);
                return RedirectToAction(nameof(UpdateCategory), new { id = category.Id });
            }

            ViewBag.CategoryId = id;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteCategory()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return View(categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategoryConfirm(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            await _categoryRepository.DeleteAsync(category);
            return RedirectToAction(nameof(DeleteCategory));
        }

        // ==========================================
        // MODULE 5: POLICY MANAGEMENT ACTIONS
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Policies()
        {
            ViewBag.TotalPolicyHolder = (await _policyRecordRepository.GetAllAsync()).Count();
            ViewBag.ApprovedPolicyHolder = (await _policyRecordRepository.GetByStatusWithDetailsAsync("Approved")).Count();
            ViewBag.DisapprovedPolicyHolder = (await _policyRecordRepository.GetByStatusWithDetailsAsync("Disapproved")).Count();
            ViewBag.WaitingPolicyHolder = (await _policyRecordRepository.GetByStatusWithDetailsAsync("Pending")).Count();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ViewPolicies()
        {
            var policies = await _policyRepository.GetAllWithCategoryAsync();
            return View(policies);
        }

        [HttpGet]
        public async Task<IActionResult> AddPolicy()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName");
            return View(new PolicyViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPolicy(PolicyViewModel model)
        {
            if (ModelState.IsValid)
            {
                var policy = new Policy
                {
                    CategoryId = model.CategoryId,
                    PolicyName = model.PolicyName,
                    SumAssurance = model.SumAssurance,
                    Premium = model.Premium,
                    Tenure = model.Tenure,
                    CreationDate = DateTime.UtcNow
                };

                await _policyRepository.AddAsync(policy);
                return RedirectToAction(nameof(ViewPolicies));
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName", model.CategoryId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> UpdatePolicy(int id)
        {
            var policy = await _policyRepository.GetByIdAsync(id);
            if (policy == null)
            {
                return NotFound();
            }

            var model = new PolicyViewModel
            {
                CategoryId = policy.CategoryId,
                PolicyName = policy.PolicyName,
                SumAssurance = policy.SumAssurance,
                Premium = policy.Premium,
                Tenure = policy.Tenure
            };

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName", policy.CategoryId);
            ViewBag.PolicyId = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePolicy(int id, PolicyViewModel model)
        {
            var policy = await _policyRepository.GetByIdAsync(id);
            if (policy == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                policy.CategoryId = model.CategoryId;
                policy.PolicyName = model.PolicyName;
                policy.SumAssurance = model.SumAssurance;
                policy.Premium = model.Premium;
                policy.Tenure = model.Tenure;

                await _policyRepository.UpdateAsync(policy);
                return RedirectToAction(nameof(ViewPolicies));
            }

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName", model.CategoryId);
            ViewBag.PolicyId = id;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> DeletePolicy()
        {
            var policies = await _policyRepository.GetAllWithCategoryAsync();
            return View(policies);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePolicyConfirm(int id)
        {
            var policy = await _policyRepository.GetByIdAsync(id);
            if (policy == null)
            {
                return NotFound();
            }

            await _policyRepository.DeleteAsync(policy);
            return RedirectToAction(nameof(DeletePolicy));
        }
    }
}
