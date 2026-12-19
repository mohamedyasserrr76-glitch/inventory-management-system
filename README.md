# Inventory Management System (C#)

A console inventory management system written in C#. It keeps a list of products, tracks every change to their stock, and reports on the warehouse from a text menu.

This was a university course project built by four students.

## What it does

- **Add and remove products.** Each product has an ID, name, price, quantity and a minimum stock level. Two kinds are supported: `PerishableProduct`, which carries an expiry date and can report whether it has expired, and `NonPerishableProduct`.
- **Search** by product ID or by name.
- **Update stock.** Increase or decrease the quantity of a product. The system refuses to remove more than is in stock.
- **Low stock alerts.** Any product at or below its minimum stock level is flagged, both when its quantity changes and from the dedicated alert option.
- **Stock history.** Every add, remove, increase, decrease and update is written to a `StockRecord` with the product, the action, the quantity changed and a timestamp.
- **Reports.** A full stock report listing every product, and a stock history report listing every recorded movement.

## Build and run

You need the .NET SDK 8.0 or newer.

```bash
dotnet run
```

Or, to build first and run the produced binary:

```bash
dotnet build
dotnet bin/Debug/net8.0/InventoryManagement.dll
```

The program clears the screen between actions, so run it in a normal terminal.

## Using it

Start the program and pick a number from the menu:

```
================================
     INVENTORY MANAGEMENT
================================
1. Add Product
2. Remove Product
3. Search Product
4. Display All Products
5. Update Stock
6. Low Stock Alert
7. Stock Report
8. Stock History
9. Exit
```

Adding a product asks for its details and then for its type. If you choose a perishable product, it also asks for an expiry date in your local date format (for example `2027-03-31`).

## Project layout

```
InventoryManagement.csproj
InventoryManagement.cs   the whole program
README.md
```

The program is one file, split into the classes below.

| Class | Responsibility |
| --- | --- |
| `Product` (abstract) | Shared product data and stock logic |
| `PerishableProduct` | Product with an expiry date |
| `NonPerishableProduct` | Product without one |
| `Warehouse` | Holds the products and the stock records; add, remove, search, update stock |
| `StockManager` | Applies stock movements and writes a record for each one |
| `StockRecord` | One movement: product, action, quantity changed, date |
| `InventoryReport` | Prints the full stock report and the stock history |
| `Program` | The console menu that ties it together |

## How it works

`Warehouse` keeps the products in a fixed-size array, with a separate count, and the same for `StockRecord`. Adding or removing a product shifts the array and updates the count. Stock changes go through `StockManager`, which checks the request, changes the product's quantity and appends a `StockRecord`. `InventoryReport` only reads: it walks the arrays and prints them, so printing and changing stock stay separate.

## Team

Built by four students, each owning a part of the system:

- **Ahmed Elsayed** - the `Product` classes (`Product`, `PerishableProduct`, `NonPerishableProduct`)
- **Mahmoud Eslam** - `Warehouse`
- **Mohamed Yasser** - `StockRecord` and `InventoryReport`
- **Mohamed Nabil** - `StockManager`

The code is kept in the single file it was written in, with each student's section marked by a comment.

## License

MIT. See [LICENSE](LICENSE).
