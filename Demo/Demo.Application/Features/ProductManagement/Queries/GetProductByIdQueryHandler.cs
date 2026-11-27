using Cortex.Mediator.Queries;
using Demo.Application.Contracts;
using Demo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Application.Features.ProductManagement.Queries
{
    public class GetProductByIdQueryHandler : IQueryHandler<GetpProductByIdQuery, Product>
    {
        private readonly IApplicationUnitOfWork _applicationUnitofwork;

        public GetProductByIdQueryHandler(IApplicationUnitOfWork applicationUnitofwork)
        {
            _applicationUnitofwork = applicationUnitofwork;
        }

        public Task<Product?> Handle(GetpProductByIdQuery query, CancellationToken cancellationToken)
        {
            return _applicationUnitofwork.Products.GetByIdAsync(query.ProductId, cancellationToken);
        }
    }
}
