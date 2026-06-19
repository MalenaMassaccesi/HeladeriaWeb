using System;
using System.Collections.Generic;
using System.Text;

namespace Heladeria.Abstractions
{
    public interface IDbContext<T> : IDbOperation<T> where T : class, IEntidad
    {
    }
}
