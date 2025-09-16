Ejercicio 1 — Mini-tienda: inventario y compras

Planteamiento general (qué debes hacer)
Crea una pequeña app de consola que gestione un inventario de productos y permita al usuario comprar uno o varios productos. Debe usar una clase Product, una List<Product> para el inventario, y un array para las categorías disponibles. El usuario podrá: ver productos, buscar por nombre (case-insensitive), comprar unidades (validar stock), y ver un historial de compras con totales.

Requisitos mínimos

Clase Product con Name (string), Price (double) y Stock (int).

Inventario: List<Product> con al menos 4 productos.

Categorías definidas en un string[] categories = { "comida", "accesorios", ... } (práctica de array).

Menú con opciones: listar productos, buscar y comprar, ver historial, salir.

Historial: guarda cada compra (producto, unidades, subtotal) en una List<Sale> o en dos listas (nombres y totales).

Validaciones: entrada numérica con int.TryParse/double.TryParse, no comprar más que el stock, manejar entradas vacías.

Ejemplo de flujo esperado

```
1) Listar productos
2) Buscar y comprar
3) Ver historial
4) Salir
> 2
Ingrese nombre del producto: trident
Producto encontrado: Trident - $700.00 - stock: 40
¿Cuántas unidades? 3
Compra registrada: Trident x3 - subtotal $2100.00
¿Desea seguir comprando? (s/n): n


Explicación paso a paso (guía)

Define la clase Product:

public class Product {
    public string Name { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
}


Crea el inventario (List):

List<Product> inventory = new List<Product> {
    new Product { Name="Alfajor", Price=2500, Stock=55 },
    ...
};


Define categorías con un array (práctica de array):

string[] categories = { "comida", "bebidas", "accesorios", "higiene" };


Menu principal (bucle while): muestra opciones y lee la elección del usuario. Usa int.TryParse para validar.

Listar productos: recorre inventory con foreach e imprime índice, nombre, precio y stock.

Buscar producto: pide un nombre, usa inventory.FirstOrDefault(p => p.Name.Equals(input, StringComparison.OrdinalIgnoreCase)) o un bucle for para practicar.

Comprar unidades:

Pide unidades. Usa int.TryParse.

Comprueba units > 0 && units <= product.Stock.

Si OK: product.Stock -= units; subtotal = units * product.Price;

Guarda en historial: crea clase Sale { public string ProductName; public int Units; public double Subtotal; } y List<Sale> history.

Mostrar historial: recorre history y además suma totales con history.Sum(s => s.Subtotal) (requiere using System.Linq;) o con un foreach.

Robustez: si el usuario pone Enter vacío, usa ?.Trim() / null check; normaliza respuestas (ToLower().Trim()).

Extras sugeridos: permitir comprar varios productos en una sola sesión, mostrar stock 0 como “agotado”, validar precios positivos.
```
