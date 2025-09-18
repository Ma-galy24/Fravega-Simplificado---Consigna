Public Class Form1
    Private electroActual As Electro
    Private listaElectros As New List(Of Electro)

    ' Alta de electrodoméstico
    Private Sub BtnAlta_Click(sender As Object, e As EventArgs) Handles BtnAlta.Click
        Dim modelo As String = TxtModelo.Text
        Dim descripcion As String = TxtDescripcion.Text

        If Not RbHeladera.Checked AndAlso Not RbLavarropas.Checked Then
            MessageBox.Show("Seleccione un tipo de electrodoméstico")
            Exit Sub
        End If

        If RbHeladera.Checked Then
            electroActual = New Heladera(modelo, descripcion, 300, "A+", "Blanco")
        ElseIf RbLavarropas.Checked Then
            electroActual = New Lavarropas(modelo, descripcion, 7, "A")
        End If

        listaElectros.Add(electroActual)
        ActualizarLista()
        ActualizarStockLabel()

        MessageBox.Show("Electrodoméstico dado de alta correctamente.")
    End Sub

    Private Sub BtnComprar_Click(sender As Object, e As EventArgs) Handles BtnComprar.Click
        If electroActual Is Nothing Then
            MessageBox.Show("Primero debe dar de alta un electrodoméstico.")
            Exit Sub
        End If

        Dim cant As Integer
        Dim precio As Decimal
        If Integer.TryParse(TxtCantComprar.Text, cant) AndAlso Decimal.TryParse(TxtPrecioCompra.Text, precio) Then
            electroActual.Comprar(cant, precio)
            MessageBox.Show("Compra registrada. Stock actual: " & electroActual.Stock)
            ActualizarLista()
            ActualizarStockLabel()
        Else
            MessageBox.Show("Ingrese cantidad y precio válidos.")
        End If
    End Sub

    Private Sub BtnVender_Click(sender As Object, e As EventArgs) Handles BtnVender.Click
        If electroActual Is Nothing Then
            MessageBox.Show("Primero debe dar de alta un electrodoméstico.")
            Exit Sub
        End If

        Dim cant As Integer
        If Integer.TryParse(TxtCantVender.Text, cant) Then
            If electroActual.Vender(cant) Then
                MessageBox.Show("Venta realizada. Stock actual: " & electroActual.Stock)
                LblPrecioVender.Text = "Precio de venta: " & electroActual.PrecioDeVenta().ToString("C2")
                ActualizarLista()
                ActualizarStockLabel()
            Else
                MessageBox.Show("Stock insuficiente.")
            End If
        Else
            MessageBox.Show("Ingrese una cantidad válida.")
        End If
    End Sub

    Private Sub LstElect_SelectedIndexChanged(sender As Object, e As EventArgs) Handles LstElect.SelectedIndexChanged
        If LstElect.SelectedIndex >= 0 Then
            electroActual = listaElectros(LstElect.SelectedIndex)
            MostrarPrecioVenta()
            ActualizarStockLabel()
        End If
    End Sub

    Private Sub MostrarPrecioVenta()
        If LstElect.SelectedIndex >= 0 Then
            LblPrecioVender.Text = listaElectros(LstElect.SelectedIndex).PrecioDeVenta().ToString("C2")
        Else
            LblPrecioVender.Text = "-"
        End If
    End Sub

    Private Sub ActualizarStockLabel()
        If electroActual IsNot Nothing Then
            Label12.Text = electroActual.Stock.ToString()
        Else
            Label12.Text = "-"
        End If
    End Sub

    Private Sub ActualizarLista()
        LstElect.Items.Clear()
        For Each el In listaElectros
            If TypeOf el Is Heladera Then
                Dim h As Heladera = CType(el, Heladera)
                LstElect.Items.Add($"{h.Modelo} - Heladera - Color: {h.Color} - Cap: {h.Capacidad} L - Consumo: {h.Consumo}")
            ElseIf TypeOf el Is Lavarropas Then
                Dim l As Lavarropas = CType(el, Lavarropas)
                LstElect.Items.Add($"{l.Modelo} - Lavarropas - Cap: {l.Capacidad} Kg - Consumo: {l.Consumo}")
            End If
        Next
    End Sub

    Private Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        End
    End Sub
End Class
