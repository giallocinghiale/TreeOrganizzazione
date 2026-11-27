Public Class FrmProcesso
    Inherits FormPersistente
    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick

        Try

            If Not IsNothing(DataGridView2.CurrentRow) Then

                FrmTree.TreeProcess.SelectedNode = FrmTree.TreeProcess.Nodes.Find(DataGridView2.CurrentRow.Cells(21).Value, True)(0)
                'nasconde la colonna con la descrizione dell'unità operativa dalla griglia dei dipendenti
                FrmTree.Focus()
                FrmTree.TabPageProcess.Focus()
                FrmTree.TreeProcess.Focus()
                FrmTree.Refresh()


            End If
        Catch ex As Exception
            MsgBox("Errore durante ricerca processo nell'albero", vbCritical)
        End Try


    End Sub

    Private Sub FrmProcesso_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Me.Left = FrmTree.Left + FrmTree.Width + 10
        'Me.Top = MDIParent1.Height - Me.Height - 100

        Me.DataGridView2.Columns(2).Visible = False
        Me.DataGridView2.Columns(3).Visible = False
        Me.DataGridView2.Columns(4).Visible = False
        Me.DataGridView2.Columns(7).Visible = False
        Me.DataGridView2.Columns(8).Visible = False
        Me.DataGridView2.Columns(9).Visible = False
        Me.DataGridView2.Columns(10).Visible = False
        Me.DataGridView2.Columns(11).Visible = False
        Me.DataGridView2.Columns(12).Visible = False
        Me.DataGridView2.Columns(13).Visible = False
        Me.DataGridView2.Columns(14).Visible = False
        Me.DataGridView2.Columns(15).Visible = False
        Me.DataGridView2.Columns(16).Visible = False
        Me.DataGridView2.Columns(17).Visible = False
        Me.DataGridView2.Columns(19).Visible = False
        Me.DataGridView2.Columns(24).Visible = False


    End Sub
End Class