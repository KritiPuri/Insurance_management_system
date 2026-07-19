using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using InsuranceManagementSystem.Interfaces;
using InsuranceManagementSystem.Models;
using InsuranceManagementSystem.ViewModels;

namespace InsuranceManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IEmailService emailService, IConfiguration configuration, ILogger<HomeController> logger)
        {
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }

        public IActionResult Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("AfterLogin", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult AboutUs()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ContactUs()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactUs(ContactUsViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var receiverEmail = _configuration["EmailSettings:ReceiverEmail"] ?? "to@gmail.com";
                    var subject = $"{model.Name} || {model.Email}";
                    await _emailService.SendEmailAsync(receiverEmail, subject, model.Message);

                    return RedirectToAction(nameof(ContactUsSuccess));
                }
                catch (System.Exception ex)
                {
                    _logger.LogError(ex, "Contact Us email sending failed.");
                    ModelState.AddModelError(string.Empty, "There was an error sending your message. Please try again later.");
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult ContactUsSuccess()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
