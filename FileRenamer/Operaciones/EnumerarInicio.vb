Public Class EnumerarInicio
    Inherits Operacion

    Private padding As Integer
    Private separador As String
    Public Overrides Property Nombre As String = "EnumerarInicio"

    Public Overrides Sub AcomodarFormulario(ByRef container As OperacionesContainer)
        container.lbl_op1.Visibility = Visibility.Visible
        container.lbl_op2.Visibility = Visibility.Visible
        container.lbl_op1.Content = Operaciones.AgregarPadding_Cantidad
        container.lbl_op2.Content = Operaciones.AgregarPadding_Caracter
        container.txt_src_reemp.Visibility = Visibility.Visible
        container.txt_dest_reemp.Visibility = Visibility.Visible
    End Sub

    Public Overrides Sub Armar(ByRef container As OperacionesContainer)
        Try
            padding = container.txt_src_reemp.Text
        Catch ex As Exception
            padding = 0
        End Try
        separador = container.txt_dest_reemp.Text
    End Sub

    Public Overrides Function Operar(ByRef elems As List(Of RenombrarPreview)) As List(Of RenombrarPreview)
        Dim procesados As New List(Of RenombrarPreview)
        procesados.AddRange(elems.OrderBy(Function(elem) elem.NombreNuevo))

        Dim cont As Integer = 1
        For Each elem In procesados
            elem.NombreNuevo = (cont & "").PadLeft(padding, "0") & separador & elem.NombreNuevo
            cont += 1
        Next

        Return procesados
    End Function

    Public Overrides Function GetDescripcion() As String
        Return "EnumerarInicio Descripcion"
    End Function

    Public Overrides Function GetNewInstance() As Operacion
        Return New EnumerarInicio
    End Function

    Public Overrides Function ToString() As String
        Dim txt As String = "Agregar enumeracion al inicio con tamaño de {1} caracteres y separador {2}"
        txt = txt.Replace("{1}", padding)
        txt = txt.Replace("{2}", separador)
        Return txt
    End Function
End Class
