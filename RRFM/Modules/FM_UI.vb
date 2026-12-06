Imports System.IO

Module FM_UI

    '----------------------------------------------------------------------------------------------
    ' FormatSize: 1536 -> "1.5 KB"
    Public Function FormatSize(bytes As Long) As String
        Dim units() As String = {"B", "KB", "MB", "GB", "TB"}
        Dim v As Double = bytes
        Dim i As Integer = 0
        While v >= 1024 AndAlso i < units.Length - 1
            v /= 1024
            i += 1
        End While
        Return If(i = 0, v.ToString("0") & " B", v.ToString("0.##") & " " & units(i))
    End Function

    '----------------------------------------------------------------------------------------------
    ' ToggleMark: Mark a file as selected/deselected
    Public Sub ToggleMark(lv As ListView, marked As HashSet(Of String))
        If lv.SelectedItems.Count = 0 Then Exit Sub
        Dim item As ListViewItem = lv.SelectedItems(0)
        Dim fileName As String = item.Tag.ToString()
        If marked.Contains(fileName) Then
            marked.Remove(fileName)
            item.ForeColor = lv.ForeColor
        Else
            marked.Add(fileName)
            item.ForeColor = Color.Red
        End If
        MoveSelectionDown(lv)
        'MessageBox.Show(marked.Count.ToString)
    End Sub

    '----------------------------------------------------------------------------------------------
    ' MoveSelectionDown: Move down after file selected/deselected
    Public Sub MoveSelectionDown(lv As ListView)
        If lv.SelectedIndices.Count = 0 Then Exit Sub

        Dim index As Integer = lv.SelectedIndices(0)
        If index < lv.Items.Count - 1 Then
            lv.Items(index).Selected = False
            lv.Items(index + 1).Selected = True
            lv.Items(index + 1).Focused = True
            lv.Items(index + 1).EnsureVisible()
        End If
    End Sub

End Module
