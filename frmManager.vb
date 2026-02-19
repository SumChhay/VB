Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports Microsoft.Win32

Public Class frmManager

    Private _settings As WidgetSettings
    Private _widget As frmWidget
    Private _selectedIndex As Integer = -1

    Private _listNotes As ListBox
    Private _txtNote As RichTextBox
    Private _lblImagePath As Label
    Private _picPreview As PictureBox
    Private _numImgW As NumericUpDown
    Private _numImgH As NumericUpDown
    Private _numFontSize As NumericUpDown
    Private _chkBold As CheckBox
    Private _btnTextColor As Button
    Private _lblTextColor As Label
    Private _trkOpacity As TrackBar
    Private _lblOpacity As Label
    Private _chkTopMost As CheckBox
    Private _chkClickThrough As CheckBox
    Private _chkAutoStart As CheckBox
    Private _btnColorPick As Button
    Private _lblBgColor As Label
    Private _cmbScreen As ComboBox
    Private _numBorderRadius As NumericUpDown
    Private _numWinW As NumericUpDown
    Private _numWinH As NumericUpDown

    Public Sub New()
        InitializeComponent()
        _settings = SettingsManager.Load()
        Me.Font = New Font("Segoe UI", 9)
        Me.BackColor = Color.FromArgb(30, 30, 46)
        Me.ForeColor = Color.FromArgb(220, 220, 240)
        BuildUI()
        LoadSettingsIntoUI()
        _widget = New frmWidget(_settings)
        _widget.Show()
    End Sub

    Private Sub BuildUI()
        Dim pLeft As New Panel()
        pLeft.Dock = DockStyle.Left
        pLeft.Width = 200
        pLeft.Padding = New Padding(8)
        pLeft.BackColor = Color.FromArgb(24, 24, 37)

        Dim lblTitle As New Label()
        lblTitle.Text = "NOTES"
        lblTitle.Dock = DockStyle.Top
        lblTitle.Height = 22
        lblTitle.ForeColor = Color.FromArgb(140, 140, 200)
        lblTitle.Font = New Font("Segoe UI", 8, FontStyle.Bold)

        _listNotes = New ListBox()
        _listNotes.Dock = DockStyle.Fill
        _listNotes.BackColor = Color.FromArgb(40, 40, 58)
        _listNotes.ForeColor = Color.FromArgb(220, 220, 240)
        _listNotes.BorderStyle = BorderStyle.None
        _listNotes.Font = New Font("Segoe UI", 9)
        AddHandler _listNotes.SelectedIndexChanged, AddressOf List_SelectedChanged

        Dim pCrud As New Panel()
        pCrud.Dock = DockStyle.Bottom
        pCrud.Height = 82

        Dim btnAdd As New Button()
        btnAdd.Text = "+ New"
        btnAdd.Left = 0
        btnAdd.Top = 4
        btnAdd.Width = 88
        btnAdd.Height = 32
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.BackColor = Color.FromArgb(50, 50, 80)
        btnAdd.ForeColor = Color.White
        btnAdd.Cursor = Cursors.Hand
        btnAdd.FlatAppearance.BorderSize = 0
        AddHandler btnAdd.Click, AddressOf BtnAdd_Click

        Dim btnDelete As New Button()
        btnDelete.Text = "Delete"
        btnDelete.Left = 96
        btnDelete.Top = 4
        btnDelete.Width = 88
        btnDelete.Height = 32
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.BackColor = Color.FromArgb(80, 40, 40)
        btnDelete.ForeColor = Color.White
        btnDelete.Cursor = Cursors.Hand
        btnDelete.FlatAppearance.BorderSize = 0
        AddHandler btnDelete.Click, AddressOf BtnDelete_Click

        Dim btnUp As New Button()
        btnUp.Text = "Move Up"
        btnUp.Left = 0
        btnUp.Top = 42
        btnUp.Width = 88
        btnUp.Height = 32
        btnUp.FlatStyle = FlatStyle.Flat
        btnUp.BackColor = Color.FromArgb(50, 50, 80)
        btnUp.ForeColor = Color.White
        btnUp.Cursor = Cursors.Hand
        btnUp.FlatAppearance.BorderSize = 0
        AddHandler btnUp.Click, AddressOf BtnUp_Click

        Dim btnDown As New Button()
        btnDown.Text = "Move Down"
        btnDown.Left = 96
        btnDown.Top = 42
        btnDown.Width = 88
        btnDown.Height = 32
        btnDown.FlatStyle = FlatStyle.Flat
        btnDown.BackColor = Color.FromArgb(50, 50, 80)
        btnDown.ForeColor = Color.White
        btnDown.Cursor = Cursors.Hand
        btnDown.FlatAppearance.BorderSize = 0
        AddHandler btnDown.Click, AddressOf BtnDown_Click

        pCrud.Controls.Add(btnAdd)
        pCrud.Controls.Add(btnDelete)
        pCrud.Controls.Add(btnUp)
        pCrud.Controls.Add(btnDown)

        pLeft.Controls.Add(_listNotes)
        pLeft.Controls.Add(pCrud)
        pLeft.Controls.Add(lblTitle)

        Dim pRight As New Panel()
        pRight.Dock = DockStyle.Fill
        pRight.Padding = New Padding(6)

        Dim tabs As New TabControl()
        tabs.Dock = DockStyle.Fill

        Dim tabEdit As New TabPage("Note Editor")
        tabEdit.BackColor = Color.FromArgb(30, 30, 46)
        tabEdit.Padding = New Padding(8)

        Dim tabSetting As New TabPage("Settings")
        tabSetting.BackColor = Color.FromArgb(30, 30, 46)
        tabSetting.Padding = New Padding(8)

        tabs.TabPages.Add(tabEdit)
        tabs.TabPages.Add(tabSetting)

        BuildEditorTab(tabEdit)
        BuildSettingsTab(tabSetting)

        pRight.Controls.Add(tabs)

        Dim pBottom As New Panel()
        pBottom.Dock = DockStyle.Bottom
        pBottom.Height = 44
        pBottom.BackColor = Color.FromArgb(20, 20, 32)

        Dim btnShow As New Button()
        btnShow.Text = "Show Widget"
        btnShow.Left = 8
        btnShow.Top = 8
        btnShow.Width = 110
        btnShow.Height = 28
        btnShow.FlatStyle = FlatStyle.Flat
        btnShow.BackColor = Color.FromArgb(60, 140, 80)
        btnShow.ForeColor = Color.White
        btnShow.Cursor = Cursors.Hand
        btnShow.FlatAppearance.BorderSize = 0
        AddHandler btnShow.Click, Sub(s, e)
                                      _widget.Show()
                                      _widget.BringToFront()
                                  End Sub

        Dim btnHide As New Button()
        btnHide.Text = "Hide Widget"
        btnHide.Left = 126
        btnHide.Top = 8
        btnHide.Width = 110
        btnHide.Height = 28
        btnHide.FlatStyle = FlatStyle.Flat
        btnHide.BackColor = Color.FromArgb(140, 60, 60)
        btnHide.ForeColor = Color.White
        btnHide.Cursor = Cursors.Hand
        btnHide.FlatAppearance.BorderSize = 0
        AddHandler btnHide.Click, Sub(s, e) _widget.Hide()

        Dim lblPath As New Label()
        lblPath.Text = "Settings: " & SettingsManager.SettingsPath
        lblPath.Left = 250
        lblPath.Top = 14
        lblPath.AutoSize = True
        lblPath.ForeColor = Color.FromArgb(80, 80, 120)
        lblPath.Font = New Font("Segoe UI", 7.5F)

        pBottom.Controls.Add(btnShow)
        pBottom.Controls.Add(btnHide)
        pBottom.Controls.Add(lblPath)

        Me.Controls.Add(pRight)
        Me.Controls.Add(pLeft)
        Me.Controls.Add(pBottom)
    End Sub

    Private Sub BuildEditorTab(tab As TabPage)
        Dim y As Integer = 8

        tab.Controls.Add(MakeLbl("Note text:", 8, y))
        y += 20

        _txtNote = New RichTextBox()
        _txtNote.Left = 8
        _txtNote.Top = y
        _txtNote.Width = 460
        _txtNote.Height = 120
        _txtNote.BackColor = Color.FromArgb(42, 42, 60)
        _txtNote.ForeColor = Color.FromArgb(230, 230, 250)
        _txtNote.BorderStyle = BorderStyle.FixedSingle
        _txtNote.Font = New Font("Segoe UI", 10)
        _txtNote.AcceptsTab = True
        _txtNote.ScrollBars = RichTextBoxScrollBars.Vertical
        _txtNote.AllowDrop = True
        tab.Controls.Add(_txtNote)
        y += 130

        tab.Controls.Add(MakeLbl("Font size:", 8, y))

        _numFontSize = New NumericUpDown()
        _numFontSize.Left = 80
        _numFontSize.Top = y - 2
        _numFontSize.Width = 58
        _numFontSize.Minimum = 7
        _numFontSize.Maximum = 36
        _numFontSize.Value = 10
        _numFontSize.BackColor = Color.FromArgb(42, 42, 60)
        _numFontSize.ForeColor = Color.White
        _numFontSize.BorderStyle = BorderStyle.FixedSingle
        tab.Controls.Add(_numFontSize)

        _chkBold = New CheckBox()
        _chkBold.Text = "Bold"
        _chkBold.Left = 150
        _chkBold.Top = y
        _chkBold.AutoSize = True
        _chkBold.ForeColor = Color.White
        tab.Controls.Add(_chkBold)

        tab.Controls.Add(MakeLbl("Text colour:", 220, y))

        _btnTextColor = New Button()
        _btnTextColor.Left = 300
        _btnTextColor.Top = y - 1
        _btnTextColor.Size = New Size(26, 22)
        _btnTextColor.FlatStyle = FlatStyle.Flat
        _btnTextColor.BackColor = Color.White
        _btnTextColor.Cursor = Cursors.Hand
        _btnTextColor.FlatAppearance.BorderSize = 1
        AddHandler _btnTextColor.Click, AddressOf BtnTextColor_Click
        tab.Controls.Add(_btnTextColor)

        _lblTextColor = New Label()
        _lblTextColor.Left = 332
        _lblTextColor.Top = y + 3
        _lblTextColor.AutoSize = True
        _lblTextColor.ForeColor = Color.Gray
        _lblTextColor.Text = "#FFFFFF"
        tab.Controls.Add(_lblTextColor)
        y += 32

        tab.Controls.Add(MakeLbl("Image / GIF:", 8, y))
        y += 20

        _lblImagePath = New Label()
        _lblImagePath.Left = 8
        _lblImagePath.Top = y
        _lblImagePath.Width = 330
        _lblImagePath.Height = 22
        _lblImagePath.Text = "(none)"
        _lblImagePath.ForeColor = Color.Gray
        _lblImagePath.BackColor = Color.FromArgb(42, 42, 60)
        _lblImagePath.AutoEllipsis = True
        _lblImagePath.BorderStyle = BorderStyle.FixedSingle
        tab.Controls.Add(_lblImagePath)

        Dim btnBrowse As New Button()
        btnBrowse.Text = "Browse..."
        btnBrowse.Left = 346
        btnBrowse.Top = y - 1
        btnBrowse.Width = 80
        btnBrowse.Height = 24
        btnBrowse.FlatStyle = FlatStyle.Flat
        btnBrowse.BackColor = Color.FromArgb(70, 70, 120)
        btnBrowse.ForeColor = Color.White
        btnBrowse.Cursor = Cursors.Hand
        btnBrowse.FlatAppearance.BorderSize = 0
        AddHandler btnBrowse.Click, AddressOf BtnBrowse_Click
        tab.Controls.Add(btnBrowse)

        Dim btnClear As New Button()
        btnClear.Text = "X"
        btnClear.Left = 432
        btnClear.Top = y - 1
        btnClear.Width = 26
        btnClear.Height = 24
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.BackColor = Color.FromArgb(100, 40, 40)
        btnClear.ForeColor = Color.White
        btnClear.Cursor = Cursors.Hand
        btnClear.FlatAppearance.BorderSize = 0
        AddHandler btnClear.Click, Sub(s, e)
                                       _lblImagePath.Text = "(none)"
                                       _picPreview.Image = Nothing
                                   End Sub
        tab.Controls.Add(btnClear)
        y += 30

        tab.Controls.Add(MakeLbl("Img W:", 8, y))

        _numImgW = New NumericUpDown()
        _numImgW.Left = 58
        _numImgW.Top = y - 2
        _numImgW.Width = 58
        _numImgW.Minimum = 20
        _numImgW.Maximum = 400
        _numImgW.Value = 80
        _numImgW.BackColor = Color.FromArgb(42, 42, 60)
        _numImgW.ForeColor = Color.White
        _numImgW.BorderStyle = BorderStyle.FixedSingle
        tab.Controls.Add(_numImgW)

        tab.Controls.Add(MakeLbl("H:", 126, y))

        _numImgH = New NumericUpDown()
        _numImgH.Left = 142
        _numImgH.Top = y - 2
        _numImgH.Width = 58
        _numImgH.Minimum = 20
        _numImgH.Maximum = 400
        _numImgH.Value = 80
        _numImgH.BackColor = Color.FromArgb(42, 42, 60)
        _numImgH.ForeColor = Color.White
        _numImgH.BorderStyle = BorderStyle.FixedSingle
        tab.Controls.Add(_numImgH)
        y += 36

        Dim btnSave As New Button()
        btnSave.Text = "Save Note"
        btnSave.Left = 8
        btnSave.Top = y
        btnSave.Width = 120
        btnSave.Height = 30
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.BackColor = Color.FromArgb(60, 110, 200)
        btnSave.ForeColor = Color.White
        btnSave.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnSave.Cursor = Cursors.Hand
        btnSave.FlatAppearance.BorderSize = 0
        AddHandler btnSave.Click, AddressOf BtnSave_Click
        tab.Controls.Add(btnSave)
        y += 42

        tab.Controls.Add(MakeLbl("Image preview:", 8, y))
        y += 20

        _picPreview = New PictureBox()
        _picPreview.Left = 8
        _picPreview.Top = y
        _picPreview.Size = New Size(120, 90)
        _picPreview.SizeMode = PictureBoxSizeMode.Zoom
        _picPreview.BackColor = Color.FromArgb(42, 42, 60)
        _picPreview.BorderStyle = BorderStyle.FixedSingle
        tab.Controls.Add(_picPreview)

        tab.AllowDrop = True
        AddHandler tab.DragEnter, AddressOf Tab_DragEnter
        AddHandler tab.DragDrop, AddressOf Tab_DragDrop
    End Sub

    Private Sub BuildSettingsTab(tab As TabPage)
        Dim y As Integer = 10

        tab.Controls.Add(MakeLbl("Opacity:", 8, y))

        _lblOpacity = New Label()
        _lblOpacity.Left = 80
        _lblOpacity.Top = y
        _lblOpacity.Width = 44
        _lblOpacity.ForeColor = Color.White
        _lblOpacity.Text = "88%"
        tab.Controls.Add(_lblOpacity)
        y += 22

        _trkOpacity = New TrackBar()
        _trkOpacity.Left = 8
        _trkOpacity.Top = y
        _trkOpacity.Width = 300
        _trkOpacity.Height = 32
        _trkOpacity.Minimum = 10
        _trkOpacity.Maximum = 100
        _trkOpacity.Value = 88
        _trkOpacity.TickFrequency = 10
        _trkOpacity.BackColor = Color.FromArgb(30, 30, 46)
        AddHandler _trkOpacity.Scroll, AddressOf TrkOpacity_Scroll
        tab.Controls.Add(_trkOpacity)
        y += 42

        tab.Controls.Add(MakeLbl("Background colour:", 8, y))

        _btnColorPick = New Button()
        _btnColorPick.Left = 148
        _btnColorPick.Top = y - 1
        _btnColorPick.Size = New Size(26, 22)
        _btnColorPick.FlatStyle = FlatStyle.Flat
        _btnColorPick.BackColor = Color.FromArgb(30, 30, 46)
        _btnColorPick.Cursor = Cursors.Hand
        _btnColorPick.FlatAppearance.BorderSize = 1
        AddHandler _btnColorPick.Click, AddressOf BtnBgColor_Click
        tab.Controls.Add(_btnColorPick)

        _lblBgColor = New Label()
        _lblBgColor.Left = 182
        _lblBgColor.Top = y + 3
        _lblBgColor.AutoSize = True
        _lblBgColor.ForeColor = Color.Gray
        _lblBgColor.Text = "#1E1E2E"
        tab.Controls.Add(_lblBgColor)
        y += 34

        tab.Controls.Add(MakeLbl("Corner radius:", 8, y))

        _numBorderRadius = New NumericUpDown()
        _numBorderRadius.Left = 108
        _numBorderRadius.Top = y - 2
        _numBorderRadius.Width = 58
        _numBorderRadius.Minimum = 0
        _numBorderRadius.Maximum = 40
        _numBorderRadius.Value = 12
        _numBorderRadius.BackColor = Color.FromArgb(42, 42, 60)
        _numBorderRadius.ForeColor = Color.White
        _numBorderRadius.BorderStyle = BorderStyle.FixedSingle
        AddHandler _numBorderRadius.ValueChanged, AddressOf NumRadius_Changed
        tab.Controls.Add(_numBorderRadius)
        y += 34

        _chkTopMost = New CheckBox()
        _chkTopMost.Text = "Always on top"
        _chkTopMost.Left = 8
        _chkTopMost.Top = y
        _chkTopMost.AutoSize = True
        _chkTopMost.ForeColor = Color.White
        _chkTopMost.Checked = True
        AddHandler _chkTopMost.CheckedChanged, AddressOf ChkTopMost_Changed
        tab.Controls.Add(_chkTopMost)
        y += 28

        _chkClickThrough = New CheckBox()
        _chkClickThrough.Text = "Click-through (mouse passes through widget)"
        _chkClickThrough.Left = 8
        _chkClickThrough.Top = y
        _chkClickThrough.AutoSize = True
        _chkClickThrough.ForeColor = Color.White
        AddHandler _chkClickThrough.CheckedChanged, AddressOf ChkClickThrough_Changed
        tab.Controls.Add(_chkClickThrough)
        y += 28

        _chkAutoStart = New CheckBox()
        _chkAutoStart.Text = "Start with Windows"
        _chkAutoStart.Left = 8
        _chkAutoStart.Top = y
        _chkAutoStart.AutoSize = True
        _chkAutoStart.ForeColor = Color.White
        AddHandler _chkAutoStart.CheckedChanged, AddressOf ChkAutoStart_Changed
        tab.Controls.Add(_chkAutoStart)
        y += 34

        tab.Controls.Add(MakeLbl("Target screen:", 8, y))

        _cmbScreen = New ComboBox()
        _cmbScreen.Left = 108
        _cmbScreen.Top = y - 2
        _cmbScreen.Width = 160
        _cmbScreen.DropDownStyle = ComboBoxStyle.DropDownList
        _cmbScreen.BackColor = Color.FromArgb(42, 42, 60)
        _cmbScreen.ForeColor = Color.White
        _cmbScreen.FlatStyle = FlatStyle.Flat
        For i As Integer = 0 To Screen.AllScreens.Length - 1
            Dim lbl As String = "Screen " & (i + 1).ToString()
            If Screen.AllScreens(i).Primary Then lbl &= " (Primary)"
            _cmbScreen.Items.Add(lbl)
        Next
        _cmbScreen.SelectedIndex = 0
        AddHandler _cmbScreen.SelectedIndexChanged, AddressOf CmbScreen_Changed
        tab.Controls.Add(_cmbScreen)
        y += 34

        tab.Controls.Add(MakeLbl("Widget W:", 8, y))

        _numWinW = New NumericUpDown()
        _numWinW.Left = 76
        _numWinW.Top = y - 2
        _numWinW.Width = 68
        _numWinW.Minimum = 100
        _numWinW.Maximum = 1200
        _numWinW.Value = 320
        _numWinW.BackColor = Color.FromArgb(42, 42, 60)
        _numWinW.ForeColor = Color.White
        _numWinW.BorderStyle = BorderStyle.FixedSingle
        AddHandler _numWinW.ValueChanged, AddressOf NumWinSize_Changed
        tab.Controls.Add(_numWinW)

        tab.Controls.Add(MakeLbl("H:", 156, y))

        _numWinH = New NumericUpDown()
        _numWinH.Left = 172
        _numWinH.Top = y - 2
        _numWinH.Width = 68
        _numWinH.Minimum = 100
        _numWinH.Maximum = 1200
        _numWinH.Value = 400
        _numWinH.BackColor = Color.FromArgb(42, 42, 60)
        _numWinH.ForeColor = Color.White
        _numWinH.BorderStyle = BorderStyle.FixedSingle
        AddHandler _numWinH.ValueChanged, AddressOf NumWinSize_Changed
        tab.Controls.Add(_numWinH)
        y += 36

        Dim btnApply As New Button()
        btnApply.Text = "Apply and Refresh Widget"
        btnApply.Left = 8
        btnApply.Top = y
        btnApply.Width = 190
        btnApply.Height = 30
        btnApply.FlatStyle = FlatStyle.Flat
        btnApply.BackColor = Color.FromArgb(70, 120, 180)
        btnApply.ForeColor = Color.White
        btnApply.Cursor = Cursors.Hand
        btnApply.FlatAppearance.BorderSize = 0
        AddHandler btnApply.Click, Sub(s, e)
                                       _widget.RefreshFromSettings(_settings)
                                       SettingsManager.Save(_settings)
                                   End Sub
        tab.Controls.Add(btnApply)
    End Sub

    Private Sub LoadSettingsIntoUI()
        _trkOpacity.Value = CInt(_settings.Opacity * 100)
        _lblOpacity.Text = _trkOpacity.Value & "%"
        _chkTopMost.Checked = _settings.AlwaysOnTop
        _chkClickThrough.Checked = _settings.ClickThrough
        _chkAutoStart.Checked = IsAutoStartEnabled()
        _numBorderRadius.Value = Math.Max(0, Math.Min(40, _settings.BorderRadius))
        _numWinW.Value = Math.Max(100, Math.Min(1200, _settings.WindowWidth))
        _numWinH.Value = Math.Max(100, Math.Min(1200, _settings.WindowHeight))
        Try
            _btnColorPick.BackColor = ColorTranslator.FromHtml(_settings.BackColor)
            _lblBgColor.Text = _settings.BackColor
        Catch
        End Try
        Dim si As Integer = Math.Max(0, Math.Min(_settings.TargetScreen, Screen.AllScreens.Length - 1))
        _cmbScreen.SelectedIndex = si
        RebuildList()
    End Sub

    Private Sub RebuildList()
        _listNotes.Items.Clear()
        For Each note As NoteItem In _settings.Notes
            Dim preview As String = note.Text.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace(vbCr, " ").Trim()
            If String.IsNullOrWhiteSpace(preview) Then
                preview = If(Not String.IsNullOrWhiteSpace(note.ImagePath), "[image only]", "(empty)")
            End If
            If preview.Length > 32 Then preview = preview.Substring(0, 32) & "..."
            _listNotes.Items.Add(preview)
        Next
    End Sub

    Private Sub List_SelectedChanged(sender As Object, e As EventArgs)
        _selectedIndex = _listNotes.SelectedIndex
        If _selectedIndex < 0 OrElse _selectedIndex >= _settings.Notes.Count Then
            ClearEditor()
            Return
        End If
        Dim note As NoteItem = _settings.Notes(_selectedIndex)
        _txtNote.Text = note.Text
        _lblImagePath.Text = If(String.IsNullOrWhiteSpace(note.ImagePath), "(none)", note.ImagePath)
        _numImgW.Value = Math.Max(20, Math.Min(400, note.ImageWidth))
        _numImgH.Value = Math.Max(20, Math.Min(400, note.ImageHeight))
        _numFontSize.Value = Math.Max(7, Math.Min(36, CDec(note.FontSize)))
        _chkBold.Checked = note.Bold
        Try
            _btnTextColor.BackColor = ColorTranslator.FromHtml(note.TextColor)
        Catch
            _btnTextColor.BackColor = Color.White
        End Try
        _lblTextColor.Text = note.TextColor
        If Not String.IsNullOrWhiteSpace(note.ImagePath) AndAlso File.Exists(note.ImagePath) Then
            Try
                _picPreview.Image = Image.FromFile(note.ImagePath)
            Catch
                _picPreview.Image = Nothing
            End Try
        Else
            _picPreview.Image = Nothing
        End If
    End Sub

    Private Sub ClearEditor()
        _txtNote.Text = ""
        _lblImagePath.Text = "(none)"
        _picPreview.Image = Nothing
    End Sub

    Private Sub BtnAdd_Click(sender As Object, e As EventArgs)
        Dim note As New NoteItem()
        note.Text = "New note"
        _settings.Notes.Add(note)
        RebuildList()
        _listNotes.SelectedIndex = _settings.Notes.Count - 1
        SettingsManager.Save(_settings)
        _widget.RebuildNotes()
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs)
        If _selectedIndex < 0 OrElse _selectedIndex >= _settings.Notes.Count Then Return
        _settings.Notes.RemoveAt(_selectedIndex)
        _selectedIndex = -1
        ClearEditor()
        RebuildList()
        SettingsManager.Save(_settings)
        _widget.RebuildNotes()
    End Sub

    Private Sub BtnUp_Click(sender As Object, e As EventArgs)
        If _selectedIndex < 1 Then Return
        Dim tmp As NoteItem = _settings.Notes(_selectedIndex)
        _settings.Notes(_selectedIndex) = _settings.Notes(_selectedIndex - 1)
        _settings.Notes(_selectedIndex - 1) = tmp
        Dim newIdx As Integer = _selectedIndex - 1
        RebuildList()
        _listNotes.SelectedIndex = newIdx
        SettingsManager.Save(_settings)
        _widget.RebuildNotes()
    End Sub

    Private Sub BtnDown_Click(sender As Object, e As EventArgs)
        If _selectedIndex < 0 OrElse _selectedIndex >= _settings.Notes.Count - 1 Then Return
        Dim tmp As NoteItem = _settings.Notes(_selectedIndex)
        _settings.Notes(_selectedIndex) = _settings.Notes(_selectedIndex + 1)
        _settings.Notes(_selectedIndex + 1) = tmp
        Dim newIdx As Integer = _selectedIndex + 1
        RebuildList()
        _listNotes.SelectedIndex = newIdx
        SettingsManager.Save(_settings)
        _widget.RebuildNotes()
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs)
        If _selectedIndex < 0 OrElse _selectedIndex >= _settings.Notes.Count Then
            MessageBox.Show("Select a note first, or click '+ New'.",
                            "No note selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim note As NoteItem = _settings.Notes(_selectedIndex)
        note.Text = _txtNote.Text
        note.ImagePath = If(_lblImagePath.Text = "(none)", "", _lblImagePath.Text)
        note.ImageWidth = CInt(_numImgW.Value)
        note.ImageHeight = CInt(_numImgH.Value)
        note.FontSize = CSng(_numFontSize.Value)
        note.Bold = _chkBold.Checked
        note.TextColor = ColorToHex(_btnTextColor.BackColor)
        RebuildList()
        _listNotes.SelectedIndex = _selectedIndex
        SettingsManager.Save(_settings)
        _widget.RebuildNotes()
    End Sub

    Private Sub BtnBrowse_Click(sender As Object, e As EventArgs)
        Using ofd As New OpenFileDialog()
            ofd.Title = "Select Image or GIF"
            ofd.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All Files|*.*"
            If ofd.ShowDialog() = DialogResult.OK Then
                SetImagePath(ofd.FileName)
            End If
        End Using
    End Sub

    Private Sub Tab_DragEnter(sender As Object, e As DragEventArgs)
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            e.Effect = DragDropEffects.Copy
        End If
    End Sub

    Private Sub Tab_DragDrop(sender As Object, e As DragEventArgs)
        Dim files() As String = CType(e.Data.GetData(DataFormats.FileDrop), String())
        If files IsNot Nothing AndAlso files.Length > 0 Then
            SetImagePath(files(0))
        End If
    End Sub

    Private Sub SetImagePath(path As String)
        _lblImagePath.Text = path
        Try
            _picPreview.Image = Image.FromFile(path)
        Catch
            _picPreview.Image = Nothing
        End Try
    End Sub

    Private Sub TrkOpacity_Scroll(sender As Object, e As EventArgs)
        _lblOpacity.Text = _trkOpacity.Value & "%"
        _settings.Opacity = _trkOpacity.Value / 100.0
        _widget.Opacity = _settings.Opacity
        SettingsManager.Save(_settings)
    End Sub

    Private Sub BtnBgColor_Click(sender As Object, e As EventArgs)
        Using cd As New ColorDialog()
            cd.Color = _btnColorPick.BackColor
            If cd.ShowDialog() = DialogResult.OK Then
                _btnColorPick.BackColor = cd.Color
                _lblBgColor.Text = ColorToHex(cd.Color)
                _settings.BackColor = _lblBgColor.Text
                _widget.BackColor = cd.Color
                SettingsManager.Save(_settings)
            End If
        End Using
    End Sub

    Private Sub BtnTextColor_Click(sender As Object, e As EventArgs)
        Using cd As New ColorDialog()
            cd.Color = _btnTextColor.BackColor
            If cd.ShowDialog() = DialogResult.OK Then
                _btnTextColor.BackColor = cd.Color
                _lblTextColor.Text = ColorToHex(cd.Color)
            End If
        End Using
    End Sub

    Private Sub NumRadius_Changed(sender As Object, e As EventArgs)
        _settings.BorderRadius = CInt(_numBorderRadius.Value)
        _widget.RefreshFromSettings(_settings)
        SettingsManager.Save(_settings)
    End Sub

    Private Sub ChkTopMost_Changed(sender As Object, e As EventArgs)
        _settings.AlwaysOnTop = _chkTopMost.Checked
        _widget.TopMost = _chkTopMost.Checked
        SettingsManager.Save(_settings)
    End Sub

    Private Sub ChkClickThrough_Changed(sender As Object, e As EventArgs)
        _settings.ClickThrough = _chkClickThrough.Checked
        _widget?.ApplyClickThrough(If(_chkClickThrough?.Checked, False))
        SettingsManager.Save(_settings)
    End Sub

    Private Sub ChkAutoStart_Changed(sender As Object, e As EventArgs)
        Try
            Using reg = Registry.CurrentUser.OpenSubKey(
                "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", True)
                If _chkAutoStart.Checked Then
                    reg.SetValue("TodayWidget", """" & Application.ExecutablePath & """")
                Else
                    If reg.GetValue("TodayWidget") IsNot Nothing Then
                        reg.DeleteValue("TodayWidget")
                    End If
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Registry error: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub CmbScreen_Changed(sender As Object, e As EventArgs)
        _settings.TargetScreen = _cmbScreen.SelectedIndex
        SettingsManager.Save(_settings)
    End Sub

    Private Sub NumWinSize_Changed(sender As Object, e As EventArgs)
        _settings.WindowWidth = CInt(_numWinW.Value)
        _settings.WindowHeight = CInt(_numWinH.Value)
        _widget.Width = _settings.WindowWidth
        _widget.Height = _settings.WindowHeight
        SettingsManager.Save(_settings)
    End Sub

    Private Function IsAutoStartEnabled() As Boolean
        Try
            Using reg = Registry.CurrentUser.OpenSubKey(
                "SOFTWARE\Microsoft\Windows\CurrentVersion\Run", False)
                Return reg IsNot Nothing AndAlso reg.GetValue("TodayWidget") IsNot Nothing
            End Using
        Catch
            Return False
        End Try
    End Function

    Private Function ColorToHex(c As Color) As String
        Return "#" & c.R.ToString("X2") & c.G.ToString("X2") & c.B.ToString("X2")
    End Function

    Private Function MakeLbl(text As String, x As Integer, y As Integer) As Label
        Dim l As New Label()
        l.Text = text
        l.Left = x
        l.Top = y + 2
        l.AutoSize = True
        l.ForeColor = Color.FromArgb(160, 160, 200)
        Return l
    End Function

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        _settings.WindowX = _widget.Left
        _settings.WindowY = _widget.Top
        SettingsManager.Save(_settings)
        _widget.Dispose()
        MyBase.OnFormClosing(e)
    End Sub

End Class