using System.Collections.Generic;
using CoreWCF;
using ServicioClientesSOA.Models;

namespace ServicioClientesSOA.Services
{
    [ServiceContract]
    public interface IClienteService
    {
        [OperationContract]
        List<Cliente> ListarClientes();

        [OperationContract]
        void InsertarCliente(Cliente cliente);

        [OperationContract]
        void ActualizarCliente(Cliente cliente);

        [OperationContract]
        void EliminarCliente(int id);
    }
}
