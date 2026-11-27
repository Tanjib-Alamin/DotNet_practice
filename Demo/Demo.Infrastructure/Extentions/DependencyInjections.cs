using Demo.Application.Contracts;
using Demo.Application.Contracts.Repositorys;
using Demo.Infrastructure.Data;
using Demo.Infrastructure.Data.Repositorys;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Infrastructure.Extentions
{
    public static class DependencyInjections
    {
        public static void AddDependency(this IServiceCollection service)
        {
               service.AddScoped<IApplicationUnitOfWork,ApplicationUnitOfWork>();
               service.AddScoped<IProductRepository, ProductRepository>();
        }      
    }   
}
