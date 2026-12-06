'--------------------------------------------------------------------------------------------------
' RRFM: AppSettings.vb: Class to Save/Load settings to JSON file
'    © 2026 Remus Rigo
'       v1.0.20261031
'
' Usage:
'    AppSettings.Load()                        ' once, at startup
'    AppSettings.Current.pathLeft              ' read/write from any form
'    AppSettings.Save()                        ' write to .json
'--------------------------------------------------------------------------------------------------

Imports System.Text.Json
Imports System.IO

Public Class AppSettings

   '=== Settings (saved to JSON) ==================================================================

   ' frmFM
   Public Property appSize As Size = New Size(1024, 640)
   Public Property appLocation As Point = New Point(Screen.PrimaryScreen.WorkingArea.Width \ 2 - appSize.Width \ 2, Screen.PrimaryScreen.WorkingArea.Height \ 2 - appSize.Height \ 2)
   Public Property splitter As Integer = appSize.Width \ 2
   Public Property pathLeft As String = Environment.ExpandEnvironmentVariables("%USERPROFILE%")
   Public Property pathRight As String = Environment.ExpandEnvironmentVariables("%TEMP%")

   Public Property AutoStartCMDForm As Boolean = True
   Public Property AutoCloseCMDForm As Boolean = True
   Public Property IgnoreAllErrorsCMDForm As Boolean = False
   Public Property AlwaysOverwriteCMDForm As Boolean = False

   '=== Shared instance (not saved: System.Text.Json skips Shared members) ========================

   Private Shared _current As New AppSettings()

   Public Shared ReadOnly Property Current As AppSettings
      Get
         Return _current
      End Get
   End Property

   ' Setting file location
   Private Shared ReadOnly SettingsPath As String = Path.Combine(Application.StartupPath, "RRFM.json")

   '-----------------------------------------------------------------------------------------------
   ' Load: replaces Current with the saved settings, or defaults if the file is missing/corrupt
   Public Shared Sub Load()
      Try
         If File.Exists(SettingsPath) Then
            _current = If(JsonSerializer.Deserialize(Of AppSettings)(File.ReadAllText(SettingsPath)), New AppSettings())
         Else
            _current = New AppSettings()
         End If
      Catch
         _current = New AppSettings()   ' fall back to defaults on corrupt file
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Save: writes Current to the settings file
   Public Shared Sub Save()
      Try
         Dim options As New JsonSerializerOptions With {.WriteIndented = True}
         File.WriteAllText(SettingsPath, JsonSerializer.Serialize(_current, options))
      Catch ex As Exception
         MessageBox.Show("Cannot save settings:" & vbCrLf & ex.Message, appName, MessageBoxButtons.OK, MessageBoxIcon.Warning)
      End Try
   End Sub

End Class
