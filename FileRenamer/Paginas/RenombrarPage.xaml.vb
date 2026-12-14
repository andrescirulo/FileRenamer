Imports System.IO
Imports FileRenamer

Class RenombrarPage
    Implements FoldersTreeViewListener, OperacionesContainerListener

    Dim dummyNode As Object = Nothing
    Dim inicializado As Boolean = False

    Private Sub RenombrarPage_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
        ' La página se reutiliza al navegar: se inicializa una sola vez para conservar el estado
        If inicializado Then
            Return
        End If
        inicializado = True

        Dim carpetaInicial As String = Environment.GetFolderPath(Environment.SpecialFolder.Personal)
        carpetaInicial = carpetaInicial.Replace("Mis Documentos", "Descargas")
        carpetaInicial = carpetaInicial.Replace("My Documents", "Descargas")

        If Not My.Computer.FileSystem.DirectoryExists(carpetaInicial) Then
            carpetaInicial = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        End If


        lbl_carpeta.Content = FileRenamer.Language.renombrar_sin_seleccionar
        chk_subcarpetas.IsChecked = False
        lst_files.Items.Clear()

        tree_carpetas.AddListener(Me)
        tree_carpetas.NavegarA(carpetaInicial)

        opsArchivosCont.SetListener(Me)
        opsDirectoriosCont.SetListener(Me)
        opsArchsDirectoriosCont.SetListener(Me)

    End Sub

    Public Sub OnSelectedItemChanged(FilePath As String) Implements FoldersTreeViewListener.OnSelectedItemChanged
        Try
            If FilePath Is Nothing Then
                Return
            End If
            lbl_carpeta.Content = FilePath
            If Not (lbl_carpeta.Content.EndsWith("\")) Then
                lbl_carpeta.Content = lbl_carpeta.Content & "\"
            End If

            lst_files.Items.Clear()
            Dim archs As New List(Of String)
            If (chk_directorios.IsChecked) Then
                archs.AddRange(My.Computer.FileSystem.GetDirectories(lbl_carpeta.Content))
            End If
            If (chk_subcarpetas.IsChecked) Then
                archs.AddRange(ObtenerArchivos(lbl_carpeta.Content, SearchOption.AllDirectories, "*"))
            Else
                archs.AddRange(ObtenerArchivos(lbl_carpeta.Content, SearchOption.TopDirectoryOnly, "*"))
            End If

            For Each arch In archs
                Dim elem As String = arch.Replace(lbl_carpeta.Content, "")
                Dim fcheck As New FolderCheckElem
                fcheck.Name = elem
                lst_files.Items.Add(fcheck)
            Next
        Catch ex As IOException

        End Try
    End Sub

    Private Sub chk_directorios_Checked(sender As Object, e As RoutedEventArgs) Handles chk_directorios.Checked, chk_directorios.Unchecked
        If (chk_directorios.IsChecked) Then
            opsDirectoriosCont.Visibility = Visibility.Visible
            opsArchsDirectoriosCont.Visibility = Visibility.Visible
        Else
            opsDirectoriosCont.Visibility = Visibility.Collapsed
            opsArchsDirectoriosCont.Visibility = Visibility.Collapsed
        End If

        OnSelectedItemChanged(lbl_carpeta.Content)
    End Sub

    Private Sub chk_subcarpetas_Checked(sender As Object, e As RoutedEventArgs) Handles chk_subcarpetas.Checked, chk_subcarpetas.Unchecked
        OnSelectedItemChanged(lbl_carpeta.Content)
    End Sub

    Private Async Sub btn_renombrar_Click(ByVal sender As System.Object, ByVal e As System.Windows.RoutedEventArgs) Handles btn_renombrar.Click
        Dim elegidos As New List(Of String)
        Dim elem As FolderCheckElem
        For Each elem In lst_files.Items
            If (elem.IsChecked) Then
                elegidos.Add(elem.Name)
            End If
        Next

        'HAGO VALIDACIONES
        If (elegidos.Count = 0) Then
            Await Dialogos.MostrarMensaje(FileRenamer.Language.renombrar_error_archivos)
            Return
        End If

        Dim opsArchivos As List(Of Operacion) = opsArchivosCont.ObtenerOperaciones()
        Dim opsDirectorios As List(Of Operacion) = opsDirectoriosCont.ObtenerOperaciones()
        Dim opsArchsDirectorios As List(Of Operacion) = opsArchsDirectoriosCont.ObtenerOperaciones()

        If ((opsArchivos.Count + opsDirectorios.Count + opsArchsDirectorios.Count) = 0) Then
            Await Dialogos.MostrarMensaje(FileRenamer.Language.renombrar_error_operaciones)
            Return
        End If

        Dim mainDir As String = lbl_carpeta.Content
        Dim op As Operacion
        Dim vistaPrevia As New List(Of RenombrarPreview)

        Dim listaResArchivos As New List(Of RenombrarPreview)
        Dim listaResDirectorios As New List(Of RenombrarPreview)
        Dim listaResSubArchivos As New List(Of RenombrarPreview)
        For Each arch In elegidos
            'Dividir la lista si son archivos o directorios
            Dim pathCompleto As String = mainDir & arch
            Dim preview As New RenombrarPreview(mainDir, arch, NombreCorto(arch), NombreCorto(arch), False)

            If My.Computer.FileSystem.DirectoryExists(pathCompleto) Then
                listaResDirectorios.Add(preview)
                preview.EsDirectorio = True
            ElseIf My.Computer.FileSystem.FileExists(pathCompleto) Then
                listaResArchivos.Add(preview)
            End If
        Next

        For Each op In opsArchivos
            listaResArchivos = op.Operar(listaResArchivos)
        Next
        For Each op In opsDirectorios
            listaResDirectorios = op.Operar(listaResDirectorios)
        Next

        For Each preview In listaResDirectorios
            vistaPrevia.Add(preview)
        Next
        For Each preview In listaResArchivos
            vistaPrevia.Add(preview)
        Next
        If (opsArchsDirectorios.Count > 0) Then
            For Each dire In listaResDirectorios
                Dim subLista As New List(Of String)
                Dim subListaPreview As New List(Of RenombrarPreview)
                subLista.AddRange(My.Computer.FileSystem.GetFiles(dire.PathPrincipal & dire.PathCompleto))
                For Each subArch In subLista
                    Dim subPreview As New RenombrarPreview(dire.PathPrincipal & dire.PathCompleto, NombreCorto(subArch), NombreCorto(subArch), NombreCorto(subArch), False)
                    subPreview.Parent = dire
                    subListaPreview.Add(subPreview)
                Next
                For Each op In opsArchsDirectorios
                    subListaPreview = op.Operar(subListaPreview)
                Next
                listaResSubArchivos.AddRange(subListaPreview)
            Next
            For Each preview In listaResSubArchivos
                vistaPrevia.Add(preview)
            Next
        End If


        If (Await Dialogos.MostrarVistaPrevia(vistaPrevia)) Then
            For Each preview In listaResArchivos
                Dim arch As String = preview.PathCompleto
                Dim nombreInicial = preview.NombreActual
                Dim res As String = preview.NombreNuevo

                Dim archInicial As String = lbl_carpeta.Content & arch
                Dim archFinal As String = GetDirectorio(archInicial) & res
                If (archInicial <> archFinal) Then
                    If (archInicial.ToLower = archFinal.ToLower) Then
                        Dim tmp = res & "_tmp"
                        Dim archTmp As String = GetDirectorio(archInicial) & tmp
                        My.Computer.FileSystem.RenameFile(archInicial, tmp)
                        My.Computer.FileSystem.RenameFile(archTmp, res)
                    Else
                        My.Computer.FileSystem.RenameFile(archInicial, res)
                    End If
                End If
            Next
            For Each preview In listaResDirectorios
                Dim arch As String = preview.PathCompleto
                Dim nombreInicial = preview.NombreActual
                Dim res As String = preview.NombreNuevo

                Dim dirInicial As String = lbl_carpeta.Content & arch
                Dim dirFinal As String = GetDirectorio(dirInicial) & res
                If (dirInicial <> dirFinal) Then
                    If (dirInicial.ToLower = dirFinal.ToLower) Then
                        Dim tmp = res & "_tmp"
                        Dim archTmp As String = GetDirectorio(dirInicial) & tmp
                        My.Computer.FileSystem.RenameDirectory(dirInicial, tmp)
                        My.Computer.FileSystem.RenameDirectory(archTmp, res)
                    Else
                        My.Computer.FileSystem.RenameDirectory(dirInicial, res)
                    End If
                End If
            Next
            If (opsArchsDirectorios.Count > 0) Then
                For Each preview In listaResSubArchivos
                    Dim arch As String = preview.PathCompleto
                    Dim nombreInicial = preview.NombreActual
                    Dim res As String = preview.NombreNuevo

                    If Not preview.Parent Is Nothing Then
                        arch = preview.Parent.NombreNuevo & "\" & arch
                    End If

                    Dim dirInicial As String = lbl_carpeta.Content & arch
                    Dim dirFinal As String = GetDirectorio(dirInicial) & res
                    If (dirInicial <> dirFinal) Then
                        If (dirInicial.ToLower = dirFinal.ToLower) Then
                            Dim tmp = res & "_tmp"
                            Dim archTmp As String = GetDirectorio(dirInicial) & tmp
                            My.Computer.FileSystem.RenameFile(dirInicial, tmp)
                            My.Computer.FileSystem.RenameFile(archTmp, res)
                        Else
                            My.Computer.FileSystem.RenameFile(dirInicial, res)
                        End If
                    End If
                Next
            End If
            lbl_carpeta.Content = FileRenamer.Language.renombrar_sin_seleccionar
                lst_files.Items.Clear()
                opsArchivosCont.LimpiarOperaciones()
                opsDirectoriosCont.LimpiarOperaciones()
                opsArchsDirectoriosCont.LimpiarOperaciones()
                Await Dialogos.MostrarMensaje(FileRenamer.Language.renombrar_correcto)
            End If

    End Sub

    Private Function quitarExtension(arch As String) As String
        Return arch.Substring(0, arch.LastIndexOf("."))
    End Function

    Public Sub OnOperacionAgregada(op As Operacion, count As Integer, container As OperacionesContainer) Implements OperacionesContainerListener.OnOperacionAgregada
        RefrescarTabTitles()
    End Sub

    Public Sub OnOperacionQuitada(op As Object, count As Integer, container As OperacionesContainer) Implements OperacionesContainerListener.OnOperacionQuitada
        RefrescarTabTitles()
    End Sub

    Private Sub RefrescarTabTitles()
        tabOpsArchivosCont.Header = "Archivos (" & opsArchivosCont.ObtenerOperaciones.Count & ")"
        tabOpsDirectoriosCont.Header = "Directorios (" & opsDirectoriosCont.ObtenerOperaciones.Count & ")"
        tabOpsArchsDirectoriosCont.Header = "Archivos de Directorios (" & opsArchsDirectoriosCont.ObtenerOperaciones.Count & ")"
    End Sub
End Class
