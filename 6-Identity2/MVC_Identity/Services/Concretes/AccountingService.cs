using Microsoft.EntityFrameworkCore;
using MVC_Identity.Models.Context;
using MVC_Identity.Models.ViewModels;
using MVC_Identity.Services.Abstracts;

namespace MVC_Identity.Services.Concretes
{
    public class AccountingService : IAccountingService
    {
        private ProjectContext _context;

        public AccountingService(ProjectContext context)
        {
            _context = context;
        }

        public AccountingVM GetMonthlySales()
        {
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var monthlySales = _context.Orders
                .Where(o => o.OrderDate.Month == currentMonth &&
                            o.OrderDate.Year == currentYear)
                .Sum(o => o.TotalAmount);

            var topProduct = _context.OrderDetails
                .Where(od => od.Order.OrderDate.Month == currentMonth &&
                             od.Order.OrderDate.Year == currentYear)
                .GroupBy(od => od.Product)
                .OrderByDescending(g => g.Sum(x => x.Quantity))
                .Select(g => new
                {
                    ProductName = g.Key.Name,
                    Vat = g.Key.PriceWithVAT
                })
                .FirstOrDefault();

            var model = new AccountingVM
            {
                MonthlySalesTotal = monthlySales,
                TopSellingProductName = topProduct.ProductName,
                TopSellingProductVat = topProduct.Vat
            };

            return model;
        }
    }
}
