using Cortex.Mediator;
using Demo.Application.Contracts;
using Demo.Application.Features.ProductManagement.Commands;
using Demo.Application.Features.ProductManagement.Queries;
using Demo.Domain.Entities;
using Demo.web.Code;
using Demo.web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Demo.web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmailSender _emailSender;
        private readonly ILogger _logger;
        private readonly IMediator _mediotor;
        public HomeController(IEmailSender emailSender, ILogger<HomeController> logger,IMediator mediator)
        {
            _emailSender = emailSender;
            _logger= logger;
            _mediotor=mediator;
        }

        public async Task<IActionResult> Test()
        {
            Product product = new Product { Id=Guid.NewGuid(), Name="Test Product", Price=10};
            ProductAddCommand command = new ProductAddCommand();
            command.product = product;
            var result= await _mediotor.SendCommandAsync(command);



            return RedirectToAction("Index");
        }

        public async Task<IActionResult> TestQuery()
        {
            Guid id= new Guid("eb680b66-5604-4c6b-92dd-75b90d410466");
            var query = new GetpProductByIdQuery { ProductId = id };
            var product = await _mediotor.SendQueryAsync(query);
            if (product == null)
            {
                return NotFound();
            }
            return RedirectToAction("Index");
        }
        public IActionResult Index()
        {
            try
            {

                _logger.LogInformation("sending test email");
                _emailSender.SendEmail("alamin", "welcome", "this is aura");

                return View();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occered while sending email");
                return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }

        public IActionResult Privacy()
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
