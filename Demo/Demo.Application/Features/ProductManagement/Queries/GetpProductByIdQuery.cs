using Cortex.Mediator.Queries;
using Demo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Application.Features.ProductManagement.Queries
{
    public class GetpProductByIdQuery:IQuery<Product?>
    {
        public Guid ProductId { get; set; }
    }
}
