using ApplicationLayer.Interfaces.IGenericRepositoryI;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfratructorLayer.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class 
    {
        private readonly AppDbContext _appDbContext;
        private readonly DbSet<T> _dbSet;

        public Task<OperationResult<T>> AddAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public Task<OperationResult<bool>> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<OperationResult<IEnumerable<T>>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<OperationResult<T>> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<OperationResult<T>> UpdateAsync(T entity)
        {
            throw new NotImplementedException();
        }
    }
}
