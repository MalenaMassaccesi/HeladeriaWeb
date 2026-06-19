using Heladeria.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Heladeria.Entities
{
    public class EnvaseTopping : IEntidad
    {
        public int Id { get; set; }
        public int DetallePedidoId { get; set; }
        [ForeignKey(nameof(DetallePedidoId))]
        public virtual DetallePedido DetallePedido { get; set; }
        public int ToppingId { get; set; }
        [ForeignKey(nameof(ToppingId))]
        public virtual Topping Topping { get; set; }
    }
}
