# Progress Report: WarehouseSearchSystem

Subject area: Tableware and Household Goods Warehouse
Course: EPAM .NET Fundamentals (SE1142_FP)

| # | Stage | Start date | End date | Comment |
| --- | --- | --- | --- | --- |
| 1 | Task Clarification | 2026-11-19 | 2026-11-19 | Task reviewed; data file format and official command list still unknown |
| 2 | Analysis | 2026-11-20 | | MVP: find by category, all with sort, exit. Extra: price range, ID search |
| 3 | Use Cases | 2026-11-20 | | Start, find category, all (id/name/price), exit, wrong commands |
| 4 | Search for Solutions | 2026-11-19 | 2026-11-19 | Layered architecture chosen; seven projects created with references |
| 5 | Software Development | 2026-11-19 | | Domain, DAL, Service, Controller, View, Main done; ProductCsvSource reads Resources/products.csv |
| 6 | Development Completion | | | |
| 7 | Presentation | | | |

## Use cases

- Start: program shows name, version, date, developer info and menu.
- Find by category: `find category dishes` shows matching products; no match shows "No products found."
- All products: `all` (sorted by ID), `all name`, `all price` show the full list in the chosen order.
- Exit: `exit` closes the program.
- Wrong input: unknown command or sort option shows a clear error message.

## Tests

- Service tests: 7 tests (GetAll, FindById, FindByCategory, FindByPriceRange, errors).
- Controller tests: 6 tests (parsing, find, exit, unknown command).
- DAL tests: 3 tests (valid line, invalid price, wrong column count).
- All 17 tests pass.

## Known issues

- Data file format (separator, columns, header) not confirmed from the official sample file. Current format is provisional.
- Search by name and price range is not yet available from the console.
- Sample data is in `Resources/products.csv`, a provisional file.