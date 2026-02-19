Imports System.IO
Imports Newtonsoft.Json

Public Class NoteItem
    Public Property Id As String = Guid.NewGuid().ToString()
    Public Property Text As String = ""
    Public Property ImagePath As String = ""
    Public Property ImageWidth As Integer = 80
    Public Property ImageHeight As Integer = 80
    Public Property TextColor As String = "#FFFFFF"
    Public Property FontSize As Single = 10.0F
    Public Property Bold As Boolean = False
End Class

Public Class WidgetSettings
    Public Property Notes As List(Of NoteItem) = New List(Of NoteItem)()
    Public Property WindowX As Integer = 100
    Public Property WindowY As Integer = 100
    Public Property WindowWidth As Integer = 320
    Public Property WindowHeight As Integer = 400
    Public Property Opacity As Double = 0.88
    Public Property ClickThrough As Boolean = False
    Public Property BackColor As String = "#1E1E2E"
    Public Property AlwaysOnTop As Boolean = True
    Public Property TargetScreen As Integer = 0
    Public Property BorderRadius As Integer = 12
End Class

Public Class SettingsManager

    Private Shared ReadOnly _settingsPath As String =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TodayWidget", "settings.json")

    Public Shared Function Load() As WidgetSettings
        Try
            If File.Exists(_settingsPath) Then
                Dim json As String = File.ReadAllText(_settingsPath)
                Dim s As WidgetSettings = JsonConvert.DeserializeObject(Of WidgetSettings)(json)
                If s IsNot Nothing Then Return s
            End If
        Catch
        End Try
        Return New WidgetSettings()
    End Function

    Public Shared Sub Save(settings As WidgetSettings)
        Try
            Dim dir As String = Path.GetDirectoryName(_settingsPath)
            If Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If
            Dim json As String = JsonConvert.SerializeObject(settings, Formatting.Indented)
            File.WriteAllText(_settingsPath, json)
        Catch
        End Try
    End Sub

    Public Shared ReadOnly Property SettingsPath As String
        Get
            Return _settingsPath
        End Get
    End Property

End Class