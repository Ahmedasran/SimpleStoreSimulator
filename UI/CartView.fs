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

        // Add in this order so the docked controls keep their intended positions.
        cartPanel.Controls.Add(cartList)
        cartPanel.Controls.Add(totalLabel)
        cartPanel.Controls.Add(cartCount)
        cartPanel.Controls.Add(cartTitle)

        {
            Panel = cartPanel
            Items = cartList
            CountLabel = cartCount
            TotalLabel = totalLabel
        }
