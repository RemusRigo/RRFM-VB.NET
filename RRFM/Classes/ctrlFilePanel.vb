'--------------------------------------------------------------------------------------------------
' RRFM: ctrlFilePanel.vb: One file panel (drive list, path, file list), used for left and right
'    © 2026 Remus Rigo
'       v1.0.20261031
'
' The panel handles everything inside itself (browsing, drives, marking with INS).
' Anything that needs both panels (Tab, copy/move/delete) stays in frmFM.
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.IO
Imports System.Runtime.InteropServices

Public Class ctrlFilePanel

   Public Event PanelActivated As EventHandler     ' the file list got the focus
   Public Event MarkedChanged As EventHandler      ' an item was marked/unmarked (INS)

   Private _currentPath As String = ""
   Private _isActive As Boolean
   Private _settingDrive As Boolean                ' True while LoadPath updates cbDrives

   Private Shared ReadOnly ColumnNames() As String = {"Name", "Ext", "Size"}
   Private ReadOnly _sorter As New FileItemComparer()   ' kept when changing folder

   '=== List items and sorting ====================================================================

   Private Enum ItemKind
      Up          ' "." and ".."
      Folder
      File
   End Enum

   ' A list row that knows what it is and its size in bytes (the Size column only holds text)
   ' Tag is still the full path.
   Private Class FileItem
      Inherits ListViewItem

      Public ReadOnly Kind As ItemKind
      Public ReadOnly Size As Long

      Public Sub New(text As String, info As String, fullPath As String, kind As ItemKind, Optional size As Long = 0)
         MyBase.New(text)
         If info IsNot Nothing Then SubItems.Add(info)
         Tag = fullPath
         Me.Kind = kind
         Me.Size = size
      End Sub
   End Class

   ' "." and ".." first, then folders, then files; folders are always sorted by name
   Private Class FileItemComparer
      Implements IComparer

      Public Column As Integer = 0
      Public Descending As Boolean = False

      ' Natural order like Windows Explorer: "file2" before "file10"
      <DllImport("shlwapi.dll", CharSet:=CharSet.Unicode)>
      Private Shared Function StrCmpLogicalW(x As String, y As String) As Integer
      End Function

      Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
         Dim a = DirectCast(x, FileItem)
         Dim b = DirectCast(y, FileItem)

         If a.Kind <> b.Kind Then Return a.Kind.CompareTo(b.Kind)             ' never reversed
         If a.Kind = ItemKind.Up Then Return String.CompareOrdinal(a.Text, b.Text) ' "." before ".."

         Dim r As Integer
         If a.Kind = ItemKind.Folder Then
            r = StrCmpLogicalW(a.Text, b.Text)
            Return If(Descending AndAlso Column = 0, -r, r)
         End If

         Select Case Column
            Case 1 : r = StrCmpLogicalW(SubText(a, 1), SubText(b, 1))
            Case 2 : r = a.Size.CompareTo(b.Size)
         End Select
         If r = 0 Then r = StrCmpLogicalW(a.Text, b.Text)                    ' Name, or same Ext/Size
         Return If(Descending, -r, r)
      End Function

      ' Sub-item text, "" when the column is missing (views other than Details)
      Private Shared Function SubText(item As ListViewItem, column As Integer) As String
         Return If(column < item.SubItems.Count, item.SubItems(column).Text, "")
      End Function
   End Class

   '-----------------------------------------------------------------------------------------------
   Public Sub New()
      InitializeComponent()
      InitializeListView()
      ScanDrives()
   End Sub

   '=== Properties ================================================================================

   Public ReadOnly Property CurrentPath As String
      Get
         Return _currentPath
      End Get
   End Property

   ' Items marked with INS (full paths)
   Public ReadOnly Property MarkedItems As New HashSet(Of String)

   ' Active panel: sunken border (runtime only, not saved by the designer)
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Public Property IsActive As Boolean
      Get
         Return _isActive
      End Get
      Set(value As Boolean)
         _isActive = value
         lvFiles.BorderStyle = If(value, BorderStyle.Fixed3D, BorderStyle.None)
      End Set
   End Property

   '=== Public methods ============================================================================

   '-----------------------------------------------------------------------------------------------
   Public Sub ScanDrives()
      cbDrives.Items.Clear()
      For Each drv In DriveInfo.GetDrives()
         cbDrives.Items.Add(drv.Name.ToUpper)
      Next
   End Sub

   '-----------------------------------------------------------------------------------------------
   Public Sub LoadPath(newPath As String)
      Dim items As New List(Of ListViewItem)
      lvFiles.BeginUpdate()
      lvFiles.Items.Clear()
      Try
         _settingDrive = True
         cbDrives.SelectedItem = Path.GetPathRoot(newPath).ToUpper
         _settingDrive = False
         lblPath.Text = newPath
         _currentPath = newPath

         items.Add(New FileItem(".", "Current", newPath, ItemKind.Up))

         ' Add parent directory entry
         Dim parentDir = Directory.GetParent(newPath)
         If parentDir IsNot Nothing Then
            items.Add(New FileItem("..", "Parent", parentDir.FullName, ItemKind.Up))
         End If

         ' List Directories
         For Each dirItem In Directory.GetDirectories(newPath)
            Dim di As New DirectoryInfo(dirItem)
            items.Add(New FileItem("[" & di.Name & "]", "Folder", di.FullName, ItemKind.Folder))
         Next

         ' List Files
         For Each fileItem In Directory.GetFiles(newPath)
            Dim fi As New FileInfo(fileItem)
            If lvFiles.View = View.Details Then
               ' Details: name, extension (without the dot) and size in their own columns
               Dim name As String = Path.GetFileNameWithoutExtension(fi.Name)
               Dim ext As String = fi.Extension.TrimStart("."c)
               If name = "" Then name = fi.Name : ext = ""   ' e.g. ".gitignore": it's a name, not an extension
               Dim li As New FileItem(name, ext, fi.FullName, ItemKind.File, fi.Length)
               li.SubItems.Add(FormatSize(fi.Length))
               items.Add(li)
            Else
               items.Add(New FileItem(fi.Name, Nothing, fi.FullName, ItemKind.File, fi.Length))
            End If
         Next

      Catch ex As UnauthorizedAccessException
         MessageBox.Show("Access denied: " & newPath)
      Catch ex As Exception
         MessageBox.Show("Error loading: " & newPath & vbCrLf & ex.Message)
      Finally
         lvFiles.Items.AddRange(items.ToArray())   ' all at once: sorted once (also "."/".." after an error)
         lvFiles.EndUpdate()
         _settingDrive = False
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   Public Sub Reload()
      LoadPath(_currentPath)
   End Sub

   '-----------------------------------------------------------------------------------------------
   Public Sub ClearMarks()
      MarkedItems.Clear()
   End Sub

   '-----------------------------------------------------------------------------------------------
   Public Sub FocusList()
      lvFiles.Focus()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Items to operate on: marked (INS) first, else the selected ones (Ctrl/Shift+click, or the
   ' single current item). "." and ".." are never included.
   Public Function GetItemsToProcess() As List(Of String)
      If MarkedItems.Count > 0 Then Return New List(Of String)(MarkedItems)

      Dim result As New List(Of String)
      For Each li As ListViewItem In lvFiles.SelectedItems
         If li.Text = "." OrElse li.Text = ".." Then Continue For
         result.Add(CStr(li.Tag))
      Next
      Return result
   End Function

   '=== Internal ==================================================================================

   '-----------------------------------------------------------------------------------------------
   Private Sub InitializeListView()
      lvFiles.View = View.Details
      lvFiles.FullRowSelect = True
      lvFiles.Columns.Clear()
      lvFiles.Columns.Add(ColumnNames(0), 250)
      lvFiles.Columns.Add(ColumnNames(1), 50)
      lvFiles.Columns.Add(ColumnNames(2), 100, HorizontalAlignment.Right)
      lvFiles.ListViewItemSorter = _sorter
      UpdateSortHeaders()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Sort arrow in the header of the sorted column
   Private Sub UpdateSortHeaders()
      For i As Integer = 0 To lvFiles.Columns.Count - 1
         lvFiles.Columns(i).Text = ColumnNames(i) & If(i = _sorter.Column, If(_sorter.Descending, " ▼", " ▲"), "")
      Next
   End Sub

   '----------------------------------------------------------------------------------------------
   ' lvFiles: ColumnClick: sort by that column, click again to reverse
   Private Sub lvFiles_ColumnClick(sender As Object, e As ColumnClickEventArgs) Handles lvFiles.ColumnClick
      If e.Column = _sorter.Column Then
         _sorter.Descending = Not _sorter.Descending
      Else
         _sorter.Column = e.Column
         _sorter.Descending = False
      End If
      lvFiles.Sort()
      UpdateSortHeaders()
   End Sub

   '----------------------------------------------------------------------------------------------
   ' cbDrives: SelectedIndexChanged (only when the user picks a drive)
   Private Sub cbDrives_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbDrives.SelectedIndexChanged
      If _settingDrive OrElse cbDrives.SelectedItem Is Nothing Then Exit Sub
      LoadPath(cbDrives.SelectedItem.ToString)
   End Sub

   '----------------------------------------------------------------------------------------------
   ' lvFiles: onItemActivate: Handle Navigation
   Private Sub lvFiles_ItemActivate(sender As Object, e As EventArgs) Handles lvFiles.ItemActivate
      If lvFiles.SelectedItems.Count = 0 Then Exit Sub

      Dim item = lvFiles.SelectedItems(0)
      Dim target = CStr(item.Tag)

      Select Case item.Text
         Case "."
            Reload() ' Refresh current directory

         Case ".."
            LoadPath(target) ' Navigate to parent directory

         Case Else
            If Directory.Exists(target) Then ' if it's a directory, navigate into it
               LoadPath(target)
            ElseIf File.Exists(target) Then ' if it's a file, open it with default application
               Try
                  Process.Start(target)
               Catch ex As Exception
                  MessageBox.Show("Cannot open file: " & ex.Message)
               End Try
            End If
      End Select
   End Sub

   '----------------------------------------------------------------------------------------------
   ' lvFiles: onKeyDown
   Private Sub lvFiles_KeyDown(sender As Object, e As KeyEventArgs) Handles lvFiles.KeyDown
      ' INS: select files
      If e.KeyCode = Keys.Insert Then
         ToggleMark(lvFiles, MarkedItems)
         RaiseEvent MarkedChanged(Me, EventArgs.Empty)
         e.Handled = True
      End If
   End Sub

   '----------------------------------------------------------------------------------------------
   ' lvFiles: onEnter
   Private Sub lvFiles_Enter(sender As Object, e As EventArgs) Handles lvFiles.Enter
      RaiseEvent PanelActivated(Me, EventArgs.Empty)
   End Sub

End Class
