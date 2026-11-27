Public Class FrmSearch

    Private Sub SearchUOP_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles searchUOP.KeyDown
        Dim txtFind As String
        Try
            If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                'salvo il testo da ricercare
                txtFind = searchUOP.Text.Trim
                'carica la lista delle uop in base al testo ricercato
                Call FrmTree.CaricaUnitaOperativaInGriglia(txtFind)
            End If
        Catch ex As Exception
            FrmTree.logger.Error("frmtree.SearchUOP_Validated() - " & ex.Message)
        End Try
    End Sub



    ''' <summary>
    ''' lancia la ricerca dei dipendenti 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SearchDIP_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles searchDIP.KeyDown
        'premendo enter o tab da dentro il campo
        Dim txtFind As String
        Try
            If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                'salvo la stringa da ricercare
                txtFind = searchDIP.Text.Trim
                'carica i dipendenti in base al testo ricercato
                Call FrmTree.CaricaDipendenteInGriglia(txtFind, "DIPdescri")
            End If
        Catch ex As Exception
            FrmTree.logger.Error("frmtree.searchDIP_KeyDown() - " & ex.Message)
        End Try


    End Sub


End Class