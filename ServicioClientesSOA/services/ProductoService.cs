using ServicioClientesSOA.Models;
using System.Collections.Generic;
using ServicioClientesSOA.Data;
using System.Linq;

public class ProductoService : IProductoService
{
    private readonly AppDbContext _context;

    public ProductoService(AppDbContext context)
    {
        _context = context;
    }

    public List<Producto> Listar()
    {
        return _context.Productos.ToList();
    }

    public void Crear(Producto producto)
    {
        _context.Productos.Add(producto);
        _context.SaveChanges();
    }

    public void Actualizar(Producto producto)
    {
        _context.Productos.Update(producto);
        _context.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var prod = _context.Productos.Find(id);
        if (prod != null)
        {
            _context.Productos.Remove(prod);
            _context.SaveChanges();
        }
    }
}
