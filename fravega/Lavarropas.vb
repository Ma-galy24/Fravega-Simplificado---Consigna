Public Class Lavarropas
    Inherits Electro

    Private _capacidad As Integer
    Private _consumo As String

    Public Property Capacidad As Integer
        Get
            Return _capacidad
        End Get
        Set(value As Integer)
            _capacidad = value
        End Set
    End Property

    Public Property Consumo As String
        Get
            Return _consumo
        End Get
        Set(value As String)
            _consumo = value
        End Set
    End Property

    Public Sub New(modelo As String, descripcion As String,
                   capacidad As Integer, consumo As String)
        MyBase.New(modelo, descripcion)
        Me.Capacidad = capacidad
        Me.Consumo = consumo
    End Sub

    '--- Sobreescritura 2 ---
    Public Overrides Function PrecioDeVenta() As Decimal
        'Si hay más de 100 en stock se vende al precio de compra
        If Me.Stock > 100 Then
            Return PrecioDeCompra
        Else
            'Precio de compra + 30 %
            Return PrecioDeCompra * 1.3D
        End If
    End Function
End Class
