using Heladeria.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heladeria.Entities
{
    public class GustoHelado : IEntidad
    {
        public GustoHelado()
        {
            Detalles = new List<DetallePedido>();
        }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual ICollection<DetallePedido> Detalles { get; set; }
    }
}
