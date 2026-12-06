Imports System.IO
Imports System.Threading

Public Class frmCopyMoveDelete

   Private pbSize As ctrlProgressBarPercentage
   Private pbItems As ctrlProgressBarPercentage

   '-------------------------------------------------------------------------------------------
   Private Class CopyEntry
      Public Source As String
      Public Dest As String
      Public IsDir As Boolean
      Public Size As Long
   End Class

   Private Structure CopyProgress
      Public DoneBytes, TotalBytes As Long
      Public DoneFiles, TotalFiles As Integer
      Public Current As String
   End Structure

   Private Const BufferSize As Integer = 1024 * 1024

   Private ReadOnly _mode As Mode
   Private ReadOnly _recycle As Boolean
   Private ReadOnly _items As List(Of String)
   Private ReadOnly _targetDir As String
   Private ReadOnly _plan As New List(Of CopyEntry)
   Private ReadOnly _cts As New CancellationTokenSource()
   Private ReadOnly _failed As New List(Of String)   ' items left in place (in use, no access): "path : reason"
   Private ReadOnly _ignoreErrors As Boolean = AppSettings.Current.IgnoreAllErrorsCMDForm   ' skip any failing item, show no errors
   Private ReadOnly _alwaysOverwrite As Boolean = AppSettings.Current.AlwaysOverwriteCMDForm ' don't ask "File already exists"

   Private _totalBytes As Long
   Private _totalFiles As Integer
   Private _doneBytes As Long
   Private _doneFiles As Integer
   Private _running As Boolean = False   ' True only while the worker runs (see StartOperation)
   Private _succeeded As Boolean

   '-------------------------------------------------------------------------------------------
   ' targetDir is ignored for Delete; recycle is used only by Delete
   Public Sub New(mode As Mode, items As IEnumerable(Of String), Optional targetDir As String = "", Optional recycle As Boolean = True)
      InitializeComponent()
      _mode = mode
      _items = New List(Of String)(items)
      _targetDir = If(targetDir, "")
      _recycle = recycle
   End Sub

   Private Sub Initialize()
      pbSize = New ctrlProgressBarPercentage()
      pbSize.Dock = DockStyle.Fill
      pbSize.Maximum = 1000
      pnlSize.Controls.Add(pbSize)

      pbItems = New ctrlProgressBarPercentage()
      pbItems.Dock = DockStyle.Fill
      pnlItems.Controls.Add(pbItems)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmCopyMove: Load
   Private Sub frmCopyMove_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Initialize()
      btnStart.Enabled = False
      lblTotalSize.Text = "Total size: 0 B of 0 B"
      lblTotalItems.Text = "Total items: 0 of 0"
   End Sub

   '-------------------------------------------------------------------------------------------
   ' frmCopyMove: Shown
   ' AutoStart: start once the dialog is visible, else wait for btnStart
   Private Sub frmCopyMove_Shown(sender As Object, e As EventArgs) Handles Me.Shown
      If AppSettings.Current.AutoStartCMDForm Then
         StartOperation()
      Else
         Me.Text = "[" & _mode.ToString() & "] : Press Start"
         btnStart.Enabled = True
         btnStart.Focus()
      End If
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' btnStart: Click
   Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
      StartOperation()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Run the copy/move/delete
   Private Async Sub StartOperation()
      btnStart.Enabled = False
      _running = True
      Me.Text = "[" & _mode.ToString() & "] : Scanning..."
      Dim progress As New Progress(Of CopyProgress)(AddressOf OnProgress)

      Try
         _succeeded = Await Task.Run(Function() RunCopy(progress, _cts.Token))
      Catch ex As OperationCanceledException
         ' cancelled by the user
      Catch ex As Exception
         If Not _ignoreErrors Then MessageBox.Show(Me, ex.Message, _mode.ToString() & " error", MessageBoxButtons.OK, MessageBoxIcon.Error)
      End Try

      _running = False
      If _failed.Count > 0 AndAlso Not _ignoreErrors Then ShowFailed()

      ' AutoClose, or cancelled by the user (btnCancel / window X): close the dialog
      If AppSettings.Current.AutoCloseCMDForm OrElse _cts.IsCancellationRequested Then
         Me.DialogResult = If(_succeeded, DialogResult.OK, DialogResult.Cancel)
      Else
         Me.Text = "[" & _mode.ToString() & "] : " & If(_succeeded, "Done", "Failed")
         btnCancel.Text = "&Close"
         btnCancel.Enabled = True
         btnCancel.Focus()
      End If
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmCopyMove: FormClosing
   Private Sub frmCopyMove_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
      If _running Then
         e.Cancel = True      ' wait for the worker to stop, it closes the form itself
         _cts.Cancel()
      End If
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' btnCancel: Click
   Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
      If _running Then
         _cts.Cancel()                 ' worker stops, StartOperation closes the form
         btnCancel.Enabled = False
      Else
         ' not started yet, or finished with AutoClose off
         Me.DialogResult = If(_succeeded, DialogResult.OK, DialogResult.Cancel)
      End If
   End Sub



   '=== UI update (runs on the UI thread) ======================================================
   ' Items that could not be deleted/moved: show the first ones
   Private Sub ShowFailed()
      Const MaxShown As Integer = 10
      Dim msg As String = _failed.Count & " item(s) were skipped:" & vbCrLf & vbCrLf &
                          String.Join(vbCrLf, _failed.Take(MaxShown))
      If _failed.Count > MaxShown Then msg &= vbCrLf & "... and " & (_failed.Count - MaxShown) & " more"
      MessageBox.Show(Me, msg, _mode.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning)
   End Sub

   Private Sub OnProgress(p As CopyProgress)
      Dim permille As Integer
      If p.TotalBytes > 0 Then
         permille = CInt(p.DoneBytes * 1000L \ p.TotalBytes)
      Else
         permille = If(p.DoneFiles >= p.TotalFiles, 1000, 0)
      End If
      pbSize.Value = permille

      pbItems.Maximum = Math.Max(1, p.TotalFiles)
      pbItems.Value = p.DoneFiles

      lblTotalSize.Text = "Total size: " & FormatSize(p.DoneBytes) & " of " & FormatSize(p.TotalBytes)
      lblTotalItems.Text = "Total items: " & p.DoneFiles & " of " & p.TotalFiles
      Me.Text = "[" & _mode.ToString() & "] : " & p.Current
   End Sub

   '=== Worker (runs on a background thread) ===================================================
   'Private Sub RunCopy(progress As IProgress(Of CopyProgress), token As CancellationToken)
   Private Function RunCopy(progress As IProgress(Of CopyProgress), token As CancellationToken) As Boolean
      BuildPlan(token)
      If token.IsCancellationRequested Then Return False
      Report(progress, "")

      Dim sw = Stopwatch.StartNew()

      For Each entry In _plan
         If token.IsCancellationRequested Then Return False

         Dim bytesBefore As Long = _doneBytes
         Try
            If Not ProcessEntry(entry, progress, token, sw) Then Return False
         Catch ex As Exception When _ignoreErrors AndAlso Not TypeOf ex Is OperationCanceledException
            ' IgnoreAllErrors: skip this item, go on with the next one
            _failed.Add(entry.Source & " : " & ex.Message)
            _doneBytes = bytesBefore + entry.Size
            If Not entry.IsDir OrElse (_mode = Mode.Delete AndAlso _recycle) Then _doneFiles += 1
            Report(progress, entry.Source)
         End Try
      Next

      If _mode = Mode.Move OrElse (_mode = Mode.Delete AndAlso Not _recycle) Then RemoveEmptySourceDirs()
      Return True
   End Function

   ' One plan entry. Returns False to stop the whole operation (cancelled).
   Private Function ProcessEntry(entry As CopyEntry, progress As IProgress(Of CopyProgress), token As CancellationToken, sw As Stopwatch) As Boolean
      If _mode = Mode.Delete Then
         If _recycle Then
            RecycleEntry(entry)
            If File.Exists(entry.Source) OrElse Directory.Exists(entry.Source) Then
               _failed.Add(entry.Source & " : skipped")             ' Skip/Cancel in the Windows dialog
            End If
         ElseIf entry.IsDir Then
            Return True       ' folders are removed after their contents (RemoveEmptySourceDirs)
         Else
            TryDeleteFile(entry.Source)
            _doneBytes += entry.Size
         End If
         _doneFiles += 1
         Report(progress, entry.Source)
         Return True
      End If

      If entry.IsDir Then
         Directory.CreateDirectory(entry.Dest)
         Return True
      End If

      If File.Exists(entry.Dest) AndAlso Not _alwaysOverwrite Then
         Select Case AskOverwrite(entry.Dest)
            Case DialogResult.Cancel
               Return False
            Case DialogResult.No
               _doneBytes += entry.Size      ' skipped: count it as done
               _doneFiles += 1
               Report(progress, entry.Source)
               Return True
         End Select
      End If

      Try
         If _mode = Mode.Move AndAlso SameVolume(entry.Source, entry.Dest) Then
            File.Move(entry.Source, entry.Dest, True)   ' same drive: just a rename
            _doneBytes += entry.Size
         Else
            If Not CopyFile(entry, progress, token, sw) Then Return False
            If _mode = Mode.Move Then TryDeleteFile(entry.Source)   ' copied: if in use, the source stays
         End If
      Catch ex As Exception When (TypeOf ex Is FileNotFoundException OrElse TypeOf ex Is DirectoryNotFoundException) AndAlso
                                 Not File.Exists(entry.Source)
         ' source removed meanwhile by another program (after the scan): skip it, list it
         _failed.Add(entry.Source & " : no longer exists")
         _doneBytes += entry.Size
      End Try
      _doneFiles += 1
      Report(progress, entry.Source)
      Return True
   End Function

   ' Recycle Bin: whole top-level items, so a folder can be restored in one piece
   ' DoNothing: Skip/Cancel in the Windows "File In Use" dialog leaves the item and goes on with
   ' the next one (the default would throw OperationCanceledException and stop the whole delete)
   Private Shared Sub RecycleEntry(entry As CopyEntry)
      Try
         If entry.IsDir Then
            FileIO.FileSystem.DeleteDirectory(entry.Source, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.SendToRecycleBin, FileIO.UICancelOption.DoNothing)
         Else
            FileIO.FileSystem.DeleteFile(entry.Source, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.SendToRecycleBin, FileIO.UICancelOption.DoNothing)
         End If
      Catch ex As Exception When TypeOf ex Is FileNotFoundException OrElse TypeOf ex Is DirectoryNotFoundException
         ' already gone (removed meanwhile by another program): nothing to do
      End Try
   End Sub

   ' Permanent delete of one file; a file in use or without access is skipped and listed in _failed
   Private Sub TryDeleteFile(fileName As String)
      Try
         File.SetAttributes(fileName, FileAttributes.Normal)   ' allow deleting read-only files
         File.Delete(fileName)
      Catch ex As Exception When TypeOf ex Is FileNotFoundException OrElse TypeOf ex Is DirectoryNotFoundException
         ' already gone (removed meanwhile by another program): nothing to do
      Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse _ignoreErrors
         _failed.Add(fileName & " : " & ex.Message)
      End Try
   End Sub

   Private Shared Function SameVolume(path1 As String, path2 As String) As Boolean
      Return String.Equals(Path.GetPathRoot(path1), Path.GetPathRoot(path2), StringComparison.OrdinalIgnoreCase)
   End Function

   ' Move/Delete: remove the source folders, deepest first. Folders still holding skipped files are kept.
   Private Sub RemoveEmptySourceDirs()
      For i As Integer = _plan.Count - 1 To 0 Step -1
         Dim entry = _plan(i)
         If Not entry.IsDir Then Continue For
         Try
            If Directory.Exists(entry.Source) AndAlso Not Directory.EnumerateFileSystemEntries(entry.Source).Any() Then
               File.SetAttributes(entry.Source, FileAttributes.Normal)   ' clear read-only
               Directory.Delete(entry.Source)
            End If
         Catch ex As DirectoryNotFoundException
            ' already gone: nothing to do
         Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse _ignoreErrors
            _failed.Add(entry.Source & " : " & ex.Message)          ' e.g. folder open in another program
         End Try
      Next
   End Sub

   Private Sub BuildPlan(token As CancellationToken)
      For Each item In _items
         If token.IsCancellationRequested Then Return

         If _mode = Mode.Delete AndAlso _recycle Then
            ' Recycle Bin works on whole items: progress is by item count only (no sizes)
            _plan.Add(New CopyEntry With {.Source = item.TrimEnd("\"c), .IsDir = Directory.Exists(item)})
            _totalFiles += 1
            Continue For
         End If

         Try
            Dim name As String = Path.GetFileName(item.TrimEnd("\"c))
            Dim dest As String = Path.Combine(_targetDir, name)

            If File.Exists(item) Then
               AddFile(item, dest)
            ElseIf Directory.Exists(item) Then
               Dim src As String = item.TrimEnd("\"c)
               If _targetDir.TrimEnd("\"c).Equals(src, StringComparison.OrdinalIgnoreCase) OrElse
                  _targetDir.StartsWith(src & "\", StringComparison.OrdinalIgnoreCase) Then
                  Throw New InvalidOperationException("Cannot " & _mode.ToString().ToLower() & " a folder into itself: " & src)
               End If
               AddDirectory(src, dest, token)
            End If
         Catch ex As Exception When _ignoreErrors
            _failed.Add(item & " : " & ex.Message)   ' IgnoreAllErrors: skip this item
         End Try
      Next
   End Sub

   Private Sub AddFile(src As String, dest As String)
      Dim size As Long
      Try
         size = New FileInfo(src).Length
      Catch ex As FileNotFoundException
         Return                                    ' removed meanwhile by another program (e.g. temp files)
      Catch ex As Exception When _ignoreErrors
         _failed.Add(src & " : " & ex.Message)     ' IgnoreAllErrors: skip this file
         Return
      End Try
      _plan.Add(New CopyEntry With {.Source = src, .Dest = dest, .IsDir = False, .Size = size})
      _totalBytes += size
      _totalFiles += 1
   End Sub

   Private Sub AddDirectory(srcDir As String, destDir As String, token As CancellationToken)
      If token.IsCancellationRequested Then Return

      Dim files, dirs As String()
      Try
         files = Directory.GetFiles(srcDir)
         dirs = Directory.GetDirectories(srcDir)
      Catch ex As DirectoryNotFoundException
         Return                                    ' removed meanwhile by another program
      Catch ex As Exception When TypeOf ex Is UnauthorizedAccessException OrElse _ignoreErrors
         _failed.Add(srcDir & " : " & ex.Message)  ' no access: skip the folder, go on with the rest
         Return
      End Try

      _plan.Add(New CopyEntry With {.Source = srcDir, .Dest = destDir, .IsDir = True})  ' keeps empty folders
      For Each f In files
         AddFile(f, Path.Combine(destDir, Path.GetFileName(f)))
      Next
      For Each d In dirs
         AddDirectory(d, Path.Combine(destDir, Path.GetFileName(d)), token)
      Next
   End Sub

   'Private Sub CopyFile(entry As CopyEntry, progress As IProgress(Of CopyProgress), token As CancellationToken, sw As Stopwatch)
   Private Function CopyFile(entry As CopyEntry, progress As IProgress(Of CopyProgress), token As CancellationToken, sw As Stopwatch) As Boolean
      Dim buffer(BufferSize - 1) As Byte
      Dim lastReport As Long = 0
      Dim cancelled As Boolean = False

      Try
         Using fin As New FileStream(entry.Source, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize)
            Using fout As New FileStream(entry.Dest, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize)
               Do
                  Dim n As Integer = fin.Read(buffer, 0, buffer.Length)
                  If n = 0 Then Exit Do
                  fout.Write(buffer, 0, n)
                  _doneBytes += n

                  If token.IsCancellationRequested Then
                     cancelled = True
                     Exit Do
                  End If

                  If sw.ElapsedMilliseconds - lastReport >= 50 Then   ' throttle UI updates
                     lastReport = sw.ElapsedMilliseconds
                     Report(progress, entry.Source)
                  End If
               Loop
            End Using
         End Using

         If cancelled Then
            File.Delete(entry.Dest)        ' streams are closed now: remove the partial file
            Return False
         End If

         File.SetLastWriteTime(entry.Dest, File.GetLastWriteTime(entry.Source))
         Return True

      Catch
         ' failed: don't leave a half-written file behind
         Try
            If File.Exists(entry.Dest) Then File.Delete(entry.Dest)
         Catch
         End Try
         Throw
      End Try
   End Function

   Private Sub Report(progress As IProgress(Of CopyProgress), current As String)
      progress.Report(New CopyProgress With {
         .DoneBytes = _doneBytes, .TotalBytes = _totalBytes,
         .DoneFiles = _doneFiles, .TotalFiles = _totalFiles,
         .Current = current})
   End Sub

   Private Function AskOverwrite(destFile As String) As DialogResult
      Dim fi As New FileInfo(destFile)
      Return CType(Me.Invoke(Function() MessageBox.Show(Me,
            "File already exists:" & vbCrLf & destFile & vbCrLf &
            FormatSize(fi.Length) & ", modified " & fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss") &
            vbCrLf & vbCrLf & "Overwrite?",
            "Confirm overwrite", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)), DialogResult)
   End Function

End Class