Imports Wpf.Ui.Controls

Public Class VistaPreviaControl

    ''' <summary>Diálogo que contiene a este control; los botones lo cierran con su resultado.</summary>
    Public Property Dialogo As ContentDialog

    Private ReadOnly todos As List(Of RenombrarPreview)
    Private ReadOnly afectados As List(Of RenombrarPreview)

    Public Sub New(elementos As IEnumerable(Of RenombrarPreview))
        InitializeComponent()
        todos = elementos.ToList()
        ' Afectado = su nombre cambia (comparación exacta: un cambio solo de mayúsculas también cuenta)
        afectados = todos.Where(Function(e) Not String.Equals(e.NombreActual, e.NombreNuevo, StringComparison.Ordinal)).ToList()
        txtContador.Text = String.Format(FileRenamer.Language.resultado_contador, afectados.Count, todos.Count)
        ActualizarLista()
    End Sub

    Private Sub swSoloAfectados_Changed(sender As Object, e As RoutedEventArgs) Handles swSoloAfectados.Checked, swSoloAfectados.Unchecked
        ' Se dispara durante InitializeComponent, antes de que existan las listas
        If todos IsNot Nothing Then
            ActualizarLista()
        End If
    End Sub

    Private Sub btnRenombrar_Click(sender As Object, e As RoutedEventArgs) Handles btnRenombrar.Click
        Dialogo?.Hide(ContentDialogResult.Primary)
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As RoutedEventArgs) Handles btnCancelar.Click
        Dialogo?.Hide(ContentDialogResult.None)
    End Sub

    ''' <summary>
    ''' Solo cambia lo que se muestra: el renombrado usa siempre la lista completa.
    ''' </summary>
    Private Sub ActualizarLista()
        lst_vista_previa.ItemsSource = If(swSoloAfectados.IsChecked = True, afectados, todos)
    End Sub

End Class
