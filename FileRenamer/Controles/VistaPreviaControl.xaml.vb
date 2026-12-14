Public Class VistaPreviaControl

    Public Sub New(elementos As IEnumerable(Of RenombrarPreview))
        InitializeComponent()
        For Each elem In elementos
            lst_vista_previa.Items.Add(elem)
        Next
    End Sub

End Class
