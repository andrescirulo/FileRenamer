Public Class OperacionesContainer
    Dim OPERACIONES As List(Of Operacion)

    Private Listener As OperacionesContainerListener

    Public Sub SetListener(listener As OperacionesContainerListener)
        Me.Listener = listener
    End Sub

    Private Function GetOperaciones() As List(Of Operacion)
        If OPERACIONES Is Nothing Then
            OPERACIONES = New List(Of Operacion)
            OPERACIONES.Add(New ReemplazoEnNombre)
            OPERACIONES.Add(New Reemplazo)
            OPERACIONES.Add(New AgregarAlFinalDelNombre)
            OPERACIONES.Add(New AgregarAlFinalDeTodo)
            OPERACIONES.Add(New AgregarAlPrincipio)
            OPERACIONES.Add(New EliminarEntreCaracteres)
            OPERACIONES.Add(New SoloEntreCaracteres)
            OPERACIONES.Add(New AgregarPadding)
            OPERACIONES.Add(New TodoAMayusculas)
            OPERACIONES.Add(New TodoAMinusculas)
            OPERACIONES.Add(New MayusculasYMinusculas)
            OPERACIONES.Add(New Enumerar)
            OPERACIONES.Add(New EnumerarInicio)
        End If
        Return OPERACIONES
    End Function

    Private Sub OperacionesContainer_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
    End Sub

    Private Sub OperacionesContainer_Initialized(sender As Object, e As EventArgs) Handles Me.Initialized
        cmb_operacion.Items.Clear()
        For Each oper In GetOperaciones()
            cmb_operacion.Items.Add(oper)
        Next
        cmb_operacion.SelectedIndex = 0

        lst_reemplazos.Items.Clear()
        txt_dest_reemp.Text = ""
        txt_src_reemp.Text = ""
    End Sub

    Private Sub btn_agregar_Click(ByVal sender As System.Object, ByVal e As System.Windows.RoutedEventArgs) Handles btn_agregar.InnerButtonClick
        Dim op As Operacion = cmb_operacion.SelectedItem.GetNewInstance()
        op.Armar(Me)

        lst_reemplazos.Items.Add(op)

        txt_src_reemp.Text = ""
        txt_dest_reemp.Text = ""
        Listener.OnOperacionAgregada(op, lst_reemplazos.Items.Count, Me)
    End Sub

    Private Sub cmb_operacion_SelectionChanged(ByVal sender As System.Object, ByVal e As System.Windows.Controls.SelectionChangedEventArgs) Handles cmb_operacion.SelectionChanged
        If (cmb_operacion.SelectedIndex >= 0) Then
            cmb_operacion.SelectedItem.AcomodarFormulario(Me)
            lblDescripcion.Text = cmb_operacion.SelectedItem.GetDescripcion()
        End If
    End Sub

    Private Sub btn_quitar_Click(ByVal sender As System.Object, ByVal e As System.Windows.RoutedEventArgs) Handles btn_quitar.InnerButtonClick
        If (lst_reemplazos.SelectedIndex >= 0) Then
            Dim op As Operacion = lst_reemplazos.SelectedItem
            lst_reemplazos.Items.Remove(lst_reemplazos.SelectedItem)
            Listener.OnOperacionQuitada(op, lst_reemplazos.Items.Count, Me)
        End If
    End Sub

    Private Sub btn_subir_Click(sender As Object, e As RoutedEventArgs) Handles btn_subir.InnerButtonClick
        If (lst_reemplazos.SelectedIndex >= 1) Then
            Dim idx = lst_reemplazos.SelectedIndex
            Dim tmp = lst_reemplazos.Items(idx - 1)
            lst_reemplazos.Items.RemoveAt(idx - 1)
            lst_reemplazos.Items.Insert(idx, tmp)
            lst_reemplazos.SelectedIndex = idx - 1
        End If
    End Sub

    Private Sub btn_bajar_Click(sender As Object, e As RoutedEventArgs) Handles btn_bajar.InnerButtonClick
        If (lst_reemplazos.SelectedIndex >= 0 And lst_reemplazos.SelectedIndex < (lst_reemplazos.Items.Count - 1)) Then
            Dim idx = lst_reemplazos.SelectedIndex
            Dim tmp = lst_reemplazos.Items(idx)
            lst_reemplazos.Items.RemoveAt(idx)
            lst_reemplazos.Items.Insert(idx + 1, tmp)
            lst_reemplazos.SelectedIndex = idx + 1
        End If
    End Sub

    Public Function ObtenerOperaciones() As List(Of Operacion)
        Dim lista As New List(Of Operacion)
        For Each elem In lst_reemplazos.Items
            lista.Add(elem)
        Next
        Return lista
    End Function

    Friend Sub LimpiarOperaciones()
        lst_reemplazos.Items.Clear()
    End Sub

End Class
