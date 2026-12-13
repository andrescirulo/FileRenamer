Imports System.Net.Http

Module UrlsManager
    ' Una sola instancia para toda la aplicación (recomendado: evita agotar sockets).
    ' Sigue redirecciones automáticamente (p. ej. http -> https).
    ' El Timeout cubre hasta recibir las cabeceras cuando se usa ResponseHeadersRead (descargas largas).
    Friend ReadOnly HTTP As New HttpClient() With {.Timeout = TimeSpan.FromSeconds(30)}

    Public MAIN_URL As String = "https://www.andrescirulo.com.ar/"

    Public VERSION_URL As String = MAIN_URL & "api/version.php?op=uv&ap=filerenamer"
    Public INSTALADORES_URL As String = MAIN_URL & "instaladores/filerenamer/"
    Public STATS_URL As String = MAIN_URL & "api/stats.php"
    Public CAMBIOS_URL As String = MAIN_URL & "cambios/filerenamer/"

    Public Sub RefrescarURLs()
        VERSION_URL = MAIN_URL & "api/version.php?op=uv&ap=filerenamer"
        INSTALADORES_URL = MAIN_URL & "instaladores/filerenamer/"
        STATS_URL = MAIN_URL & "api/stats.php"
        CAMBIOS_URL = MAIN_URL & "cambios/filerenamer/"
    End Sub
End Module
