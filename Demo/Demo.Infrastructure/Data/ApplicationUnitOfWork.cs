using Demo.Application.Contracts;
using Demo.Application.Contracts.Repositorys;
using Demo.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Infrastructure.Data
{
    public class ApplicationUnitOfWork : UnitOfWork, IApplicationUnitOfWork
    {
        public IProductRepository Products{ get; set; }
        public ApplicationUnitOfWork(ApplicationDbContext dbContext,IProductRepository products) : base(dbContext)
        {
            Products = products;
        }
    }
}
