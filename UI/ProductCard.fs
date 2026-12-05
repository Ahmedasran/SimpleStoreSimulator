namespace SimpleStoreSimulator.UI

open System
open System.IO
open System.Drawing
open System.Windows.Forms
open SimpleStoreSimulator.Models

module ProductCard =

    let private getImageName (productName: string) =
        match productName with
        | "Laptop" -> "laptop.jpg"
        | "Wireless Mouse" -> "mouse.jpg"
        | "Mechanical Keyboard" -> "keyboard.jpg"
        | "Headphones" -> "headphones.jpg"
        | "Smartphone" -> "smartphone.jpg"
        | "Monitor" -> "monitor.jpg"
        | "USB Flash Drive" -> "usb.jpg"
        | "Webcam" -> "webcam.jpg"
        | _ -> ""

    let private loadProductImage (baseDirectory: string) (fileName: string) =
        let imagePath = Path.Combine(baseDirectory, "Assets", fileName)

        if File.Exists(imagePath) then
            use original = Image.FromFile(imagePath)
            Some(new Bitmap(original))
        else
            None

    // Creates one product card. The caller supplies the Add-to-Cart action.
    let create
        (product: Product)
        (baseDirectory: string)
        (purple: Color)
        (dark: Color)
        (muted: Color)
        (onAdd: string -> unit) =

        let card = new Panel()
        card.Size <- Size(235, 300)
        card.Margin <- Padding(10)
        card.BackColor <- Color.White
        card.Padding <- Padding(10)
        card.BorderStyle <- BorderStyle.FixedSingle

        let picture = new PictureBox()
        picture.Location <- Point(10, 10)
        picture.Size <- Size(195, 125)
        picture.SizeMode <- PictureBoxSizeMode.Zoom
        picture.BackColor <- Color.FromArgb(248, 248, 252)

        let imageName = getImageName product.Name
        if imageName <> "" then
            match loadProductImage baseDirectory imageName with
            | Some image -> picture.Image <- image
            | None -> ()

        let nameLabel = new Label()
        nameLabel.Text <- product.Name
        nameLabel.Location <- Point(10, 145)
        nameLabel.Size <- Size(195, 25)
        nameLabel.Font <- new Font("Segoe UI", 11.0f, FontStyle.Bold)
        nameLabel.ForeColor <- dark

        let descriptionLabel = new Label()
        descriptionLabel.Text <- product.Description
        descriptionLabel.Location <- Point(10, 175)
        descriptionLabel.Size <- Size(195, 38)
        descriptionLabel.Font <- new Font("Segoe UI", 8.0f)
        descriptionLabel.ForeColor <- muted

        let priceLabel = new Label()
        priceLabel.Text <- sprintf "%.2f EGP" product.Price
        priceLabel.Location <- Point(10, 218)
        priceLabel.Size <- Size(195, 25)
        priceLabel.Font <- new Font("Segoe UI", 11.0f, FontStyle.Bold)
        priceLabel.ForeColor <- purple

        let addButton = new Button()
        addButton.Text <- "+ Add to Cart"
        addButton.Location <- Point(10, 250)
        addButton.Size <- Size(195, 35)
        addButton.BackColor <- purple
        addButton.ForeColor <- Color.White
        addButton.FlatStyle <- FlatStyle.Flat
        addButton.FlatAppearance.BorderSize <- 0
        addButton.FlatAppearance.MouseOverBackColor <- Color.FromArgb(88, 56, 195)
        addButton.Font <- new Font("Segoe UI", 9.5f, FontStyle.Bold)
        addButton.Cursor <- Cursors.Hand
        addButton.Click.Add(fun _ -> onAdd product.Name)

        card.Controls.Add(picture)
        card.Controls.Add(nameLabel)
        card.Controls.Add(descriptionLabel)
        card.Controls.Add(priceLabel)
        card.Controls.Add(addButton)

        card
