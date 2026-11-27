using Cortex.Mediator.Commands;
using Demo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Demo.Application.Features.ProductManagement.Commands
{
    public class ProductAddCommand: ICommand<Product>
    {
        public Product product { get; set; }
    }
}
