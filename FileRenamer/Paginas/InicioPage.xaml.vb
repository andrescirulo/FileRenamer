Imports System.Globalization
Imports System.Windows.Threading

Class InicioPage
    Private Sub btnRenombrar_Click(sender As Object, e As RoutedEventArgs) Handles btnRenombrar.Click
        MainWindow.NavegarA(GetType(RenombrarPage))
    End Sub

    Private Sub btnSubtitulos_Click(sender As Object, e As RoutedEventArgs) Handles btnSubtitulos.Click
        MainWindow.NavegarA(GetType(SubtitulosPage))
    End Sub

    Private Sub btnMp3_Click(sender As Object, e As RoutedEventArgs) Handles btnMp3.Click
        MainWindow.NavegarA(GetType(Mp3Page))
    End Sub

    Private Sub btnConfiguracion_Click(sender As Object, e As RoutedEventArgs) Handles btnConfiguracion.Click
        MainWindow.NavegarA(GetType(ConfiguracionPage))
    End Sub

    Private Sub btnAcercaDe_Click(sender As Object, e As RoutedEventArgs) Handles btnAcercaDe.Click
        MainWindow.NavegarA(GetType(AcercaDePage))
    End Sub

    Private Sub InicioPage_Initialized(sender As Object, e As EventArgs) Handles Me.Initialized
        ComprobarIdioma()
    End Sub

    Private Sub ComprobarIdioma()
        Dim culture As CultureInfo = CultureInfo.CurrentUICulture
        Dim idioma = culture.TwoLetterISOLanguageName.ToLower
        infoIdioma.IsOpen = (idioma <> "es" And idioma <> "en")
    End Sub

    Dim timerClipboard As DispatcherTimer
    Private Sub btnMail_Click(sender As Object, e As RoutedEventArgs) Handles btnMail.Click
        timerClipboard = New DispatcherTimer()
        timerClipboard.Interval = TimeSpan.FromMilliseconds(500)
        AddHandler timerClipboard.Tick, AddressOf CopiarMail
        timerClipboard.Start()
    End Sub

    Private Async Sub CopiarMail()
        Try
            Clipboard.Clear()
            Clipboard.SetText("andres.cirulo@gmail.com")
            timerClipboard.Stop()
            Await Dialogos.MostrarMensaje("E-mail Address copied to the clipboard")
        Catch ex As Exception
        End Try
    End Sub

End Class
