using Heladeria.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heladeria.Entities
{
    public class Envase : IEntidad
    {
        public Envase()
        {
            Detalles = new List<DetallePedido>();
        }
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio {  get; set; }
        public virtual ICollection<DetallePedido> Detalles { get; set; }
    }
}
