using OrderApi.Models;

namespace OrderApi.Services;

public interface ICarritoService
{
    List<Carrito> GetAll();

    Carrito? GetById(int id);

    Carrito Create(Carrito carro);
}
