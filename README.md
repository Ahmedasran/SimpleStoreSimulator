# Simple Store Simulator

A desktop shopping application built with **F#**, **.NET 10**, and **Windows Forms**.

## Current features

- Browse a product catalog.
- Search products by name.
- Add products to the shopping cart.
- Add another copy of a selected cart product.
- Remove one copy of a selected cart product.
- Display product quantities, item count, and total price.
- Checkout with an order summary.
- Load product photos from the `Assets` folder.

## Requirements

- Windows
- .NET 10 SDK
- Visual Studio Code or Visual Studio

## Run the project

Open PowerShell in the folder containing `SimpleStoreSimulator.fsproj`:

```powershell
dotnet restore
dotnet build
dotnet run
```

## Run the cart logic checks

From the project root:

```powershell
dotnet fsi .\CartTest.fsx
```

## Project structure

```text
SimpleStoreSimulator/
├── Assets/                 # Product images
├── Data/
│   └── ProductCatalog.fs   # In-memory product catalog
├── Logic/
│   └── Cart.fs             # Shopping cart operations
├── Models/
│   └── Product.fs          # Product record
├── UI/
│   ├── ProductCard.fs      # Single product card UI
│   ├── CartView.fs         # Shopping cart sidebar UI
│   └── MainForm.fs         # Main window and event coordination
├── CartTest.fsx            # F# script tests for cart logic
├── Program.fs              # Application entry point
└── SimpleStoreSimulator.fsproj
```

## Suggested division for a 7-person team

Each person owns the files listed below. Do not edit another person's files without coordinating first.

| Member | Responsibility | Main files |
|---|---|---|
| 1 | Product model and data structure | `Models/Product.fs` |
| 2 | Product catalog and product lookup | `Data/ProductCatalog.fs` |
| 3 | Shopping cart functional logic | `Logic/Cart.fs` |
| 4 | Product card presentation and add action | `UI/ProductCard.fs` |
| 5 | Cart sidebar, quantity display, cart controls | `UI/CartView.fs` |
| 6 | Main window, event wiring, integration and project file | `UI/MainForm.fs`, `Program.fs`, `SimpleStoreSimulator.fsproj` |
| 7 | Test cases, documentation, test evidence and acceptance checklist | `CartTest.fsx`, `README.md` |

### Member 7 task checklist

- Test adding a valid product.
- Test adding the same product more than once.
- Test removing one copy when quantity is greater than one.
- Test removing a product that is not in the cart.
- Test adding a product name that does not exist.
- Verify that the original immutable cart remains unchanged.
- Verify the total price for multiple products.
- Capture screenshots of product browsing, cart quantities, and checkout.
- Update this README if the team adds or changes a feature.

## GitHub collaboration workflow

Use one shared GitHub repository and one branch per member.

Suggested branch names:

```text
feature/product-model
feature/product-catalog
feature/cart-logic
feature/product-card
feature/cart-view
feature/main-integration
docs/testing
```

For each task:

```powershell
git checkout main
git pull origin main
git checkout -b feature/your-task
```

After completing the task:

```powershell
dotnet build
git add .
git commit -m "Describe the completed task"
git push -u origin feature/your-task
```

Then open a Pull Request on GitHub. Merge only after reviewing the changes and confirming that the project builds.

### Team rules

1. Do not push directly to `main`.
2. Do not commit `bin/` or `obj/`; these are ignored by `.gitignore`.
3. Only Member 6 should normally edit `SimpleStoreSimulator.fsproj`.
4. Keep the F# compile order in the project file: Model, Data, Logic, UI modules, then Program.
5. Coordinate before changing shared function names or public interfaces.
6. Pull the latest `main` before starting a new task.
