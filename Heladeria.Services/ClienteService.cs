using Heladeria.Abstractions;
using System;

namespace Heladeria.Services
{
    public interface IClienteService
    {
        string ObtenerNombreCompleto(string nombre, string apellido);
    }

    public class ClienteService : IClienteService
    {
        public string ObtenerNombreCompleto(string nombre, string apellido)
        {
            return string.Join(" ", nombre, apellido);

        }
    }
}