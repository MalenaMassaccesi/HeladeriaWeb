using Heladeria.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heladeria.Entities
{
    public class PostreHelado : IEntidad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
    }
}
