using Heladeria.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heladeria.Entities
{
    public class Promocion : IEntidad
    {
        public Promocion() 
        {
            Pedidos = new List<Pedido>();
        }
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int PorcentajeDescuento {  get; set; }
        public bool Activa { get; set; }

        public virtual ICollection<Pedido> Pedidos { get; set; }
    }
}
