Public Class FrmDipendente
    Inherits FormPersistente
    ''' <summary>
    ''' su click sulla riga di un dipendente seleziona il nodo relativo all'unità operativa del dipendente sull'albero
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>

    Private Sub DataGridView2_CellMouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView2.CellMouseUp
        Try
            If Not IsNothing(DataGridView2.CurrentRow) Then
                'cerca il nodo relativo all'unità operativa della riga del dipendente selezionata
                FrmTree.TreeOrg.SelectedNode = FrmTree.TreeOrg.Nodes.Find(DataGridView2.CurrentRow.Cells(4).Value, True)(0)
                'nasconde la colonna con la descrizione dell'unità operativa dalla griglia dei dipendenti
                FrmTree.DataGridDipendenti.Columns(3).Visible = False
                FrmTree.DataGridDipendenti.Columns(4).Visible = False
                FrmTree.DataGridDipendenti.Columns(8).Visible = False
                FrmTree.Focus()
                FrmTree.TreeOrg.Focus()
            End If
        Catch ex As Exception
            MsgBox("Errore durante ricerca dell'utente selezionato", vbCritical)
        End Try
    End Sub
    ''' <summary>
    ''' al click del tasto destro del mouse sulla griglia dei dipendenti mostra il menu contestuale 
    ''' per copiare i dati selezionati
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>


    Private Sub CopyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CopyToolStripMenuItem.Click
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
    ''' <summary>
    ''' esporta la griglia dei dipendenti in un file excel
    ''' </summary>
    Private Sub ExportDataGridinExcel()
        'definisce le variabili per l'excel
        Dim oExcel As Excel.Application
        Dim oBook As Excel.Workbook
        Dim oSheet As Excel.Worksheet
        Dim iRowIndex As Integer
        Try
            'crea gli oggetti per excel
            oExcel = CreateObject("Excel.Application")
            oBook = oExcel.Workbooks.Add(Type.Missing)
            oSheet = oBook.Worksheets(1)
            'rende visibile il foglio
            oExcel.Visible = False
            'imposta formato testo su tutte le celle
            oExcel.Cells.NumberFormat = "@"
            'riga di partenza
            iRowIndex = 1

            Dim columnsCount As Integer = DataGridView2.Columns.Count
            For Each column In DataGridView2.Columns
                oSheet.Cells(1, column.Index + 1).Value = column.Name
            Next

            For i As Integer = 0 To DataGridView2.Rows.Count - 1
                Dim columnIndex As Integer = 0
                Do Until columnIndex = columnsCount
                    oSheet.Cells(i + 2, columnIndex + 1).Value = DataGridView2.Item(columnIndex, i).Value.ToString
                    columnIndex += 1
                Loop
            Next

            'compila la testata dell'excel
            'Call TestataXLSDipendenti(oSheet)
            ''richiama la procedura ricorsiva per la compilazione dell'excel 
            'Call DettagliXLSDipendentiRicorsiva(oSheet, iRowIndex, pidced)
            'formatta automaticamente le colonne per mostrare tutto il contenuto
            oSheet.Cells.EntireColumn.AutoFit()
            'rende visibile l'xls
            oExcel.Visible = True
        Catch ex As Exception
            frmTree.logger.Error("frmtree.EstraiXLSDipendentiRamo() - " & ex.Message)
        End Try

    End Sub
    ''' <summary>
    ''' lancia esecuzione export  lista dei dipendenti in excel
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub EstraiListaInExcelToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles EstraiListaInExcelToolStripMenuItem.Click
        'estrae la lista dei dipendenti in excel
        Call ExportDataGridinExcel()
    End Sub




End Class