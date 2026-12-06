<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFM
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
      Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFM))
      SplitContainer = New SplitContainer()
      pnlLeft = New ctrlFilePanel()
      pnlRight = New ctrlFilePanel()
      mnuFM = New MenuStrip()
      mnuFM_File = New ToolStripMenuItem()
      mnuFM_File_Exit = New ToolStripMenuItem()
      mnuFM_Tools = New ToolStripMenuItem()
      mnuFM_Settings = New ToolStripMenuItem()
      mnuFM_Settings_All = New ToolStripMenuItem()
      mnuFM_About = New ToolStripMenuItem()
      ToolStrip = New ToolStrip()
      tsBtnSettings = New ToolStripButton()
      StatusStrip = New StatusStrip()
      tsStatusLabelInfo = New ToolStripStatusLabel()
      tsStatusLabelAppInfo = New ToolStripStatusLabel()
      CType(SplitContainer, ComponentModel.ISupportInitialize).BeginInit()
      SplitContainer.Panel1.SuspendLayout()
      SplitContainer.Panel2.SuspendLayout()
      SplitContainer.SuspendLayout()
      mnuFM.SuspendLayout()
      ToolStrip.SuspendLayout()
      StatusStrip.SuspendLayout()
      SuspendLayout()
      ' 
      ' SplitContainer
      ' 
      SplitContainer.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      SplitContainer.Location = New Point(0, 52)
      SplitContainer.Name = "SplitContainer"
      ' 
      ' SplitContainer.Panel1
      ' 
      SplitContainer.Panel1.Controls.Add(pnlLeft)
      '
      ' SplitContainer.Panel2
      '
      SplitContainer.Panel2.Controls.Add(pnlRight)
      SplitContainer.Size = New Size(1008, 524)
      SplitContainer.SplitterDistance = 492
      SplitContainer.TabIndex = 0
      '
      ' pnlLeft
      '
      pnlLeft.Dock = DockStyle.Fill
      pnlLeft.Location = New Point(0, 0)
      pnlLeft.Name = "pnlLeft"
      pnlLeft.Size = New Size(492, 524)
      pnlLeft.TabIndex = 0
      '
      ' pnlRight
      '
      pnlRight.Dock = DockStyle.Fill
      pnlRight.Location = New Point(0, 0)
      pnlRight.Name = "pnlRight"
      pnlRight.Size = New Size(512, 524)
      pnlRight.TabIndex = 0
      ' 
      ' mnuFM
      ' 
      mnuFM.Items.AddRange(New ToolStripItem() {mnuFM_File, mnuFM_Tools, mnuFM_Settings, mnuFM_About})
      mnuFM.Location = New Point(0, 0)
      mnuFM.Name = "mnuFM"
      mnuFM.Size = New Size(1008, 24)
      mnuFM.TabIndex = 1
      mnuFM.Text = "MenuStrip1"
      ' 
      ' mnuFM_File
      ' 
      mnuFM_File.DropDownItems.AddRange(New ToolStripItem() {mnuFM_File_Exit})
      mnuFM_File.Name = "mnuFM_File"
      mnuFM_File.Size = New Size(37, 20)
      mnuFM_File.Text = "&File"
      ' 
      ' mnuFM_File_Exit
      ' 
      mnuFM_File_Exit.Name = "mnuFM_File_Exit"
      mnuFM_File_Exit.Size = New Size(180, 22)
      mnuFM_File_Exit.Text = "E&xit"
      ' 
      ' mnuFM_Tools
      ' 
      mnuFM_Tools.Name = "mnuFM_Tools"
      mnuFM_Tools.Size = New Size(47, 20)
      mnuFM_Tools.Text = "&Tools"
      ' 
      ' mnuFM_Settings
      ' 
      mnuFM_Settings.DropDownItems.AddRange(New ToolStripItem() {mnuFM_Settings_All})
      mnuFM_Settings.Name = "mnuFM_Settings"
      mnuFM_Settings.Size = New Size(61, 20)
      mnuFM_Settings.Text = "&Settings"
      ' 
      ' mnuFM_Settings_All
      ' 
      mnuFM_Settings_All.Name = "mnuFM_Settings_All"
      mnuFM_Settings_All.Size = New Size(180, 22)
      mnuFM_Settings_All.Text = "&All"
      ' 
      ' mnuFM_About
      ' 
      mnuFM_About.Name = "mnuFM_About"
      mnuFM_About.Size = New Size(52, 20)
      mnuFM_About.Text = "&About"
      ' 
      ' ToolStrip
      ' 
      ToolStrip.Items.AddRange(New ToolStripItem() {tsBtnSettings})
      ToolStrip.Location = New Point(0, 24)
      ToolStrip.Name = "ToolStrip"
      ToolStrip.Size = New Size(1008, 25)
      ToolStrip.TabIndex = 2
      ToolStrip.Text = "ToolStrip1"
      ' 
      ' tsBtnSettings
      ' 
      tsBtnSettings.DisplayStyle = ToolStripItemDisplayStyle.Image
      tsBtnSettings.Image = CType(resources.GetObject("tsBtnSettings.Image"), Image)
      tsBtnSettings.ImageTransparentColor = Color.Magenta
      tsBtnSettings.Name = "tsBtnSettings"
      tsBtnSettings.Size = New Size(23, 22)
      tsBtnSettings.Text = "Settings"
      ' 
      ' StatusStrip
      ' 
      StatusStrip.Items.AddRange(New ToolStripItem() {tsStatusLabelInfo, tsStatusLabelAppInfo})
      StatusStrip.Location = New Point(0, 579)
      StatusStrip.Name = "StatusStrip"
      StatusStrip.Size = New Size(1008, 22)
      StatusStrip.TabIndex = 3
      StatusStrip.Text = "StatusStrip1"
      ' 
      ' tsStatusLabelInfo
      ' 
      tsStatusLabelInfo.AccessibleRole = AccessibleRole.None
      tsStatusLabelInfo.Name = "tsStatusLabelInfo"
      tsStatusLabelInfo.Size = New Size(12, 17)
      tsStatusLabelInfo.Text = "x"
      ' 
      ' tsStatusLabelAppInfo
      ' 
      tsStatusLabelAppInfo.Name = "tsStatusLabelAppInfo"
      tsStatusLabelAppInfo.Size = New Size(0, 17)
      ' 
      ' frmFM
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(1008, 601)
      Controls.Add(StatusStrip)
      Controls.Add(ToolStrip)
      Controls.Add(SplitContainer)
      Controls.Add(mnuFM)
      MainMenuStrip = mnuFM
      Name = "frmFM"
      StartPosition = FormStartPosition.Manual
      Text = "FileManagerForm"
      SplitContainer.Panel1.ResumeLayout(False)
      SplitContainer.Panel2.ResumeLayout(False)
      CType(SplitContainer, ComponentModel.ISupportInitialize).EndInit()
      SplitContainer.ResumeLayout(False)
      mnuFM.ResumeLayout(False)
      mnuFM.PerformLayout()
      ToolStrip.ResumeLayout(False)
      ToolStrip.PerformLayout()
      StatusStrip.ResumeLayout(False)
      StatusStrip.PerformLayout()
      ResumeLayout(False)
      PerformLayout()
   End Sub

   Friend WithEvents SplitContainer As SplitContainer
   Friend WithEvents pnlLeft As ctrlFilePanel
   Friend WithEvents pnlRight As ctrlFilePanel
   Friend WithEvents mnuFM As MenuStrip
   Friend WithEvents mnuFM_File As ToolStripMenuItem
   Friend WithEvents mnuFM_File_Exit As ToolStripMenuItem
   Friend WithEvents mnuFM_Settings As ToolStripMenuItem
   Friend WithEvents mnuFM_About As ToolStripMenuItem
   Friend WithEvents mnuFM_Tools As ToolStripMenuItem
   Friend WithEvents ToolStrip As ToolStrip
   Friend WithEvents tsBtnSettings As ToolStripButton
   Friend WithEvents StatusStrip As StatusStrip
   Friend WithEvents tsStatusLabelInfo As ToolStripStatusLabel
    Friend WithEvents tsStatusLabelAppInfo As ToolStripStatusLabel
   Friend WithEvents mnuFM_Settings_All As ToolStripMenuItem
End Class
