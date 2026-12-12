
#load "Models/Product.fs"
#load "Data/ProductCatalog.fs"
#load "Logic/Cart.fs"

open SimpleStoreSimulator.Logic
open SimpleStoreSimulator.Data

printfn "===== SHOPPING CART TEST ====="

// Test 1: Empty cart
let cart1 = Cart.emptyCart
printfn "Test 1 - Empty Cart: %A" cart1

// Test 2: Add Laptop
let cart2 =
    match Cart.addProduct "Laptop" cart1 with
    | Ok updatedCart -> updatedCart
    | Error message -> failwith message

printfn "Test 2 - Add Laptop: %A" cart2

// Test 3: Add Wireless Mouse
let cart3 =
    match Cart.addProduct "Wireless Mouse" cart2 with
    | Ok updatedCart -> updatedCart
    | Error message -> failwith message

printfn "Test 3 - Add Mouse: %A" cart3

// Test 4: Calculate total
let total = Cart.calculateTotal cart3
printfn "Test 4 - Total Price: %M" total

// Test 5: Remove Laptop
let cart4 =
    match Cart.removeProduct "Laptop" cart3 with
    | Ok updatedCart -> updatedCart
    | Error message -> failwith message

printfn "Test 5 - Remove Laptop: %A" cart4

// Test 6: Check updated total
let newTotal = Cart.calculateTotal cart4
printfn "Test 6 - New Total: %M" newTotal

// Test 7: Invalid product
match Cart.addProduct "PlayStation" cart4 with
| Ok _ -> failwith "Unexpected success!"
| Error message -> printfn "Test 7 - Invalid Product: %s" message

// Test 8: Original cart remains unchanged
printfn "Test 8 - Original Cart: %A" cart3

printfn "===== ALL TESTS COMPLETED ====="
