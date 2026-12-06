Public Class frmCfg


   Private Sub frmCfg_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      With AppSettings.Current
         ' Main -------------------------------------------------------------

         ' Panels -----------------------------------------------------------
         txtBoxLeftPath.Text = .pathLeft
         txtBoxRightPath.Text = .pathRight

         ' CMD Copy/Move/Delete ---------------------------------------------
         chkBoxCMDAutoStart.Checked = .AutoStartCMDForm
         chkBoxCMDAutoClose.Checked = .AutoCloseCMDForm
         chkBoxCMDIgnoreErrors.Checked = .IgnoreAllErrorsCMDForm
         chkBoxCMDAlwaysOverwrite.Checked = .AlwaysOverwriteCMDForm
      End With
   End Sub

   Private Sub frmCfg_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
      With AppSettings.Current
         ' Main -------------------------------------------------------------

         ' Panels -----------------------------------------------------------
         .pathLeft = txtBoxLeftPath.Text
         .pathRight = txtBoxRightPath.Text

         ' CMD Copy/Move/Delete ---------------------------------------------
         .AutoStartCMDForm = chkBoxCMDAutoStart.Checked
         .AutoCloseCMDForm = chkBoxCMDAutoClose.Checked
         .IgnoreAllErrorsCMDForm = chkBoxCMDIgnoreErrors.Checked
         .AlwaysOverwriteCMDForm = chkBoxCMDAlwaysOverwrite.Checked
      End With
      AppSettings.Save()
   End Sub
End Class