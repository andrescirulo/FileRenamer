Imports FileRenamer

Public Class AgregarAlPrincipio
    Inherits Operacion

    Public Overrides Property Nombre As String = Operaciones.AgregarAlPrincipio_Nombre
    Public texto As String

    Public Overrides Function ToString() As String
        Dim txt As String = Operaciones.AgregarAlPrincipio_ToString
        txt = txt.Replace("{1}", texto)
        Return txt
    End Function
    Public Overrides Sub Armar(ByRef form As OperacionesContainer)
        texto = form.txt_src_reemp.Text
    End Sub

    Private Function OperarSimple(ByVal path As String) As String
        Return (texto & path)
    End Function

    Public Overrides Sub AcomodarFormulario(ByRef form As OperacionesContainer)
        form.lbl_op1.Visibility = Visibility.Visible
        form.lbl_op2.Visibility = Visibility.Hidden
        form.lbl_op1.Content = Language.renombrar_agregar
        form.txt_src_reemp.Visibility = Visibility.Visible
        form.txt_dest_reemp.Visibility = Visibility.Hidden
    End Sub

    Public Overrides Function GetDescripcion() As String
        Return Operaciones.AgregarAlPrincipio_Descripcion
    End Function

    Public Overrides Function GetNewInstance() As Operacion
        Return New AgregarAlPrincipio
    End Function

    Public Overrides Function Operar(ByRef elems As List(Of RenombrarPreview)) As List(Of RenombrarPreview)
        For Each elem In elems
            elem.NombreNuevo = OperarSimple(elem.NombreNuevo)
        Next
        Return elems
    End Function
End Class
