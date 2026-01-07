using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Shared;
using MVC_DataTransfer.Context;
using MVC_DataTransfer.Models.Enums;
using MVC_DataTransfer.Repositories.Abstracts;
using System.Security.Principal;

namespace MVC_DataTransfer.Repositories.Concretes
{
    public class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly MyContext _context;
        protected readonly DbSet<T> _dbSet;
        public BaseRepository(MyContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<DataStatusMessage> CreateAsync(T entity)
        {
            //todo: validation işlemleri Service pattern'de oluşturulmalı.
            if (entity != null)
            {
                _dbSet.Add(entity);
                _context.SaveChanges();
                return DataStatusMessage.Success;
            }
            else
            {
                return DataStatusMessage.Failed;
            }
        }

        public async Task<List<T>> GetAll()
        {
            return await _dbSet.ToListAsync();
        }


       

      
    }
}
