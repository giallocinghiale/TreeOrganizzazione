Public Class frmSearchSched
    Inherits FormPersistente

    Private Sub frmSearchSched_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridSched.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
    End Sub



    Private Sub DataGridSched_CellMouseUp(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridSched.CellMouseUp
        Try
            If Not IsNothing(DataGridSched.CurrentRow) Then

                FrmScheduler.TreeSchedulazioni.SelectedNode = FrmScheduler.TreeSchedulazioni.Nodes.Find(DataGridSched.CurrentRow.Cells(1).Value, True)(0)
                FrmScheduler.Focus()
                FrmScheduler.TreeSchedulazioni.Focus()


            End If
        Catch ex As Exception
            MsgBox("Errore durante ricerca schedulazione nell'albero", vbCritical)
        End Try
    End Sub
End Class