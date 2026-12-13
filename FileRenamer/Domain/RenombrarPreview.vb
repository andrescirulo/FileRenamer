Public Class RenombrarPreview
    Public Property PathPrincipal As String
    Public Property PathCompleto As String
    Public Property NombreActual As String
    Public Property NombreNuevo As String
    Public Property EsDirectorio As Boolean
    Public Property Parent As RenombrarPreview

    Public Sub New(PathPrincipal As String, PathCompleto As String, Actual As String, Nuevo As String, EsDirectorio As Boolean)
        Me.PathPrincipal = PathPrincipal
        Me.PathCompleto = PathCompleto
        Me.EsDirectorio = EsDirectorio
        NombreActual = Actual
        NombreNuevo = Nuevo
    End Sub

    Public ReadOnly Property NombreActualPreview() As String
        Get
            If Parent Is Nothing Then
                Return NombreActual
            Else
                Return Parent.NombreActual & "\" & NombreActual
            End If
        End Get
    End Property

    Public ReadOnly Property NombreNuevoPreview() As String
        Get
            If Parent Is Nothing Then
                Return NombreNuevo
            Else
                Return Parent.NombreNuevo & "\" & NombreNuevo
            End If
        End Get
    End Property

End Class
