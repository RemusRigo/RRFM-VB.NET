<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ctrlFilePanel
   Inherits System.Windows.Forms.UserControl

   'UserControl overrides dispose to clean up the component list.
   <System.Diagnostics.DebuggerNonUserCode()> _
   Protected Overrides Sub Dispose(ByVal disposing As Boolean)
      Try
         If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
         End If
      Finally
         MyBase.Dispose(disposing)
      End Try
   End Sub

   'Required by the Windows Form Designer
   Private components As System.ComponentModel.IContainer

   'NOTE: The following procedure is required by the Windows Form Designer
   'It can be modified using the Windows Form Designer.
   'Do not modify it using the code editor.
   <System.Diagnostics.DebuggerStepThrough()> _
   Private Sub InitializeComponent()
      cbDrives = New ComboBox()
      lblPath = New Label()
      lvFiles = New ListView()
      SuspendLayout()
      '
      ' cbDrives
      '
      cbDrives.FormattingEnabled = True
      cbDrives.Location = New Point(2, 2)
      cbDrives.Name = "cbDrives"
      cbDrives.Size = New Size(53, 23)
      cbDrives.TabIndex = 1
      '
      ' lblPath
      '
      lblPath.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      lblPath.Location = New Point(60, 2)
      lblPath.Name = "lblPath"
      lblPath.Size = New Size(430, 23)
      lblPath.TabIndex = 2
      lblPath.TextAlign = ContentAlignment.MiddleLeft
      '
      ' lvFiles
      '
      lvFiles.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      lvFiles.FullRowSelect = True
      lvFiles.Location = New Point(0, 30)
      lvFiles.Name = "lvFiles"
      lvFiles.Size = New Size(492, 494)
      lvFiles.TabIndex = 0
      lvFiles.UseCompatibleStateImageBehavior = False
      lvFiles.View = View.Details
      '
      ' ctrlFilePanel
      '
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      Controls.Add(lblPath)
      Controls.Add(cbDrives)
      Controls.Add(lvFiles)
      Name = "ctrlFilePanel"
      Size = New Size(492, 524)
      ResumeLayout(False)
   End Sub

   Friend WithEvents cbDrives As ComboBox
   Friend WithEvents lblPath As Label
   Friend WithEvents lvFiles As ListView

End Class
