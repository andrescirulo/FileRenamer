Imports System.Globalization
Imports System.IO
Imports System.Net.Http
Imports System.Text.Json

Module ActualizacionesManager


    Public Function ComprobarActualizaciones() As String
        Try
            Dim resultado As String = GetRawByUrl(VERSION_URL)

            Dim version As VersionResponse = JsonSerializer.Deserialize(Of VersionResponse)(resultado, JSON_OPTIONS)
            If (version.Resultado = "OK") Then
                Dim versiones As New List(Of String)
                versiones.Add(version.Version)
                Return HayVersionMasNueva(versiones)
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Private Function HayVersionMasNueva(versiones As List(Of String)) As String
        Dim version As Version = My.Application.Info.Version()
        Dim VersionActual() As Integer = {version.Major, version.Minor, version.Build, version.Revision}
        Dim VersionMayor() As Integer = VersionActual
        Dim versionesList As New List(Of Integer())
        For Each vers In versiones
            Dim VersionArray() As Integer = {0, 0, 0, 0}
            For i = 0 To (vers.Split(".").Count - 1)
                VersionArray(i) = vers.Split(".")(i)
            Next
            versionesList.Add(VersionArray)
        Next
        For Each vers In versionesList
            If EsVersionMayor(vers, VersionMayor) Then
                VersionMayor = vers
            End If
        Next
        If EsVersionMayor(VersionMayor, VersionActual) Then
            Return "v" & VersionMayor(0) & "." & VersionMayor(1) & "." & VersionMayor(2) & "." & VersionMayor(3)
        End If
        Return Nothing
    End Function

    Private Function EsVersionMayor(vers() As Integer, versionMayor() As Integer) As Boolean
        If (vers(0) > versionMayor(0)) Then
            Return True
        End If
        If (vers(0) = versionMayor(0) And vers(1) > versionMayor(1)) Then
            Return True
        End If
        If (vers(0) = versionMayor(0) And vers(1) = versionMayor(1) And vers(2) > versionMayor(2)) Then
            Return True
        End If
        If (vers(0) = versionMayor(0) And vers(1) = versionMayor(1) And vers(2) = versionMayor(2) And vers(3) > versionMayor(3)) Then
            Return True
        End If
        Return False
    End Function

    Public Sub IniciarDesargaActualizacion(versionNueva As String)
        Dim fileName As String = "FileRenamer_[version]_[lang].msi"
        Dim culture As CultureInfo = CultureInfo.CurrentCulture
        fileName = fileName.Replace("[version]", versionNueva)
        fileName = fileName.Replace("[lang]", culture.TwoLetterISOLanguageName.ToLower)

        Dim URL As String = INSTALADORES_URL & fileName

        Dim pathDest As String = CONFIG_DIR & "\" & fileName
        Dim request As New HttpRequestMessage(HttpMethod.Get, URL)
        request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 6.1) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/41.0.2228.0 Safari/537.36")
        AcercaDePage.NotificarProgreso(-1, -1)

        ' ResponseHeadersRead: no carga todo el archivo en memoria antes de empezar a leerlo
        Using response As HttpResponseMessage = HTTP.Send(request, HttpCompletionOption.ResponseHeadersRead)
            response.EnsureSuccessStatusCode()
            Dim tamTotal As Long = If(response.Content.Headers.ContentLength, -1L)

            Using SourceStream As Stream = response.Content.ReadAsStream(),
                  MsiFile As FileStream = File.Create(pathDest)
                Dim Buffer(4095) As Byte, BlockSize As Integer
                Do
                    BlockSize = SourceStream.Read(Buffer, 0, Buffer.Length)
                    If BlockSize > 0 Then MsiFile.Write(Buffer, 0, BlockSize)
                    AcercaDePage.NotificarProgreso(MsiFile.Length, tamTotal)
                Loop While BlockSize > 0
            End Using
            AcercaDePage.NotificarProgreso(tamTotal, tamTotal)
        End Using

        Dim p As New Process
        p.StartInfo = New ProcessStartInfo
        p.StartInfo.FileName = pathDest
        p.Start()
        End
    End Sub

    Public Function ObtenerVersionString() As String
        Dim version As Version = My.Application.Info.Version()
        Dim VersionActual() As Integer = {version.Major, version.Minor, version.Build, version.Revision}
        Dim versionString As String = ""
        Dim agregar As Boolean = False
        For i = 3 To 0 Step -1
            If (VersionActual(i) > 0 Or agregar) Then
                agregar = True
                versionString = "." & VersionActual(i) & versionString
            End If
        Next
        versionString = "v" & versionString.Substring(1)
        Return versionString
    End Function

    Public Function ObtenerNombreArchivoCambios(version As String) As String
        Dim fileName As String = "Cambios_[version]_[lang].txt"
        Dim culture As CultureInfo = CultureInfo.CurrentCulture
        fileName = fileName.Replace("[version]", version)
        fileName = fileName.Replace("[lang]", culture.TwoLetterISOLanguageName.ToLower)
        Return fileName
    End Function
End Module
