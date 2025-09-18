Public Class Electro
    Private _modelo As String
    Private _descripcion As String
    Private _stock As Integer
    Private _precioDeCompra As Decimal

    Public Property Modelo As String
        Get
            Return _modelo
        End Get
        Set(value As String)
            _modelo = value
        End Set
    End Property

    Public Property Descripcion As String
        Get
            Return _descripcion
        End Get
        Set(value As String)
            _descripcion = value
        End Set
    End Property

    Public Property Stock As Integer
        Get
            Return _stock
        End Get
        Private Set(value As Integer)
            _stock = value
        End Set
    End Property

    Public Property PrecioDeCompra As Decimal
        Get
            Return _precioDeCompra
        End Get
        Private Set(value As Decimal)
            _precioDeCompra = value
        End Set
    End Property

    '----------- Constructor -----------
    Public Sub New(modelo As String, descripcion As String)
        Me.Modelo = modelo
        Me.Descripcion = descripcion
        Me.Stock = 0
        Me.PrecioDeCompra = 0
    End Sub

    '----------- Métodos -----------
    Public Sub Comprar(cantidad As Integer, precioUnitario As Decimal)
        Stock += cantidad
        PrecioDeCompra = precioUnitario
    End Sub

    Public Function Vender(cantidad As Integer) As Boolean
        If cantidad <= Stock Then
            Stock -= cantidad
            Return True
        Else
            Return False
        End If
    End Function

    '--- Método polimórfico, se permite sobreescribir ---
    Public Overridable Function PrecioDeVenta() As Decimal
        'Precio de compra + 20 %
        Return PrecioDeCompra * 1.2D
    End Function
End Class
