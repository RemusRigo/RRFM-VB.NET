Imports System.IO

Public Class frmFM
   Inherits Form

   Private FM As New FileManager
   Private _busy As Boolean

   Private ActivePanel As ctrlFilePanel

   ' The panel that is not active: target for copy/move
   Private ReadOnly Property OtherPanel As ctrlFilePanel
      Get
         Return If(ActivePanel Is pnlLeft, pnlRight, pnlLeft)
      End Get
   End Property

   '-----------------------------------------------------------------------------------------------
   Private Sub LoadSettings()
      AppSettings.Load()
      With AppSettings.Current
         Me.Location = .appLocation
         Me.Size = .appSize
         SplitContainer.SplitterDistance = .splitter
         pnlLeft.LoadPath(.pathLeft)
         pnlRight.LoadPath(.pathRight)
      End With
   End Sub

   '-----------------------------------------------------------------------------------------------
   Private Sub SaveSettings()
      With AppSettings.Current
         .pathLeft = pnlLeft.CurrentPath
         .pathRight = pnlRight.CurrentPath
         .appLocation = Me.Location
         .appSize = Me.Size
         .splitter = SplitContainer.SplitterDistance
      End With
      AppSettings.Save()
   End Sub

   '-----------------------------------------------------------------------------------------------
   Private Sub SetActivePanel(panel As ctrlFilePanel)
      ActivePanel = panel
      pnlLeft.IsActive = (panel Is pnlLeft)
      pnlRight.IsActive = (panel Is pnlRight)
   End Sub

   '----------------------------------------------------------------------------------------------
   ' ProcessCmdKey
   Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
      Select Case keyData

         Case Keys.F5
            RunOperation(Mode.Copy)
            Return True

         Case Keys.F6
            RunOperation(Mode.Move)
            Return True

         Case Keys.F7
            _CreateFolder()

         Case Keys.F8
            RunOperation(Mode.Delete) ' Delete Files/Folders: Recycle Bin
            Return True

         Case Keys.Delete
            RunOperation(Mode.Delete) ' Delete Files/Folders: Recycle Bin
            Return True

         Case Keys.Shift Or Keys.Delete
            RunOperation(Mode.Delete, recycle:=False) ' Delete Files/Folders: permanently
            Return True

         Case Keys.Tab
            OtherPanel.FocusList()
            Return True

      End Select
      Return MyBase.ProcessCmdKey(msg, keyData)
   End Function

   '----------------------------------------------------------------------------------------------
   ' mnuFM_File_Exit: Click
   Private Sub mnuFM_File_Exit_Click(sender As Object, e As EventArgs) Handles mnuFM_File_Exit.Click
      'Application.Exit() ' close all open forms and terminate the application
      Me.Close() ' Trigger FormClosing/FormClosed
   End Sub

   '----------------------------------------------------------------------------------------------
   ' mnuFM_Settings_All: Click
   Private Sub mnuFM_Settings_All_Click(sender As Object, e As EventArgs) Handles mnuFM_Settings_All.Click
      Using frm As New frmCfg
         frm.ShowDialog(Me)
      End Using
   End Sub

   '----------------------------------------------------------------------------------------------
   ' tsBtnSettings: Click
   Private Sub tsBtnSettings_Click(sender As Object, e As EventArgs) Handles tsBtnSettings.Click
      mnuFM_Settings_All.PerformClick()
   End Sub

   '----------------------------------------------------------------------------------------------
   ' Panels: PanelActivated (file list got the focus)
   Private Sub Panel_PanelActivated(sender As Object, e As EventArgs) Handles pnlLeft.PanelActivated, pnlRight.PanelActivated
      SetActivePanel(DirectCast(sender, ctrlFilePanel))
   End Sub

   '----------------------------------------------------------------------------------------------
   ' Panels: MarkedChanged (INS)
   Private Sub Panel_MarkedChanged(sender As Object, e As EventArgs) Handles pnlLeft.MarkedChanged, pnlRight.MarkedChanged
      tsStatusLabelInfo.Text = DirectCast(sender, ctrlFilePanel).MarkedItems.Count & " selected files/folders"
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmFM: onClose
   Private Sub frmFM_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
      SaveSettings()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmFM: onLoad
   Private Sub frmFM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      LoadSettings()
      SetActivePanel(pnlLeft)

      Me.Text = appTitle
      tsStatusLabelAppInfo.Text = appTitle
   End Sub

   '===============================================================================================


   '----------------------------------------------------------------------------------------------
   Public Sub _CreateFolder()
      Dim folderName As String = InputBox("Enter folder name:", "Create folder")
      FM.CreateFolder(Path.Combine(ActivePanel.CurrentPath, folderName))
      ActivePanel.Reload()
   End Sub

   '----------------------------------------------------------------------------------------------
   ' Guard against re-entry (key repeat while the dialog is opening)
   Private Sub RunOperation(mode As Mode, Optional recycle As Boolean = True)
      If _busy Then Exit Sub
      _busy = True
      Try
         If mode = Mode.Delete Then
            _DeleteItems(recycle)
         Else
            _CopyMoveItems(mode)
         End If
      Finally
         _busy = False
      End Try
   End Sub

   Public Sub _CopyMoveItems(mode As Mode)
      Dim items = ActivePanel.GetItemsToProcess()
      If items.Count = 0 Then Exit Sub

      Dim targetPath As String = OtherPanel.CurrentPath
      If String.Equals(ActivePanel.CurrentPath.TrimEnd("\"c), targetPath.TrimEnd("\"c),
                         StringComparison.OrdinalIgnoreCase) Then
         MessageBox.Show("Source and target folders are the same.")
         Exit Sub
      End If

      Using frm As New frmCopyMoveDelete(mode, items, targetPath)
         frm.ShowDialog(Me)
      End Using

      ClearMarksAndReload()
   End Sub

   Public Sub _DeleteItems(recycle As Boolean)
      Dim items = ActivePanel.GetItemsToProcess()
      If items.Count = 0 Then Exit Sub

      Dim what As String = If(items.Count = 1, """" & Path.GetFileName(items(0).TrimEnd("\"c)) & """",
                              items.Count & " selected files/folders")
      Dim prompt As String = If(recycle, "Send " & what & " to the Recycle Bin?",
                                "Permanently delete " & what & "?" & vbCrLf & "This cannot be undone.")
      If MessageBox.Show(Me, prompt, "Delete", MessageBoxButtons.YesNo,
                         If(recycle, MessageBoxIcon.Question, MessageBoxIcon.Warning),
                         MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Exit Sub

      Using frm As New frmCopyMoveDelete(Mode.Delete, items, recycle:=recycle)
         frm.ShowDialog(Me)
      End Using

      ClearMarksAndReload()
   End Sub

   ' clear marks (they're keyed by path and the panels are rebuilt anyway)
   Private Sub ClearMarksAndReload()
      pnlLeft.ClearMarks()
      pnlRight.ClearMarks()
      tsStatusLabelInfo.Text = ""

      pnlLeft.Reload()
      pnlRight.Reload()
   End Sub


End Class
