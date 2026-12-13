Public MustInherit Class Operacion

    Public MustOverride Sub AcomodarFormulario(ByRef container As OperacionesContainer)
    Public MustOverride Sub Armar(ByRef container As OperacionesContainer)
    Public MustOverride Function Operar(ByRef elems As List(Of RenombrarPreview)) As List(Of RenombrarPreview)
    Public MustOverride Property Nombre As String
    Public MustOverride Function GetDescripcion() As String
    Public MustOverride Function GetNewInstance() As Operacion

End Class
