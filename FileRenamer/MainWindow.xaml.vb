Imports Wpf.Ui.Appearance
Imports Wpf.Ui.Controls

Class MainWindow

    Shared Sub New()
        ' Cada página que se carga en el NavigationView ajusta el scroll del contenedor
        EventManager.RegisterClassHandler(GetType(Page), FrameworkElement.LoadedEvent, New RoutedEventHandler(AddressOf Pagina_Loaded))
    End Sub

    ''' <summary>
    ''' WPF-UI envuelve las páginas en un ScrollViewer que les da altura infinita, y así las listas crecen sin límite.
    ''' Las páginas marcadas con ScrollViewer.CanContentScroll="True" manejan su propio scroll:
    ''' para ellas se desactiva el scroll vertical del contenedor y toman el alto de la ventana.
    ''' </summary>
    Private Shared Sub Pagina_Loaded(sender As Object, e As RoutedEventArgs)
        Dim pagina = DirectCast(sender, Page)
        Dim padre As DependencyObject = VisualTreeHelper.GetParent(pagina)
        While padre IsNot Nothing AndAlso TypeOf padre IsNot ScrollViewer
            padre = VisualTreeHelper.GetParent(padre)
        End While
        If padre Is Nothing Then
            Return
        End If
        Dim scroll = DirectCast(padre, ScrollViewer)
        scroll.VerticalScrollBarVisibility = If(ScrollViewer.GetCanContentScroll(pagina), ScrollBarVisibility.Disabled, ScrollBarVisibility.Auto)
    End Sub

    Public Shared INSTANCE As MainWindow

    Public Sub New()
        InitializeComponent()
        INSTANCE = Me
        AplicarTemaDelSistema()
    End Sub

    Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
        ' Sigue los cambios de tema claro/oscuro de Windows mientras la app está abierta
        SystemThemeWatcher.Watch(Me, WindowBackdropType.Mica, True)

        Inicializar()
        NavegarA(GetType(InicioPage))
    End Sub

    Private Shared Sub AplicarTemaDelSistema()
        Dim tema As ApplicationTheme = ApplicationTheme.Light
        Select Case ApplicationThemeManager.GetSystemTheme()
            Case SystemTheme.Dark, SystemTheme.Glow, SystemTheme.CapturedMotion
                tema = ApplicationTheme.Dark
        End Select
        ApplicationThemeManager.Apply(tema, WindowBackdropType.Mica, True)
    End Sub

    ''' <summary>Navega a la página indicada y marca su ítem en el menú lateral.</summary>
    Public Shared Sub NavegarA(tipoPagina As Type)
        If INSTANCE IsNot Nothing Then
            INSTANCE.BarraNavegacion.Navigate(tipoPagina)
        End If
    End Sub

    ''' <summary>Host donde se muestran los diálogos (vista previa, mensajes).</summary>
    Public Shared ReadOnly Property DialogHost As ContentDialogHost
        Get
            Return INSTANCE.RootDialogHost
        End Get
    End Property

    Public Shared Sub SetToolbarUpdateVisible(Visible As Boolean)
        If INSTANCE IsNot Nothing Then
            INSTANCE.infoActualizacion.IsOpen = Visible
        End If
    End Sub

    Private Sub infoActualizacion_MouseUp(sender As Object, e As MouseButtonEventArgs) Handles infoActualizacion.MouseUp
        NavegarA(GetType(AcercaDePage))
        infoActualizacion.IsOpen = False
    End Sub

End Class
