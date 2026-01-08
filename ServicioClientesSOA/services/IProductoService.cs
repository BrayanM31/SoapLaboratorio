using CoreWCF;
using ServicioClientesSOA.Models;
using System.Collections.Generic;

[ServiceContract]
public interface IProductoService
{
    [OperationContract]
    List<Producto> Listar();

    [OperationContract]
    void Crear(Producto producto);

    [OperationContract]
    void Actualizar(Producto producto);

    [OperationContract]
    void Eliminar(int id);
}
