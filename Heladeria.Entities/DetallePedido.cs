using Heladeria.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Heladeria.Entities
{
    public class DetallePedido : IEntidad
    {
        public DetallePedido()
        {
            EnvasesToppings = new List<EnvaseTopping>();
        }
        public int Id { get; set; }
        public int Cantidad { get; set; }
       
        public int PedidoId { get; set; }
        [ForeignKey(nameof(PedidoId))]
        public virtual Pedido Pedido { get; set; }

        public int GustoHeladoId { get; set; }
        [ForeignKey(nameof(GustoHeladoId))]
        public virtual GustoHelado GustoHelado { get; set; }

        public int EnvaseId { get; set; }

        [ForeignKey(nameof(EnvaseId))]
        public virtual Envase Envase { get; set; }

        public virtual ICollection<EnvaseTopping> EnvasesToppings { get; set; }
    }
}
