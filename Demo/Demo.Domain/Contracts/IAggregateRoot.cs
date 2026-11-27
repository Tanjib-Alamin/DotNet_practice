using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Domain.Contracts
{
    public interface IAggregateRoot<TKey> where TKey : IComparable<TKey>
    {
        public  TKey Id { get; set; }
    }
}
