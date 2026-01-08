using ServicioClientesSOA.Models;
using System.Collections.Generic;
using ServicioClientesSOA.Data;
using System.Linq;

public class TipoProductoService : ITipoProductoService
{
    private readonly AppDbContext _context;

    public TipoProductoService(AppDbContext context)
    {
        _context = context;
    }

    public List<TipoProducto> Listar()
    {
        return _context.TipoProductos.ToList();
    }

    public void Crear(TipoProducto tipo)
    {
        _context.TipoProductos.Add(tipo);
        _context.SaveChanges();
    }

    public void Actualizar(TipoProducto tipo)
    {
        _context.TipoProductos.Update(tipo);
        _context.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var tipo = _context.TipoProductos.Find(id);
        if (tipo != null)
        {
            _context.TipoProductos.Remove(tipo);
            _context.SaveChanges();
        }
    }
}