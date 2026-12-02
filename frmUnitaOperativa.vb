Public Class FrmUnitaOperativa
    Inherits FormPersistente
    ''' <summary>
    ''' su click sulla riga di un'unità operativa seleziona il nodo relativo sull'albero 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView2_CellMouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView2.CellMouseUp
        Try

            If Not IsNothing(DataGridView2.CurrentRow) Then

                FrmTree.TreeOrg.SelectedNode = FrmTree.TreeOrg.Nodes.Find(DataGridView2.CurrentRow.Cells(1).Value, True)(0)
                'nasconde la colonna con la descrizione dell'unità operativa dalla griglia dei dipendenti
                FrmTree.DataGridDipendenti.Columns(3).Visible = False
                FrmTree.DataGridDipendenti.Columns(4).Visible = False
                FrmTree.DataGridDipendenti.Columns(8).Visible = False
                FrmTree.Focus()
                frmTree.TreeOrg.Focus()


            End If
        Catch ex As Exception
            MsgBox("Errore durante ricerca unitaoperativa nell'albero", vbCritical)
        End Try

    End Sub


    Private Sub ContextMenuStrip2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ContextMenuStrip2.Click
        If Me.DataGridView2.GetCellCount( _
           DataGridViewElementStates.Selected) > 0 Then

            Try

                ' Add the selection to the clipboard.
                Clipboard.SetDataObject( _
                    Me.DataGridView2.GetClipboardContent())



            Catch ex As System.Runtime.InteropServices.ExternalException
                MessageBox.Show("The Clipboard could not be accessed. Please try again.")
            End Try

        End If

    End Sub

    Private Sub FrmUnitaOperativa_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Me.Left = FrmTree.Left + FrmTree.Width + 10
        'Me.Top = MDIParent1.Height - Me.Height - 100
    End Sub

    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick

    End Sub
End Class