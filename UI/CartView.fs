namespace SimpleStoreSimulator.UI

open System
open System.Drawing
open System.Windows.Forms
open SimpleStoreSimulator.Data
open SimpleStoreSimulator.Logic

type CartControls =
    {
        Panel: Panel
        Items: ListBox
        CountLabel: Label
        TotalLabel: Label
        AddButton: Button
        RemoveButton: Button
        CheckoutButton: Button
    }

module CartView =

    let create (purple: Color) (dark: Color) (muted: Color) : CartControls =

        let cartPanel = new Panel()
        cartPanel.Dock <- DockStyle.Right
        cartPanel.Width <- 340
        cartPanel.BackColor <- Color.White
        cartPanel.Padding <- Padding(16)

        let cartTitle = new Label()
        cartTitle.Text <- "Your Cart"
        cartTitle.Font <- new Font("Segoe UI", 19.0f, FontStyle.Bold)
        cartTitle.ForeColor <- dark
        cartTitle.Dock <- DockStyle.Top
        cartTitle.Height <- 50

        let cartCount = new Label()
        cartCount.Text <- "0 items · 0 products"
        cartCount.ForeColor <- muted
        cartCount.Font <- new Font("Segoe UI", 9.0f)
        cartCount.Dock <- DockStyle.Top
        cartCount.Height <- 30

        let cartList = new ListBox()
        cartList.Dock <- DockStyle.Fill
        cartList.Font <- new Font("Segoe UI", 10.0f)
        cartList.BorderStyle <- BorderStyle.None
        cartList.BackColor <- Color.FromArgb(250, 250, 253)
        cartList.IntegralHeight <- false

        let totalLabel = new Label()
        totalLabel.Text <- "Total: 0.00 EGP"
        totalLabel.Dock <- DockStyle.Bottom
        totalLabel.Height <- 55
        totalLabel.Font <- new Font("Segoe UI", 15.0f, FontStyle.Bold)
        totalLabel.ForeColor <- purple
        totalLabel.TextAlign <- ContentAlignment.MiddleLeft

        let addButton = new Button()
        addButton.Text <- "+ Add One"
        addButton.Dock <- DockStyle.Bottom
        addButton.Height <- 42
        addButton.BackColor <- Color.FromArgb(235, 230, 255)
        addButton.ForeColor <- purple
        addButton.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
        addButton.FlatStyle <- FlatStyle.Flat
        addButton.FlatAppearance.BorderSize <- 0
        addButton.Cursor <- Cursors.Hand

        let removeButton = new Button()
        removeButton.Text <- "− Remove One"
        removeButton.Dock <- DockStyle.Bottom
        removeButton.Height <- 42
        removeButton.BackColor <- Color.FromArgb(255, 240, 242)
        removeButton.ForeColor <- Color.FromArgb(210, 55, 75)
        removeButton.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
        removeButton.FlatStyle <- FlatStyle.Flat
        removeButton.FlatAppearance.BorderSize <- 0
        removeButton.Cursor <- Cursors.Hand

        let checkoutButton = new Button()
        checkoutButton.Text <- "CHECKOUT  →"
        checkoutButton.Dock <- DockStyle.Bottom
        checkoutButton.Height <- 50
        checkoutButton.BackColor <- purple
        checkoutButton.ForeColor <- Color.White
        checkoutButton.Font <- new Font("Segoe UI", 11.0f, FontStyle.Bold)
        checkoutButton.FlatStyle <- FlatStyle.Flat
        checkoutButton.FlatAppearance.BorderSize <- 0
        checkoutButton.FlatAppearance.MouseOverBackColor <- Color.FromArgb(88, 56, 195)
        checkoutButton.Cursor <- Cursors.Hand

        // Add in this order so the docked controls keep their intended positions.
        cartPanel.Controls.Add(cartList)
        cartPanel.Controls.Add(checkoutButton)
        cartPanel.Controls.Add(removeButton)
        cartPanel.Controls.Add(addButton)
        cartPanel.Controls.Add(totalLabel)
        cartPanel.Controls.Add(cartCount)
        cartPanel.Controls.Add(cartTitle)

        {
            Panel = cartPanel
            Items = cartList
            CountLabel = cartCount
            TotalLabel = totalLabel
            AddButton = addButton
            RemoveButton = removeButton
            CheckoutButton = checkoutButton
        }

    // Render grouped product quantities and recalculate the cart summary.
    let refresh (controls: CartControls) (cart: Cart.ShoppingCart) =
        controls.Items.Items.Clear()

        cart
        |> List.distinct
        |> List.iter (fun productName ->
            match ProductCatalog.findProductByName productName with
            | Some product ->
                let quantity =
                    cart
                    |> List.filter (fun name ->
                        String.Equals(name, productName, StringComparison.OrdinalIgnoreCase)
                    )
                    |> List.length

                controls.Items.Items.Add(
                    sprintf "%s  x%d   |   %.2f EGP each" product.Name quantity product.Price
                ) |> ignore
            | None -> ()
        )

        let total = Cart.calculateTotal cart
        controls.TotalLabel.Text <- sprintf "Total: %.2f EGP" total
        controls.CountLabel.Text <-
            sprintf "%d items · %d products" (List.length cart) controls.Items.Items.Count
