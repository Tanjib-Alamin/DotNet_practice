using Cortex.Mediator.Commands;
using Demo.Application.Contracts;
using Demo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Application.Features.ProductManagement.Commands
{
    public class ProductAddCommandHandler : ICommandHandler<ProductAddCommand, Product>
    {
        private readonly IApplicationUnitOfWork _applicationUnitofwork;

        public ProductAddCommandHandler(IApplicationUnitOfWork applicationUnitofwork)
        {
            _applicationUnitofwork = applicationUnitofwork;
        }
        public async Task<Product> Handle(ProductAddCommand command, CancellationToken cancellationToken)
        {
            await _applicationUnitofwork.Products.AddAsync(command.product, cancellationToken);
            await _applicationUnitofwork.SaveAsync(cancellationToken);
            return command.product;
        }
    }
}
