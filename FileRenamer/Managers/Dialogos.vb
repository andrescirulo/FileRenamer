Imports Wpf.Ui.Controls

''' <summary>
''' Diálogos que se muestran dentro de la ventana principal (ContentDialog de WPF-UI),
''' en lugar de abrir ventanas nuevas o MsgBox.
''' </summary>
Module Dialogos

    Public Async Function MostrarMensaje(mensaje As String) As Task
        Dim dialogo As New ContentDialog(MainWindow.DialogHost) With {
            .Title = "AC FileRenamer",
            .Content = New System.Windows.Controls.TextBlock With {.Text = mensaje, .TextWrapping = TextWrapping.Wrap},
            .CloseButtonText = Language.btn_aceptar
        }
        Await dialogo.ShowAsync()
    End Function

    ''' <summary>Muestra la vista previa del renombrado. Devuelve True si el usuario confirma.</summary>
    Public Async Function MostrarVistaPrevia(elementos As IEnumerable(Of RenombrarPreview)) As Task(Of Boolean)
        ' Los botones van dentro del control (Cancelar a la izquierda, Renombrar a la derecha),
        ' así que se oculta el pie del diálogo
        Dim vista As New VistaPreviaControl(elementos)
        Dim dialogo As New ContentDialog(MainWindow.DialogHost) With {
            .Title = Language.resultado_vista_previa,
            .Content = vista,
            .IsFooterVisible = False,
            .DialogMaxWidth = 900
        }
        vista.Dialogo = dialogo
        Dim resultado As ContentDialogResult = Await dialogo.ShowAsync()
        Return resultado = ContentDialogResult.Primary
    End Function

End Module
