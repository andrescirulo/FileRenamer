Public Class Enumerar
    Inherits Operacion

    Private padding As Integer
    Private inicio As Integer
    Public Overrides Property Nombre As String = "Enumerar"

    Public Overrides Sub AcomodarFormulario(ByRef container As OperacionesContainer)
        container.lbl_op1.Visibility = Visibility.Visible
        container.lbl_op2.Visibility = Visibility.Visible
        container.lbl_op1.Content = Operaciones.AgregarPadding_Cantidad
        container.lbl_op2.Content = Operaciones.Enumerar_Desde
        container.txt_src_reemp.Visibility = Visibility.Visible
        container.txt_dest_reemp.Visibility = Visibility.Visible
    End Sub

    Public Overrides Sub Armar(ByRef container As OperacionesContainer)
        Try
            padding = container.txt_src_reemp.Text
            inicio = container.txt_dest_reemp.Text
        Catch ex As Exception
            padding = 0
            inicio = 1
        End Try
    End Sub

    Public Overrides Function Operar(ByRef elems As List(Of RenombrarPreview)) As List(Of RenombrarPreview)
        Dim procesados As New List(Of RenombrarPreview)
        procesados.AddRange(elems.OrderBy(Function(elem) elem.NombreNuevo))

        Dim cont As Integer = inicio

        For Each elem In procesados
            If (elem.EsDirectorio) Then
                elem.NombreNuevo = (cont & "").PadLeft(padding, "0")
            Else
                elem.NombreNuevo = (cont & "").PadLeft(padding, "0") & ObtenerExtension(elem.NombreNuevo)
            End If

            cont += 1
        Next

        Return procesados
    End Function

    Public Overrides Function GetDescripcion() As String
        Return "Enumerar Descripcion"
    End Function

    Public Overrides Function GetNewInstance() As Operacion
        Return New Enumerar
    End Function

    Public Overrides Function ToString() As String
        Dim txt As String = "Enumerar los archivos con tamaño de {1} caracteres"
        txt = txt.Replace("{1}", padding)
        Return txt
    End Function
End Class
