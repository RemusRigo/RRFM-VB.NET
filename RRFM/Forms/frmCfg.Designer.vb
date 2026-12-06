<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCfg
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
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
      tabCtrlSettings = New TabControl()
      tabPageMain = New TabPage()
      tabPagePanels = New TabPage()
      txtBoxRightPath = New TextBox()
      lblRightPath = New Label()
      txtBoxLeftPath = New TextBox()
      lblLeftPath = New Label()
      tabPageCopyMoveDelete = New TabPage()
      chkBoxCMDIgnoreErrors = New CheckBox()
      chkBoxCMDAutoClose = New CheckBox()
      chkBoxCMDAutoStart = New CheckBox()
      chkBoxCMDAlwaysOverwrite = New CheckBox()
      tabCtrlSettings.SuspendLayout()
      tabPagePanels.SuspendLayout()
      tabPageCopyMoveDelete.SuspendLayout()
      SuspendLayout()
      ' 
      ' tabCtrlSettings
      ' 
      tabCtrlSettings.Controls.Add(tabPageMain)
      tabCtrlSettings.Controls.Add(tabPagePanels)
      tabCtrlSettings.Controls.Add(tabPageCopyMoveDelete)
      tabCtrlSettings.Dock = DockStyle.Fill
      tabCtrlSettings.Location = New Point(0, 0)
      tabCtrlSettings.Name = "tabCtrlSettings"
      tabCtrlSettings.SelectedIndex = 0
      tabCtrlSettings.Size = New Size(800, 450)
      tabCtrlSettings.TabIndex = 0
      ' 
      ' tabPageMain
      ' 
      tabPageMain.Location = New Point(4, 24)
      tabPageMain.Name = "tabPageMain"
      tabPageMain.Padding = New Padding(3)
      tabPageMain.Size = New Size(792, 422)
      tabPageMain.TabIndex = 0
      tabPageMain.Text = "Main"
      tabPageMain.UseVisualStyleBackColor = True
      ' 
      ' tabPagePanels
      ' 
      tabPagePanels.Controls.Add(txtBoxRightPath)
      tabPagePanels.Controls.Add(lblRightPath)
      tabPagePanels.Controls.Add(txtBoxLeftPath)
      tabPagePanels.Controls.Add(lblLeftPath)
      tabPagePanels.Location = New Point(4, 24)
      tabPagePanels.Name = "tabPagePanels"
      tabPagePanels.Padding = New Padding(3)
      tabPagePanels.Size = New Size(792, 422)
      tabPagePanels.TabIndex = 1
      tabPagePanels.Text = "Panels"
      tabPagePanels.UseVisualStyleBackColor = True
      ' 
      ' txtBoxRightPath
      ' 
      txtBoxRightPath.Location = New Point(74, 33)
      txtBoxRightPath.Name = "txtBoxRightPath"
      txtBoxRightPath.Size = New Size(274, 23)
      txtBoxRightPath.TabIndex = 7
      ' 
      ' lblRightPath
      ' 
      lblRightPath.AutoSize = True
      lblRightPath.Location = New Point(5, 36)
      lblRightPath.Name = "lblRightPath"
      lblRightPath.Size = New Size(62, 15)
      lblRightPath.TabIndex = 6
      lblRightPath.Text = "Right path"
      ' 
      ' txtBoxLeftPath
      ' 
      txtBoxLeftPath.Location = New Point(74, 6)
      txtBoxLeftPath.Name = "txtBoxLeftPath"
      txtBoxLeftPath.Size = New Size(274, 23)
      txtBoxLeftPath.TabIndex = 5
      ' 
      ' lblLeftPath
      ' 
      lblLeftPath.AutoSize = True
      lblLeftPath.Location = New Point(5, 9)
      lblLeftPath.Name = "lblLeftPath"
      lblLeftPath.Size = New Size(54, 15)
      lblLeftPath.TabIndex = 4
      lblLeftPath.Text = "Left path"
      ' 
      ' tabPageCopyMoveDelete
      ' 
      tabPageCopyMoveDelete.Controls.Add(chkBoxCMDAlwaysOverwrite)
      tabPageCopyMoveDelete.Controls.Add(chkBoxCMDIgnoreErrors)
      tabPageCopyMoveDelete.Controls.Add(chkBoxCMDAutoClose)
      tabPageCopyMoveDelete.Controls.Add(chkBoxCMDAutoStart)
      tabPageCopyMoveDelete.Location = New Point(4, 24)
      tabPageCopyMoveDelete.Name = "tabPageCopyMoveDelete"
      tabPageCopyMoveDelete.Padding = New Padding(3)
      tabPageCopyMoveDelete.Size = New Size(792, 422)
      tabPageCopyMoveDelete.TabIndex = 2
      tabPageCopyMoveDelete.Text = "Copy/Move/Delete"
      tabPageCopyMoveDelete.UseVisualStyleBackColor = True
      ' 
      ' chkBoxCMDIgnoreErrors
      ' 
      chkBoxCMDIgnoreErrors.AutoSize = True
      chkBoxCMDIgnoreErrors.Location = New Point(8, 56)
      chkBoxCMDIgnoreErrors.Name = "chkBoxCMDIgnoreErrors"
      chkBoxCMDIgnoreErrors.Size = New Size(108, 19)
      chkBoxCMDIgnoreErrors.TabIndex = 2
      chkBoxCMDIgnoreErrors.Text = "Ignore all errors"
      chkBoxCMDIgnoreErrors.UseVisualStyleBackColor = True
      ' 
      ' chkBoxCMDAutoClose
      ' 
      chkBoxCMDAutoClose.AutoSize = True
      chkBoxCMDAutoClose.Location = New Point(8, 31)
      chkBoxCMDAutoClose.Name = "chkBoxCMDAutoClose"
      chkBoxCMDAutoClose.Size = New Size(81, 19)
      chkBoxCMDAutoClose.TabIndex = 1
      chkBoxCMDAutoClose.Text = "AutoClose"
      chkBoxCMDAutoClose.UseVisualStyleBackColor = True
      ' 
      ' chkBoxCMDAutoStart
      ' 
      chkBoxCMDAutoStart.AutoSize = True
      chkBoxCMDAutoStart.Location = New Point(8, 6)
      chkBoxCMDAutoStart.Name = "chkBoxCMDAutoStart"
      chkBoxCMDAutoStart.Size = New Size(76, 19)
      chkBoxCMDAutoStart.TabIndex = 0
      chkBoxCMDAutoStart.Text = "AutoStart"
      chkBoxCMDAutoStart.UseVisualStyleBackColor = True
      ' 
      ' chkBoxCMDAlwaysOverwrite
      ' 
      chkBoxCMDAlwaysOverwrite.AutoSize = True
      chkBoxCMDAlwaysOverwrite.Location = New Point(8, 81)
      chkBoxCMDAlwaysOverwrite.Name = "chkBoxCMDAlwaysOverwrite"
      chkBoxCMDAlwaysOverwrite.Size = New Size(139, 19)
      chkBoxCMDAlwaysOverwrite.TabIndex = 3
      chkBoxCMDAlwaysOverwrite.Text = "Always overwrite files"
      chkBoxCMDAlwaysOverwrite.UseVisualStyleBackColor = True
      ' 
      ' frmCfg
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(800, 450)
      Controls.Add(tabCtrlSettings)
      MaximizeBox = False
      MinimizeBox = False
      Name = "frmCfg"
      Text = "frmCfg"
      tabCtrlSettings.ResumeLayout(False)
      tabPagePanels.ResumeLayout(False)
      tabPagePanels.PerformLayout()
      tabPageCopyMoveDelete.ResumeLayout(False)
      tabPageCopyMoveDelete.PerformLayout()
      ResumeLayout(False)
   End Sub

   Friend WithEvents tabCtrlSettings As TabControl
   Friend WithEvents tabPageMain As TabPage
   Friend WithEvents tabPagePanels As TabPage
   Friend WithEvents tabPageCopyMoveDelete As TabPage
   Friend WithEvents txtBoxRightPath As TextBox
   Friend WithEvents lblRightPath As Label
   Friend WithEvents txtBoxLeftPath As TextBox
   Friend WithEvents lblLeftPath As Label
   Friend WithEvents chkBoxCMDAutoClose As CheckBox
   Friend WithEvents chkBoxCMDAutoStart As CheckBox
   Friend WithEvents chkBoxCMDIgnoreErrors As CheckBox
   Friend WithEvents chkBoxCMDAlwaysOverwrite As CheckBox
End Class
