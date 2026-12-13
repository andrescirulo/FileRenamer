Imports FileRenamer

Public Class TodoAMayusculas
    Inherits Operacion

    Public Overrides Property Nombre As String = Operaciones.TodoAMayusculas_Nombre

    Public Overrides Function ToString() As String
        Return Operaciones.TodoAMayusculas_ToString
    End Function

    Public Overrides Sub AcomodarFormulario(ByRef form As OperacionesContainer)
        form.lbl_op1.Visibility = Visibility.Hidden
        form.lbl_op2.Visibility = Visibility.Hidden
        form.txt_dest_reemp.Visibility = Visibility.Hidden
        form.txt_src_reemp.Visibility = Visibility.Hidden
    End Sub

    Public Overrides Sub Armar(ByRef form As OperacionesContainer)
    End Sub

    Public Overrides Function GetDescripcion() As String
        Return Operaciones.TodoAMayusculas_Descripcion
    End Function

    Public Overrides Function GetNewInstance() As Operacion
        Return New TodoAMayusculas
    End Function

    Public Overrides Function Operar(ByRef elems As List(Of RenombrarPreview)) As List(Of RenombrarPreview)
        For Each elem In elems
            elem.NombreNuevo = elem.NombreNuevo.ToUpper
        Next
        Return elems
    End Function
End Class
