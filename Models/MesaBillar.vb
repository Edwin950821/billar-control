Namespace MonasteryBillarVB.Models

    Public Class MesaBillar
        Public Property Id As Integer
        Public Property Numero As Integer
        Public Property Nombre As String
        Public Property PrecioPorHora As Decimal
        Public Property Activo As Boolean = True
        Public Property Partidas As ICollection(Of Partida) = New List(Of Partida)()
    End Class

End Namespace
