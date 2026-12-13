Imports System.IO
Imports System.Runtime.InteropServices
Imports Microsoft.Win32

Public Class InstallerActions

    Public Sub New()
        MyBase.New()

        'This call is required by the Component Designer.
        InitializeComponent()

        'Add initialization code after the call to InitializeComponent

    End Sub

    Public Overrides Sub Uninstall(savedState As IDictionary)
        MyBase.Uninstall(savedState)

        'Borro el directorio de configuración
        Dim CONFIG_DIR As String = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) & "\FileManager\"
        If My.Computer.FileSystem.DirectoryExists(CONFIG_DIR) Then
            My.Computer.FileSystem.DeleteDirectory(CONFIG_DIR, FileIO.DeleteDirectoryOption.DeleteAllContents)
        End If

        'Borro la entrada de registro para el menu contextual
        QuitarMenuContextual()
    End Sub

    Private Function ObtenerRoot() As RegistryKey
        Dim regView As RegistryView = RegistryView.Registry32
        If Environment.Is64BitOperatingSystem Then
            regView = RegistryView.Registry64
        End If
        Return RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, regView)
    End Function

    Private Sub QuitarMenuContextual()
        Dim MainKeyName As String = "Software\Classes\directory\shell\ProcesarSubtitulos"
        Dim BackKeyName As String = "Software\Classes\directory\Background\shell\ProcesarSubtitulos"

        Dim classesRoot As RegistryKey = ObtenerRoot()

        classesRoot.DeleteSubKeyTree(BackKeyName, False)
        classesRoot.DeleteSubKeyTree(MainKeyName, False)

    End Sub

End Class
