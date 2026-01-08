using CoreWCF;
using ServicioClientesSOA.Models;
using System.Collections.Generic;

[ServiceContract]
public interface ITipoProductoService
{
    [OperationContract]
    List<TipoProducto> Listar();

    [OperationContract]
    void Crear(TipoProducto tipo);

    [OperationContract]
    void Actualizar(TipoProducto tipo);

    [OperationContract]
    void Eliminar(int id);
}
