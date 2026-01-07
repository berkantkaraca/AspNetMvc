


using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Shared;
using MVC_DataTransfer.Models.Enums;

namespace MVC_DataTransfer.Repositories.Abstracts
{
    public interface IRepository<T> where T : class
    {

        public Task<List<T>> GetAll();
        public Task<DataStatusMessage> CreateAsync(T entity);
    }
}
