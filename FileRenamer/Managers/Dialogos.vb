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
        Dim dialogo As New ContentDialog(MainWindow.DialogHost) With {
            .Title = Language.resultado_vista_previa,
            .Content = New VistaPreviaControl(elementos),
            .PrimaryButtonText = Language.resultado_renombrar,
            .PrimaryButtonAppearance = ControlAppearance.Primary,
            .CloseButtonText = Language.btn_cancelar,
            .DefaultButton = ContentDialogButton.Primary,
            .DialogMaxWidth = 900
        }
        Dim resultado As ContentDialogResult = Await dialogo.ShowAsync()
        Return resultado = ContentDialogResult.Primary
    End Function

End Module
