Public Interface OperacionesContainerListener

    Sub OnOperacionAgregada(op As Operacion, count As Integer, container As OperacionesContainer)
    Sub OnOperacionQuitada(op As Object, count As Integer, container As OperacionesContainer)

End Interface
