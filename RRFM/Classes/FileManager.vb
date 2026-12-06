Imports System.IO

Public Enum Mode
    Copy
    Move
    Delete
End Enum

Public Class FileManager

    '----------------------------------------------------------------------------------------------
    ' Create Folder
    Public Function CreateFolder(newPath As String) As Boolean
        If String.IsNullOrWhiteSpace(newPath) Then
            MessageBox.Show("Folder path cannot be empty.")
            Return False
        End If

        If Directory.Exists(newPath) Then
            MessageBox.Show("Folder already exists.")
            Return True
        End If

        Try
            Directory.CreateDirectory(newPath)
            Return True
        Catch ex As UnauthorizedAccessException
            MessageBox.Show("Access denied.")
        Catch ex As PathTooLongException
            MessageBox.Show("Path is too long.")
        Catch ex As ArgumentException
            MessageBox.Show("Invalid folder name.")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

        Return False ' If code reaches here, an exception happened
    End Function

End Class
