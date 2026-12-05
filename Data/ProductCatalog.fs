
namespace SimpleStoreSimulator.Data

open SimpleStoreSimulator.Models

module ProductCatalog =

    // Store products in an immutable F# list.
    let products: Product list =
        [
            {
                Name = "Laptop"
                Price = 25000m
                Description = "High performance laptop for work and study."
            }

            {
                Name = "Wireless Mouse"
                Price = 450m
                Description = "Comfortable wireless mouse."
            }

            {
                Name = "Mechanical Keyboard"
                Price = 1200m
                Description = "Mechanical keyboard with RGB lighting."
            }

            {
                Name = "Headphones"
                Price = 850m
                Description = "High quality headphones with clear sound."
            }

            {
                Name = "Smartphone"
                Price = 18000m
                Description = "Modern smartphone with excellent camera."
            }

            {
                Name = "Monitor"
                Price = 6500m
                Description = "24-inch Full HD monitor."
            }

            {
                Name = "USB Flash Drive"
                Price = 300m
                Description = "64GB USB flash drive."
            }

            {
                Name = "Webcam"
                Price = 950m
                Description = "HD webcam for online meetings."
            }
        ]

    // Return all available products.
    let getAllProducts () =
        products

    // Search for a product by its name.
    let findProductByName (name: string) =
        products
        |> List.tryFind (fun product ->
            product.Name.Equals(
                name,
                System.StringComparison.OrdinalIgnoreCase
            )
        )
