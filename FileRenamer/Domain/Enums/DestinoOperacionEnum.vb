Public Class DestinoOperacionEnum

    Public Shared DIRECTORIOS As New DestinoOperacion("Directorios")
    Public Shared ARCHIVOS As New DestinoOperacion("Archivos")
    Public Shared ARCHIVOS_SUBDIRECTORIOS As New DestinoOperacion("Archivos de los Subdirectorios")


    Public Class DestinoOperacion
        Public Property Descripcion As String

        Public Sub New(desc As String)
            Descripcion = desc
        End Sub
    End Class

    Public Shared Function GetAll() As List(Of DestinoOperacion)
        Dim Lista As New List(Of DestinoOperacion)
        Lista.Add(ARCHIVOS)
        Lista.Add(DIRECTORIOS)
        Lista.Add(ARCHIVOS_SUBDIRECTORIOS)
        Return Lista
    End Function
End Class
