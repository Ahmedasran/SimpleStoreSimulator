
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

    // Remove the first matching product from the cart.
    let rec private removeFirst
        (productName: string)
        (cart: ShoppingCart) =

        match cart with
        | [] ->
            None

        | current :: remaining
            when String.Equals(
                current,
                productName,
                StringComparison.OrdinalIgnoreCase
            ) ->
            Some remaining

        | current :: remaining ->
            match removeFirst productName remaining with
            | Some updatedCart ->
                Some (current :: updatedCart)

            | None ->
                None

    // Remove one occurrence of a product.
    let removeProduct (productName: string) (cart: ShoppingCart) =
        match removeFirst productName cart with
        | Some updatedCart ->
            Ok updatedCart
        | None ->
            Error "Product is not in the shopping cart."

    // View cart contents.
    let viewCart (cart: ShoppingCart) =
        cart

    // Calculate total price.
    let calculateTotal (cart: ShoppingCart) =
        cart
        |> List.sumBy (fun productName ->
            match ProductCatalog.findProductByName productName with
            | Some product -> product.Price
            | None -> 0m
        )
