Public Class FrmAbilitazioniProfili



    Private Sub ContextMenuStrip1_Click(sender As Object, e As System.EventArgs) Handles ContextMenuStrip1.Click
        If Me.DataGridView1.GetCellCount(
       DataGridViewElementStates.Selected) > 0 Then

            Try

                ' Add the selection to the clipboard.
                Clipboard.SetDataObject(
                    Me.DataGridView1.GetClipboardContent())



            Catch ex As System.Runtime.InteropServices.ExternalException
                frmTree.logger.Error("frmAbilitazioniProfili.contextmenustrip1_click - InteropServices.ExternalException " & ex.Message)
                MessageBox.Show("The Clipboard could not be accessed. Please try again.")
            Catch ex As Exception
                frmTree.logger.Error("frmAbilitazioniProfili.contextmenustrip1_click " & ex.Message)
            End Try

        End If
    End Sub

    Private Sub FrmAbilitazioniProfili_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class