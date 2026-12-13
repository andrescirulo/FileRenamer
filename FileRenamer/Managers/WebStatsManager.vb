Imports System.IO
Imports System.Net.Http
Imports System.Text
Imports System.Threading
Imports System.Text.Json

Public Class WebStatsManager

    Private Shared APLICACION As String = "FileRenamer"

    Private Shared stat As WebStat
    Public Shared Sub EnviarEstadisticasUso()
        stat = ArmarStat("STAT_V1.2", Nothing)
        EnviarStat()
    End Sub

    Public Shared Sub EnviarError(mensaje As String)
        stat = ArmarStat("ERROR_V1", mensaje)
        EnviarStat()
    End Sub

    Private Shared Function ArmarStat(operacion As String, mensaje As String) As WebStat
        Dim stat As New WebStat
        stat.aplicacion = APLICACION
        stat.operacion = operacion
        stat.version = ActualizacionesManager.ObtenerVersionString
        stat.idioma = System.Globalization.CultureInfo.CurrentCulture.TwoLetterISOLanguageName
        stat.sistemaOperativo = GetSOName()
        stat.resolucion = SCREEN_WIDTH & "x" & SCREEN_HEIGHT
        stat.mensaje = mensaje
        Return stat
    End Function
    Private Shared Sub EnviarStat()
        Dim t As New Thread(AddressOf EnviarStatThread)
        t.Start()
    End Sub

    Private Shared Sub EnviarStatThread()
        Dim json As String = ""
        Try
            json = JsonSerializer.Serialize(stat, JSON_OPTIONS)

            ' FormUrlEncodedContent codifica el valor correctamente (antes se enviaba sin codificar)
            Dim contenido As New FormUrlEncodedContent({New KeyValuePair(Of String, String)("data", json)})
            Using request As New HttpRequestMessage(HttpMethod.Post, STATS_URL) With {.Content = contenido},
                  response As HttpResponseMessage = HTTP.Send(request)
            End Using
        Catch ex As Exception
        End Try
    End Sub

End Class
