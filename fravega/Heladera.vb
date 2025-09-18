Public Class Heladera
    Inherits Electro

    Private _capacidad As Integer
    Private _consumo As String
    Private _color As String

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

    Public Property Color As String
        Get
            Return _color
        End Get
        Set(value As String)
            _color = value
        End Set
    End Property

    Public Sub New(modelo As String, descripcion As String,
                   capacidad As Integer, consumo As String, color As String)
        MyBase.New(modelo, descripcion)
        Me.Capacidad = capacidad
        Me.Consumo = consumo
        Me.Color = color
    End Sub

    '--- Sobreescritura 1 ---
    Public Overrides Function PrecioDeVenta() As Decimal
        'Precio de compra + 40 %
        Return PrecioDeCompra * 1.4D
    End Function
End Class
