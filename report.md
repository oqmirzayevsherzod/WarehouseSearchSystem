# Progress Report: WarehouseSearchSystem

Subject area: Tableware and Household Goods Warehouse
Course: EPAM .NET Fundamentals (SE1142_FP)

| # | Stage | Start date | End date | Comment |
| --- | --- | --- | --- | --- |
| 1 | Task Clarification | 2026-11-19 | 2026-11-19 | Task reviewed; questions sent to the teacher and answered |
| 2 | Analysis | 2026-11-20 | 2026-11-20 | MVP: find by category, all with sort, exit. Extra: find by id, name and price, help |
| 3 | Use Cases | 2026-11-20 | 2026-11-21 | Start, find (category, id, name, price), all (id, name, price), help, exit, wrong input |
| 4 | Search for Solutions | 2026-11-19 | 2026-11-19 | Layered architecture chosen; seven projects created with references |
| 5 | Software Development | 2026-11-19 | 2026-11-21 | Domain, DAL, Service, Controller, View and Main implemented; CSV data source by default, JSON optional; command dictionary in Controller |
| 6 | Development Completion | 2026-11-21 | 2026-12-01 | Use case check, progress estimate and demo scenario written; GitLab push and review access pending |
| 7 | Presentation | 2026-11-21 | 2026-11-21 | Demo of the program and short explanation of the layers, low coupling and architecture benefits, given to the teacher |

## Use cases

- Start: the program shows its name, version, creation date, developer info and the menu.
- Find by category: `find category dishes` shows matching products as a table with a header.
- Unknown category: `find category foot` shows `Category not supported`.
- Known category with no items: `find category food` shows `No items found`.
- Find by ID: `find id 2` shows one product. No match shows `No products found.`
- Find by name: `find name plate` shows products whose name contains the text, ignoring case. No match shows `No products found.`
- Find by price: `find price 10 50` shows products in the range, borders included. No match shows `No products found.` A minimum greater than the maximum shows an error.
- All products: `all` (sorted by ID), `all name` and `all price` show the full list in the chosen order, as a table with a header.
- Help: `help` shows the list of commands.
- Exit: `exit` closes the program with a goodbye message.
- Wrong input: unknown commands, unknown search types, missing values and invalid numbers show a clear error message. The program keeps running.
- Missing data file: the program shows the file path it tried to read and keeps running.

## Tests

- Service tests: 7 tests (GetAll, FindById, FindByCategory, FindByPriceRange, and the minimum-greater-than-maximum error).
- Controller tests: 10 tests (input parsing, find by category, id, name and price, exit, unknown command, help).
- DAL tests: 10 tests.
  - CSV line parsing: 3 tests (valid line, invalid price, wrong column count).
  - CSV file reading: 4 tests (missing file, header only, valid file with empty lines, bad line).
  - JSON file reading: 3 tests (valid JSON, missing file, invalid JSON).
- Total: 27 tests.

## Ideas worth implementing

- View: `IView` interface, so `Program.cs` depends on the contract, not on the console class.
- View: `help` command, clear error messages with usage examples.
- View: table output with a header row for product lists.
- DAL: JSON data source (`ProductJsonDao`, `ProductJsonDaoFactory`), selected by passing a `.json` file as the program argument.
- Controller: command dictionary. Each command is registered in one place, and the long `if` chain was removed.

## Known issues

- The data file is `Resources/products.csv`: UTF-8, values separated by `;`, columns `Id;Name;Category;Price;Quantity`, first line is a header. The teacher confirmed this format is acceptable. Product IDs must be unique.
- Combined search (for example, category and price together) is not implemented. The teacher confirmed that AND is enough, so this is planned as an extra.
- Other ideas from the list are not implemented: caching, repository and unit of work, DTO, configuration file and DI container.