
# Product Management System

A simple ASP.NET Core application (MVC with Razor views) for managing products, categories, subcategories, product descriptions, and PDFs. Targets .NET 8.

## Features

- Product CRUD with image and PDF uploads
- Category and SubCategory selection (supports multi-select for subcategories)
- Dynamic product descriptions (client-side JS adds/removes Description rows)
- Server-side EF Core-backed data storage with migrations

## Tech stack

- .NET 8
- ASP.NET Core MVC with Razor views
- Entity Framework Core
- Plain JavaScript (see `wwwroot/js/Product.js`)

## Prerequisites

- .NET 8 SDK installed (https://dotnet.microsoft.com)
- SQL Server / LocalDB (or change connection string to use SQLite/Postgres)
- Recommended: Visual Studio 2022/2023 with ASP.NET workloads

## Getting started (development)

1. Clone the repository

   git clone <repo-url>
   cd ProductManagementSystem

2. Restore packages

   dotnet restore

3. Configure connection string

Update `appsettings.json` (or use secrets) to point to your database. Example:

   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProductManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true"
     }
   }

4. Apply migrations

   Using CLI:

   dotnet ef database update

Or via Package Manager Console in Visual Studio:

   Add-Migration Initial
   Update-Database

5. Run the app

- From terminal: `dotnet run`
- From Visual Studio: press F5 or use __Debug > Start Debugging__

6. Open in browser

Navigate to `https://localhost:5001` (or the URL shown in the console). The `Product` controller's `Index` view contains the product management UI.

## Project structure (important files)

- `Controllers/ProductController.cs` - Controller handling product CRUD and form posts
- `Views/Product/Index.cshtml` - Main UI for adding and listing products (Razor view)
- `ViewModels/ProductVM.cs` - View model used by the Index view
- `Models/` - Entity models (Product, Category, SubCategory, ProductPdf, ProductDescription)
- `Data/ApplicationDbContext.cs` - EF Core DbContext and DbSets
- `wwwroot/js/Product.js` - Client-side JS used to dynamically add/remove Description and PDF rows

## Model-binding notes and gotchas

- `ProductVM.CategoryId` is a non-nullable `int`. The HTML `<select>` must post a numeric value (use `0` or a valid Id) for the empty option. Using tag helpers or `Html.DropDownListFor` is recommended to avoid model-binding issues.

  Example (recommended):
  <select asp-for="CategoryId" asp-items="@(new SelectList(Model.Categories, "Id", "Name"))">
      <option value="0">Select Option</option>
  </select>

- Multi-select binding for subcategories uses `List<int> SelectedSubCategoryIds` on the `ProductVM`. Ensure the `<select>` has `multiple` and the correct `name` attribute (e.g., `SelectedSubCategoryIds`).

- Dynamic collections (Descriptions and Pdfs) are posted using indexed names like `Descriptions[0].Title`, `Descriptions[0].Heading`, `Pdfs[0].Heading`. The server-side VM contains `List<ProductDescriptionVM> Descriptions` and `List<ProductPdfVM> Pdfs` to bind these.

- File uploads: `ProductImage1` is an `IFormFile` on the view model. For multiple PDF uploads, the view uses fields like `Pdfs[0].File` (input type=file). Controller code should read files from the VM and save to disk or blob storage.

## Database and migrations

This project uses EF Core. Typical workflow:

- Create a migration:

  dotnet ef migrations add AddInitialEntities

- Apply migrations:

  dotnet ef database update

DbContext is in `Data/ApplicationDbContext.cs`.

## Testing

No automated tests are included. Add an xUnit/NUnit test project and reference the main project to unit-test controllers and services.

## Coding standards

This repository includes an `.editorconfig` and `CONTRIBUTING.md` (to be created) that define coding conventions and commit guidelines. Please follow those rules when contributing.

## Contributing

1. Fork the repo
2. Create a feature branch
3. Follow formatting rules defined by `.editorconfig`
4. Run the app and ensure nothing breaks
5. Open a PR with a clear description and testing steps

## License

Specify a license (e.g., MIT) in a `LICENSE` file. If this is internal, state the internal usage guidelines here.

## Maintainer / Contact

- Maintainer: Project Team
- For questions, open an issue in the repository.

### Changes Made:
- Added code formatting for commands and JSON snippets for better readability.
- Ensured consistent formatting throughout the document.
- Clarified instructions and added missing code blocks where necessary.
- Preserved the original structure and information while enhancing clarity and coherence.