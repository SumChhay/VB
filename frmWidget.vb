Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Public Class frmWidget

    Private Const WS_EX_TRANSPARENT As Integer = &H20
    Private Const WS_EX_LAYERED As Integer = &H80000
    Private Const GWL_EXSTYLE As Integer = -20

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function GetWindowLong(hWnd As IntPtr, nIndex As Integer) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function SetWindowLong(hWnd As IntPtr, nIndex As Integer, dwNewLong As Integer) As Integer
    End Function

    Private _settings As WidgetSettings
    Private _dragStart As Point
    Private _dragging As Boolean = False
    Private _notePanels As New List(Of Panel)()
    Private _scrollPanel As Panel
    Private _innerPanel As Panel
    Private _titleBar As Panel

    Public Sub New(settings As WidgetSettings)
        InitializeComponent()
        _settings = settings
        SetupWidget()
    End Sub

    Private Sub SetupWidget()
        Me.TopMost = _settings.AlwaysOnTop
        Me.ShowInTaskbar = False
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point(_settings.WindowX, _settings.WindowY)
        Me.Size = New Size(_settings.WindowWidth, _settings.WindowHeight)
        Me.Opacity = _settings.Opacity
        Me.BackColor = ParseColor(_settings.BackColor, Color.FromArgb(30, 30, 46))
        Me.DoubleBuffered = True
        Me.MinimumSize = New Size(160, 100)

        BuildTitleBar()
        BuildScrollArea()
        ApplyRoundedRegion()
        RebuildNotes()
        ApplyClickThrough(_settings.ClickThrough)
    End Sub

    Private Sub BuildTitleBar()
        _titleBar = New Panel()
        _titleBar.Dock = DockStyle.Top
        _titleBar.Height = 28
        _titleBar.BackColor = Color.FromArgb(40, 40, 60)
        _titleBar.Cursor = Cursors.SizeAll

        Dim lblDrag As New Label()
        lblDrag.Text = "Today  -  drag to move"
        lblDrag.ForeColor = Color.FromArgb(180, 180, 200)
        lblDrag.Font = New Font("Segoe UI", 8, FontStyle.Regular)
        lblDrag.AutoSize = False
        lblDrag.Dock = DockStyle.Fill
        lblDrag.TextAlign = ContentAlignment.MiddleLeft
        lblDrag.Padding = New Padding(6, 0, 0, 0)
        lblDrag.Cursor = Cursors.SizeAll

        Dim btnClose As New Button()
        btnClose.Text = "X"
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.Size = New Size(28, 28)
        btnClose.Dock = DockStyle.Right
        btnClose.ForeColor = Color.FromArgb(200, 80, 80)
        btnClose.BackColor = Color.Transparent
        btnClose.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnClose.Cursor = Cursors.Hand
        btnClose.FlatAppearance.BorderSize = 0
        AddHandler btnClose.Click, Sub(s, e) Me.Hide()

        _titleBar.Controls.Add(lblDrag)
        _titleBar.Controls.Add(btnClose)

        AddHandler _titleBar.MouseDown, AddressOf TitleBar_MouseDown
        AddHandler _titleBar.MouseMove, AddressOf TitleBar_MouseMove
        AddHandler _titleBar.MouseUp, AddressOf TitleBar_MouseUp
        AddHandler lblDrag.MouseDown, AddressOf TitleBar_MouseDown
        AddHandler lblDrag.MouseMove, AddressOf TitleBar_MouseMove
        AddHandler lblDrag.MouseUp, AddressOf TitleBar_MouseUp

        Me.Controls.Add(_titleBar)
    End Sub

    Private Sub BuildScrollArea()
        _scrollPanel = New Panel()
        _scrollPanel.Dock = DockStyle.Fill
        _scrollPanel.AutoScroll = True
        _scrollPanel.BackColor = Color.Transparent
        _scrollPanel.Padding = New Padding(4)

        _innerPanel = New Panel()
        _innerPanel.AutoSize = True
        _innerPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink
        _innerPanel.BackColor = Color.Transparent
        _innerPanel.Width = _settings.WindowWidth - 12

        _scrollPanel.Controls.Add(_innerPanel)
        Me.Controls.Add(_scrollPanel)
    End Sub

    Public Sub RefreshFromSettings(settings As WidgetSettings)
        _settings = settings
        Me.TopMost = settings.AlwaysOnTop
        Me.Opacity = settings.Opacity
        Me.BackColor = ParseColor(settings.BackColor, Color.FromArgb(30, 30, 46))
        ApplyClickThrough(settings.ClickThrough)
        ApplyRoundedRegion()
        RebuildNotes()
    End Sub

    Public Sub RebuildNotes()
        For Each p As Panel In _notePanels
            p.Dispose()
        Next
        _notePanels.Clear()
        _innerPanel.Controls.Clear()

        Dim yOffset As Integer = 0

        For Each note As NoteItem In _settings.Notes
            Dim notePanel As New Panel()
            notePanel.Width = _innerPanel.Width - 4
            notePanel.BackColor = Color.FromArgb(25, 255, 255, 255)
            notePanel.Padding = New Padding(4)

            Dim xContent As Integer = 6
            Dim contentWidth As Integer = notePanel.Width - 14

            If Not String.IsNullOrWhiteSpace(note.ImagePath) AndAlso File.Exists(note.ImagePath) Then
                Dim pb As New PictureBox()
                pb.SizeMode = PictureBoxSizeMode.Zoom
                pb.Size = New Size(note.ImageWidth, note.ImageHeight)
                pb.Location = New Point(6, 6)
                pb.BackColor = Color.Transparent
                Try
                    pb.Image = Image.FromFile(note.ImagePath)
                Catch
                End Try
                notePanel.Controls.Add(pb)
                xContent = pb.Right + 6
                contentWidth = notePanel.Width - xContent - 6
            End If

            Dim lbl As New Label()
            lbl.Text = If(String.IsNullOrWhiteSpace(note.Text), "(empty)", note.Text)
            lbl.ForeColor = ParseColor(note.TextColor, Color.White)
            lbl.Font = New Font("Segoe UI", note.FontSize,
                                If(note.Bold, FontStyle.Bold, FontStyle.Regular))
            lbl.MaximumSize = New Size(contentWidth, 0)
            lbl.AutoSize = True
            lbl.Location = New Point(xContent, 6)
            lbl.BackColor = Color.Transparent
            lbl.UseMnemonic = False
            notePanel.Controls.Add(lbl)

            Dim imgBottom As Integer = 0
            If notePanel.Controls.Count > 1 Then
                imgBottom = notePanel.Controls(0).Bottom
            End If
            notePanel.Height = Math.Max(imgBottom, lbl.Bottom) + 10
            notePanel.Location = New Point(2, yOffset)

            _innerPanel.Controls.Add(notePanel)
            _notePanels.Add(notePanel)
            yOffset += notePanel.Height + 4
        Next

        If _settings.Notes.Count = 0 Then
            Dim hint As New Label()
            hint.Text = "No notes yet." & vbCrLf & "Open Manager to add some!"
            hint.ForeColor = Color.FromArgb(120, 120, 150)
            hint.Font = New Font("Segoe UI", 9, FontStyle.Italic)
            hint.AutoSize = True
            hint.Location = New Point(10, 10)
            hint.BackColor = Color.Transparent
            _innerPanel.Controls.Add(hint)
            yOffset = hint.Bottom + 10
        End If

        _innerPanel.Height = yOffset
    End Sub

    Public Sub ApplyClickThrough(enable As Boolean)
        Dim style As Integer = GetWindowLong(Me.Handle, GWL_EXSTYLE)
        If enable Then
            SetWindowLong(Me.Handle, GWL_EXSTYLE, style Or WS_EX_TRANSPARENT Or WS_EX_LAYERED)
        Else
            SetWindowLong(Me.Handle, GWL_EXSTYLE, (style And Not WS_EX_TRANSPARENT) Or WS_EX_LAYERED)
        End If
    End Sub

    Private Sub ApplyRoundedRegion()
        Dim r As Integer = Math.Max(0, If(_settings?.BorderRadius, 0))
        If r = 0 Then
            Me.Region = Nothing
            Return
        End If
        Dim gp As New GraphicsPath()
        Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
        gp.AddArc(rect.X, rect.Y, r, r, 180, 90)
        gp.AddArc(rect.Right - r, rect.Y, r, r, 270, 90)
        gp.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90)
        gp.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90)
        gp.CloseFigure()
        Me.Region = New Region(gp)
    End Sub

    Private Function ParseColor(hex As String, fallback As Color) As Color
        Try
            Return ColorTranslator.FromHtml(hex)
        Catch
            Return fallback
        End Try
    End Function

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        ApplyRoundedRegion()
        If _innerPanel IsNot Nothing Then
            _innerPanel.Width = Me.ClientSize.Width - 12
            RebuildNotes()
        End If
    End Sub

    Private Sub TitleBar_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            _dragging = True
            Dim ctrl = TryCast(sender, Control)
            _dragStart = If(ctrl IsNot Nothing, ctrl.PointToScreen(e.Location), e.Location)
        End If
    End Sub

    Private Sub TitleBar_MouseMove(sender As Object, e As MouseEventArgs)
        If _dragging Then
            Dim ctrl = TryCast(sender, Control)
            Dim current As Point = If(ctrl IsNot Nothing, ctrl.PointToScreen(e.Location), e.Location)
            Me.Left += current.X - _dragStart.X
            Me.Top += current.Y - _dragStart.Y
            _dragStart = current
        End If
    End Sub

    Private Sub TitleBar_MouseUp(sender As Object, e As MouseEventArgs)
        _dragging = False
        _settings.WindowX = Me.Left
        _settings.WindowY = Me.Top
        SettingsManager.Save(_settings)
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        _settings.WindowX = Me.Left
        _settings.WindowY = Me.Top
        SettingsManager.Save(_settings)
        MyBase.OnFormClosing(e)
    End Sub

End Class