Imports System.Text.RegularExpressions
Imports FileRenamer

Public Class MayusculasYMinusculas
    Inherits Operacion

    Public Overrides Property Nombre As String = Operaciones.MayusculasYMinusculas_Nombre

    Public Overrides Function ToString() As String
        Return Operaciones.MayusculasYMinusculas_ToString
    End Function

    Public Overrides Sub AcomodarFormulario(ByRef form As OperacionesContainer)
        form.lbl_op1.Visibility = Visibility.Hidden
        form.lbl_op2.Visibility = Visibility.Hidden
        form.txt_dest_reemp.Visibility = Visibility.Hidden
        form.txt_src_reemp.Visibility = Visibility.Hidden
    End Sub

    Public Overrides Sub Armar(ByRef form As OperacionesContainer)
    End Sub

    Private Function OperarSimple(path As String) As String
        Dim caracteres() As String = {" ", "."}
        Dim index As Integer = path.LastIndexOf(".")
        Dim texto As String = ""
        Dim extension As String = ""
        If index > 0 Then
            texto = path.Substring(0, index)
            extension = path.Substring(index)
        Else
            texto = path
        End If

        For Each caracter In caracteres
            Dim tmpTexto As String = ""
            Dim palabras() As String = texto.Split(caracter)
            For Each pal In palabras
                tmpTexto = tmpTexto & pal.Substring(0, 1).ToUpper & pal.Substring(1).ToLower & caracter
            Next
            tmpTexto = tmpTexto.Substring(0, tmpTexto.Length - 1)
            texto = tmpTexto
        Next

        Dim capituloRegEx As New Regex("[sS](?:\d){1,2}[eE](?:\d){1,2}")
        Dim match As Match = capituloRegEx.Match(texto)
        texto = texto.Replace(match.Value, match.Value.ToUpper)
        Return texto & extension
    End Function

    Public Overrides Function GetDescripcion() As String
        Return Operaciones.MayusculasYMinusculas_Descripcion
    End Function

    Public Overrides Function GetNewInstance() As Operacion
        Return New MayusculasYMinusculas
    End Function

    Public Overrides Function Operar(ByRef elems As List(Of RenombrarPreview)) As List(Of RenombrarPreview)
        For Each elem In elems
            elem.NombreNuevo = OperarSimple(elem.NombreNuevo)
        Next
        Return elems
    End Function
End Class
