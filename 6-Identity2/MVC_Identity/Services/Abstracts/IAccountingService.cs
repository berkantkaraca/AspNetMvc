using MVC_Identity.Models.ViewModels;

namespace MVC_Identity.Services.Abstracts
{
    public interface IAccountingService
    {
        public AccountingVM GetMonthlySales();
    }
}
