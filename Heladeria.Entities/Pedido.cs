using Heladeria.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Heladeria.Entities
{
    public class Pedido : IEntidad
    {
        public Pedido()
        {
            Detalles = new List<DetallePedido>();
        }
        public int Id { get; set; }
        public int ClienteId { get; set; }
        [ForeignKey(nameof(ClienteId))]
        public virtual Cliente Cliente { get; set; }
        public decimal Total { get; set; }
        public int MetodoPagoId { get; set; }
        [ForeignKey(nameof(MetodoPagoId))]
        public virtual MetodoPago MetodoPago { get; set; }
        public int? PromocionId { get; set; }
        [ForeignKey(nameof(PromocionId))]
        public virtual Promocion Promocion { get; set; }
        public DateTime Fecha {  get; set; }
        public virtual ICollection<DetallePedido> Detalles { get; set; }
    }
}
