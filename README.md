# Products app

A small ASP.NET Web API 2 application on .NET Framework 4.8.1, with a plain JavaScript page that lists
products and looks one up by id. It started from Microsoft's Web API tutorial and was later moved from
.NET Framework 4.7.1.

`Models/` also holds three small coding exercises with tests: a train you can add wagons to from either end,
finding two numbers that add up to a total, and an account with an overdraft limit.

## Endpoints

- `GET /api/products` lists all products.
- `GET /api/products/{id}` returns one product, or 404.

## Run it

You need Windows, Visual Studio 2022 with the web workload, and the .NET Framework 4.8.1 Developer Pack.
Open `ProductsApiExercises.sln`, start the `ProductsApp` project, and run the tests from Test Explorer.

## License

View-only: you may read this code, but not use it without permission. See [LICENSE](LICENSE).
