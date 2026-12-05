namespace SimpleStoreSimulator.UI

open System
open System.Drawing
open System.Windows.Forms
open SimpleStoreSimulator.Data
open SimpleStoreSimulator.Logic
open SimpleStoreSimulator.Models

module MainForm =

    let create () =

        let mutable currentCart = Cart.emptyCart

        let purple = Color.FromArgb(109, 75, 220)
        let dark = Color.FromArgb(30, 30, 48)
        let background = Color.FromArgb(247, 247, 252)
        let muted = Color.FromArgb(120, 120, 140)

        let form = new Form()
        form.Text <- "Simple Store | Online Shopping"
        form.Size <- Size(1250, 820)
        form.MinimumSize <- Size(1050, 700)
        form.StartPosition <- FormStartPosition.CenterScreen
        form.BackColor <- background
        form.Font <- new Font("Segoe UI", 10.0f)

        // Header
        let header = new Panel()
        header.Dock <- DockStyle.Top
        header.Height <- 100
        header.BackColor <- Color.White
        header.Padding <- Padding(25, 10, 25, 10)

        let logo = new Label()
        logo.Text <- "SIMPLE STORE"
        logo.Font <- new Font("Segoe UI", 23.0f, FontStyle.Bold)
        logo.ForeColor <- purple
        logo.AutoSize <- true
        logo.Location <- Point(25, 15)

        let tagline = new Label()
        tagline.Text <- "Discover products you love."
        tagline.Font <- new Font("Segoe UI", 9.0f)
        tagline.ForeColor <- muted
        tagline.AutoSize <- true
        tagline.Location <- Point(29, 55)

        let headerCart = new Label()
        headerCart.Text <- "MY SHOPPING CART"
        headerCart.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
        headerCart.ForeColor <- dark
        headerCart.AutoSize <- true
        headerCart.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right
        headerCart.Location <- Point(1000, 38)

        header.Controls.Add(logo)
        header.Controls.Add(tagline)
        header.Controls.Add(headerCart)

        // Main content and product browsing area
        let content = new Panel()
        content.Dock <- DockStyle.Fill
        content.Padding <- Padding(22)

        let productsPanel = new Panel()
        productsPanel.Dock <- DockStyle.Fill
        productsPanel.Padding <- Padding(10)

        let productsTitle = new Label()
        productsTitle.Text <- "Explore Products"
        productsTitle.Font <- new Font("Segoe UI", 21.0f, FontStyle.Bold)
        productsTitle.ForeColor <- dark
        productsTitle.Dock <- DockStyle.Top
        productsTitle.Height <- 48

        let productsSubtitle = new Label()
        productsSubtitle.Text <- "Find the perfect products for your needs."
        productsSubtitle.Font <- new Font("Segoe UI", 9.5f)
        productsSubtitle.ForeColor <- muted
        productsSubtitle.Dock <- DockStyle.Top
        productsSubtitle.Height <- 30

        let searchPanel = new Panel()
        searchPanel.Dock <- DockStyle.Top
        searchPanel.Height <- 55
        searchPanel.Padding <- Padding(0, 5, 10, 5)

        let searchBox = new TextBox()
        searchBox.Dock <- DockStyle.Fill
        searchBox.Font <- new Font("Segoe UI", 11.0f)
        searchBox.BorderStyle <- BorderStyle.FixedSingle
        searchBox.PlaceholderText <- "Search for a product..."
        searchPanel.Controls.Add(searchBox)

        let productsList = new FlowLayoutPanel()
        productsList.Dock <- DockStyle.Fill
        productsList.AutoScroll <- true
        productsList.WrapContents <- true
        productsList.FlowDirection <- FlowDirection.LeftToRight
        productsList.BackColor <- background
        productsList.Padding <- Padding(0, 10, 0, 10)

        productsPanel.Controls.Add(productsList)
        productsPanel.Controls.Add(searchPanel)
        productsPanel.Controls.Add(productsSubtitle)
        productsPanel.Controls.Add(productsTitle)

        // Cart controls are created and maintained by the CartView module.
        let cartView = CartView.create purple dark muted

        let refreshCart () =
            CartView.refresh cartView currentCart

        let showMessage (message: string) (title: string) (icon: MessageBoxIcon) =
            MessageBox.Show(
                message,
                title,
                MessageBoxButtons.OK,
                icon
            ) |> ignore

        let addProductToCart productName =
            match Cart.addProduct productName currentCart with
            | Ok updatedCart ->
                currentCart <- updatedCart
                refreshCart ()
            | Error message ->
                showMessage message "Store" MessageBoxIcon.Warning

        // Product cards are created by the ProductCard module.
        let createProductCard (product: Product) =
            ProductCard.create
                product
                AppContext.BaseDirectory
                purple
                dark
                muted
                addProductToCart

        let renderProducts (searchText: string) =
            productsList.SuspendLayout()
            productsList.Controls.Clear()

            ProductCatalog.getAllProducts ()
            |> List.filter (fun product ->
                product.Name.Contains(
                    searchText.Trim(),
                    StringComparison.OrdinalIgnoreCase
                )
            )
            |> List.iter (fun product ->
                productsList.Controls.Add(createProductCard product)
            )

            productsList.ResumeLayout()

        searchBox.TextChanged.Add(fun _ ->
            renderProducts searchBox.Text
        )

        // Add one more copy of the selected product in the cart.
        cartView.AddButton.Click.Add(fun _ ->
            if cartView.Items.SelectedIndex < 0 then
                showMessage
                    "Please select a product from your cart first."
                    "Shopping Cart"
                    MessageBoxIcon.Information
            else
                let selectedIndex = cartView.Items.SelectedIndex
                let selectedName =
                    currentCart
                    |> List.distinct
                    |> List.item selectedIndex

                addProductToCart selectedName
                cartView.Items.SelectedIndex <- selectedIndex
        )

        // Remove one copy of the selected product from the cart.
        cartView.RemoveButton.Click.Add(fun _ ->
            if cartView.Items.SelectedIndex < 0 then
                showMessage
                    "Please select a product to remove."
                    "Shopping Cart"
                    MessageBoxIcon.Information
            else
                let selectedIndex = cartView.Items.SelectedIndex
                let selectedName =
                    currentCart
                    |> List.distinct
                    |> List.item selectedIndex

                match Cart.removeProduct selectedName currentCart with
                | Ok updatedCart ->
                    currentCart <- updatedCart
                    refreshCart ()

                    if cartView.Items.Items.Count > 0 then
                        cartView.Items.SelectedIndex <-
                            min selectedIndex (cartView.Items.Items.Count - 1)
                | Error message ->
                    showMessage message "Shopping Cart" MessageBoxIcon.Warning
        )

        // Complete checkout and clear the cart after confirmation.
        cartView.CheckoutButton.Click.Add(fun _ ->
            match currentCart with
            | [] ->
                showMessage
                    "Your shopping cart is empty!"
                    "Checkout"
                    MessageBoxIcon.Warning
            | products ->
                let total = Cart.calculateTotal products
                let itemCount = List.length products

                let productSummary =
                    products
                    |> List.distinct
                    |> List.map (fun name ->
                        let quantity =
                            products
                            |> List.filter (fun item ->
                                String.Equals(item, name, StringComparison.OrdinalIgnoreCase)
                            )
                            |> List.length

                        sprintf "  - %s x%d" name quantity
                    )
                    |> String.concat Environment.NewLine

                let message =
                    sprintf
                        "ORDER COMPLETED SUCCESSFULLY!\n\nProducts:\n%s\n\nItems: %d\nTotal: %.2f EGP"
                        productSummary
                        itemCount
                        total

                showMessage message "Checkout Summary" MessageBoxIcon.Information
                currentCart <- Cart.emptyCart
                refreshCart ()
        )

        content.Controls.Add(productsPanel)
        content.Controls.Add(cartView.Panel)

        form.Controls.Add(content)
        form.Controls.Add(header)

        renderProducts ""
        refreshCart ()

        form
