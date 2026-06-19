using Heladeria.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heladeria.Entities
{
    public class Topping:IEntidad
    {
        public Topping()
        {
            EnvasesToppings = new List<EnvaseTopping>();
        }
        public int Id { get; set; }
        public string Nombre {  get; set; }
        public decimal PrecioExtra {  get; set; }
        public virtual ICollection<EnvaseTopping> EnvasesToppings { get; set; }
    }
}
