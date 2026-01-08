using System.Collections.Generic;
using ServicioClientesSOA.Models;
using ServicioClientesSOA.Data;

namespace ServicioClientesSOA.Services
{
    public class ClienteService : IClienteService

    {
        private readonly AppDbContext _context;

        public ClienteService(AppDbContext context)
        {
            _context = context;
        }

        public List<Cliente> ListarClientes()
        {
            return _context.Clientes.ToList();
        }

        public void InsertarCliente(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
        }

        public void ActualizarCliente(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            _context.SaveChanges();
        }

        public void EliminarCliente(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                _context.SaveChanges();
            }
        }
    }
}