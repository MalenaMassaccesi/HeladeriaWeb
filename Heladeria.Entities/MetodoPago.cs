using Heladeria.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heladeria.Entities
{
    public class MetodoPago : IEntidad
    {
        public MetodoPago()
        {
            Pedidos = new List<Pedido>();
        }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public virtual ICollection<Pedido> Pedidos { get; set; }
    }
}
