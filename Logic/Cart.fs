
namespace SimpleStoreSimulator.Logic

open System
open SimpleStoreSimulator.Data

module Cart =

    // The shopping cart stores product names only.
    type ShoppingCart = string list

    // Create an empty shopping cart.
    let emptyCart: ShoppingCart = []

    // Add a product if it exists in the catalog.
    let addProduct (productName: string) (cart: ShoppingCart) =
        match ProductCatalog.findProductByName productName with
        | Some product ->
            Ok (cart @ [product.Name])
        | None ->
            Error "Product not found in the store."
