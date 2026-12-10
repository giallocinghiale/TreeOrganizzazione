Public Class frmTeam
    Inherits FormPersistente
    Private Sub DataGridView2_CellMouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView2.CellMouseUp
        Try

            If Not IsNothing(DataGridView2.CurrentRow) Then

                FrmTree.TreeOrg.SelectedNode = FrmTree.TreeOrg.Nodes.Find(DataGridView2.CurrentRow.Cells(1).Value, True)(0)

                FrmTree.Focus()
                FrmTree.TreeOrg.Focus()


            End If
        Catch ex As Exception
            MsgBox("Errore durante ricerca team nell'albero", vbCritical)
        End Try

    End Sub

    Private Sub ContextMenuStrip2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ContextMenuStrip2.Click
        If Me.DataGridView2.GetCellCount(
           DataGridViewElementStates.Selected) > 0 Then

            Try

                ' Add the selection to the clipboard.
                Clipboard.SetDataObject(
                    Me.DataGridView2.GetClipboardContent())



            Catch ex As System.Runtime.InteropServices.ExternalException
                MessageBox.Show("The Clipboard could not be accessed. Please try again.")
            End Try

        End If

    End Sub

    Private Sub frmTeam_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Me.Left = FrmTree.Left + FrmTree.Width + 10
        'Me.Top = MDIParent1.Height - Me.Height - 100
    End Sub

    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick

    End Sub
End Class