Public Class FrmJoin
    Dim strTabJoinAttuale As String
    Dim strVistaAttuale As String
    Dim strPrimoAttuale As String
    Dim strSecondoAttuale As String
    Dim strCampoIndiceJoin As String
    Dim strNomeForm As String
    ''' <summary>
    ''' prepara le liste dalle diverse tabelle
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Preparazione()
        'Dim primaAbbrev As String = ""
        'Dim secondaAbbrev As String = ""
        'Dim primaQuery As String = ""
        'Dim secondaQuery As String = ""
        'Dim joinQuery As String = ""


        'Call CaricamentoListe.CaricaServizi()
        'Call CaricamentoListe.CaricaAmbienti()
        'Call CaricamentoListe.CaricaServer()
        'Call CaricamentoListe.CaricaCaratteristiche()
        'Call CaricamentoListe.CaricaAmbienteServizio()
        'Call CaricamentoListe.CaricaAmbienteServizio_Server()
        'Call CaricamentoListe.CaricaServer_Caratteristiche()
        'Call CaricamentoListe.CaricaVAmbienteServizio()
        'Call CaricamentoListe.CaricaVAmbienteServizio_Server()
        'Call CaricamentoListe.CaricaVServer_Caratteristiche()
    End Sub



    ''' <summary>
    ''' carica le tabelle a video con le liste relative 
    ''' </summary>
    ''' <param name="pstrprimo">abbreviazione prima tabella</param>
    ''' <param name="pstrsecondo">abbreviazione seconda tabella</param>
    ''' <remarks></remarks>
    Public Sub RefreshTabella(ByVal pstrPrimo As String, ByVal pstrSecondo As String) '', ByRef intOrderNCol As Integer)

        Dim source1 As New BindingSource()
        Try


            strPrimoAttuale = pstrPrimo
            strSecondoAttuale = pstrSecondo

            FrmTree.CollegaDB(MDIParent1.intDBScelto)

            Preparazione()



            Me.DataGridView1.DataSource = Nothing
            Me.DataGridView2.DataSource = Nothing
            Me.DataGridViewJoin.DataSource = Nothing



            If pstrPrimo = "SER" And pstrSecondo = "AMB" Then


                Me.DataGridView1.DataSource = CaricamentoListe.lNodoSER
                Me.Label1.Text = "Servizio"
                Me.DataGridView2.DataSource = CaricamentoListe.lNodoAMB
                Me.Label2.Text = "Ambiente"
                source1.DataSource = CaricamentoListe.lNodoV_AMBSER

                Me.Label3.Text = "Ambiente - Servizio"

                Me.DataGridViewJoin.DataSource = source1
                strCampoIndiceJoin = "AMSid"
                strTabJoinAttuale = "ARK_J_AmbienteServizio"

                strVistaAttuale = "V_ARK_AmbienteServizio"

                strNomeForm = "Associazione Ambienti - Servizi"

            End If


            If pstrPrimo = "AMBSER" And pstrSecondo = "SRV" Then


                Me.DataGridView1.DataSource = CaricamentoListe.lNodoV_AMBSER
                Me.Label1.Text = "Ambiente - Servizio"
                Me.DataGridView2.DataSource = CaricamentoListe.lNodoSRV
                Me.Label1.Text = "Server"
                source1.DataSource = CaricamentoListe.lNodoV_AMBSER_SRV
                Me.Label3.Text = "Ambiente Servizio - Server"

                Me.DataGridViewJoin.DataSource = source1
                strCampoIndiceJoin = "SSRid"
                strTabJoinAttuale = "ARK_J_AmbienteServizio_Server"

                strVistaAttuale = "V_ARK_AmbienteServizio_Server"

                strNomeForm = "Associazione degli Ambienti Servizio - Server"

            End If



            If pstrPrimo = "SRV" And pstrSecondo = "CAR" Then


                Me.DataGridView1.DataSource = CaricamentoListe.lNodoSRV
                Label1.Text = "Server"
                Me.DataGridView2.DataSource = CaricamentoListe.lNodoCAR
                Label2.Text = "Caratteristiche"
                source1.DataSource = CaricamentoListe.lNodoV_SRVCAR
                Label3.Text = "Server - Caratteristiche"

                Me.DataGridViewJoin.DataSource = source1
                strCampoIndiceJoin = "SRCid"
                strTabJoinAttuale = "ARK_J_Server_Caratteristiche"
                strVistaAttuale = "V_ARK_Server_Caratteristiche"

                strNomeForm = "Associazione Caratteristiche a Server"

            End If


            Me.Text = strNomeForm
            Me.Visible = True

        Catch ex As Exception
            FrmTree.logger.Error("frmjoin.RefreshTabella() - " & ex.Message)
            MsgBox("frmjoin.RefreshTabella() - " & ex.Message)

        End Try





    End Sub
    ''' <summary>
    '''  inserisce i dati sulla tabella di join scelta
    ''' </summary>

    Private Sub AssociaPrimoaSecondo()
        Dim PrimoSelezionato As Integer = -1
        Dim SecondoSelezionato As Integer = -1
        Dim iSoloUnivoco As Integer
        Dim ritorno As Integer
        Dim sqlStringExec As String

        Dim SRCvalore As String = ""
        Dim SRCnota As String = ""


        With DataGridView1

            PrimoSelezionato = .Rows(.CurrentRow.Index).Cells(0).Value.ToString
        End With


        With DataGridView2

            SecondoSelezionato = .Rows(.CurrentRow.Index).Cells(0).Value.ToString
        End With



        If strTabJoinAttuale = "ARK_J_AmbienteServizio" Then
            If PrimoSelezionato > -1 And SecondoSelezionato > -1 Then
                MsgBox(PrimoSelezionato & " " & SecondoSelezionato)
                If CaricamentoListe.lNodoAMBSER.FindAll(Function(p) p.SERId = PrimoSelezionato And p.AMBId = SecondoSelezionato).Count > 0 Then
                    MsgBox("Già esistente")
                Else                '          FROM([SPHERA_BPER].[dbo].[ARK_J_AmbienteServizio])
                    sqlStringExec = SQL_INSERT_INTO & "[SPHERA_BPER].[dbo].[" & strTabJoinAttuale & "]" & "(SERId,AMBid,AMSAggior,AMSUser)" & SQL_VALUES & "(" & PrimoSelezionato & "," & SecondoSelezionato & ", getdate()  ," & MDIParent1.gCURRENTUSER & ")"
                    FrmTree.Sql.Apri()
                    FrmTree.Sql.Execute(sqlStringExec, ritorno)


                    FrmTree.Sql.Chiudi()

                End If

            Else
                MsgBox("non sono stati selezionati valori")
            End If
        End If
        ''----------------------
        If strTabJoinAttuale = "ARK_J_AmbienteServizio_Server" Then

            If PrimoSelezionato > -1 And SecondoSelezionato > -1 Then
                MsgBox(PrimoSelezionato & " " & SecondoSelezionato)
                If CaricamentoListe.lNodoAMBSER_SRV.FindAll(Function(p) p.AMSId = PrimoSelezionato And p.SRVId = SecondoSelezionato).Count > 0 Then
                    MsgBox("Già esistente")
                Else                '        

                    ''[SRVid], [AMSid], [SSRAggior], [SSRuser]

                    sqlStringExec = SQL_INSERT_INTO & "[SPHERA_BPER].[dbo].[" & strTabJoinAttuale & "]" & "(AMSid,SRVid, SSRAggior, SSRuser)" & SQL_VALUES & "(" & PrimoSelezionato & "," & SecondoSelezionato & ",  getdate()," & MDIParent1.gCURRENTUSER & ")"
                    FrmTree.Sql.Apri()
                    FrmTree.Sql.Execute(sqlStringExec, ritorno)


                    FrmTree.Sql.Chiudi()

                End If

            Else
                MsgBox("non sono stati selezionati valori")
            End If
        End If
        '---------------------------------------
        If strTabJoinAttuale = "ARK_J_Server_Caratteristiche" Then
            If PrimoSelezionato > -1 And SecondoSelezionato > -1 Then
                ' 20210128 se si tratta di una caratteristica univoca  tipo s.o. non pemettere altri inserimenti su stesso server. se si tratta di disco invece non è univoco e posso inserire
                With DataGridView2
                    iSoloUnivoco = .Rows(.CurrentRow.Index).Cells(2).Value.ToString
                End With
                ' MsgBox(PrimoSelezionato & " " & SecondoSelezionato)
                If (CaricamentoListe.lNodoSRVCAR.FindAll(Function(p) p.SRVId = PrimoSelezionato And p.CARId = SecondoSelezionato).Count > 0) And (iSoloUnivoco = 1) Then
                    MsgBox("Già esistente")
                Else                '        
                    SRCvalore = InputBox("Inserire valore della caratteristica")
                    SRCnota = InputBox("Inserire nota alla caratteristica da aggiungere")
                    ''[SRVid], [AMSid], [SSRAggior], [SSRuser]

                    sqlStringExec = SQL_INSERT_INTO & "[SPHERA_BPER].[dbo].[" & strTabJoinAttuale & "]" & "(SRVid,CARid,SRCvalore,SRCnota,SRCaggior,SRCuser)" & SQL_VALUES & "(" & PrimoSelezionato & "," & SecondoSelezionato & ",'" & SRCvalore & "','" & SRCnota & "',  getdate()," & MDIParent1.gCURRENTUSER & ")"
                    FrmTree.Sql.Apri()
                    FrmTree.Sql.Execute(sqlStringExec, ritorno)


                    FrmTree.Sql.Chiudi()

                End If

            Else
                MsgBox("non sono stati selezionati valori")
            End If
        End If

        RefreshTabella(strPrimoAttuale, strSecondoAttuale)


    End Sub

    ''' <summary>
    ''' al click richiama funzione di associazione
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAssocia.Click
        Call AssociaPrimoaSecondo()


    End Sub
    ''' <summary>
    '''  cancella dal db la selezione desiderata
    ''' </summary>
    ''' <param name="strselezionato"></param>
    Private Sub CancellazioneSelezione(ByVal strselezionato As String)
        Dim cToDel As New Object
        Dim strupdate As String
        Dim Ilog As Integer

        strupdate = SQL_DELETE & SQL_FROM & "sphera_bper.dbo." & strTabJoinAttuale & SQL_WHERE & strCampoIndiceJoin & " = " & strselezionato

        FrmTree.Sql.Apri()
        FrmTree.Sql.Execute(strUpdate, ILog)
        If ilog = -547 Then
            MsgBox("IMPOSSIBILE rimuovere il record. Ha collegamenti su altre tabelle.")
        End If
        FrmTree.Sql.Chiudi()

        RefreshTabella(strPrimoAttuale, strSecondoAttuale)

    End Sub

    ''' <summary>
    ''' recupera id da cancellare e chiama la procedura idonea
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CancellaSelezioneToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CancellaSelezioneToolStripMenuItem.Click
        Dim strSelezionato As String


        strSelezionato = DataGridViewJoin.CurrentRow.Cells(0).Value.ToString
        CancellazioneSelezione(strSelezionato)





        'Select Case strOggettoAbbrev
        '    Case "CAR"
        '        cToDel = lNodoCAR.Find(Function(p) p.CARId = strSelezionato)
        '    Case "SER"
        '        cToDel = lNodoSER.Find(Function(p) p.SERid = strSelezionato)
        '    Case "SRV"
        '        cToDel = lNodoSRV.Find(Function(p) p.SRVid = strSelezionato)
        '    Case "AMB"
        '        cToDel = lNodoAMB.Find(Function(p) p.AMBId = strSelezionato)
        '    Case Else
        'End Select

        'CancellazioneLogicaOggetto(cToDel)
    End Sub


    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub



    Private Sub ModificaSelezioneToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ModificaSelezioneToolStripMenuItem.Click
        Dim strSelezionato As String
        Dim cToModify As New Object

        strSelezionato = DataGridViewJoin.CurrentRow.Cells(0).Value.ToString



        Select Case strTabJoinAttuale
            Case "ARK_J_Server_Caratteristiche"
                cToModify = lNodoSRVCAR.Find(Function(p) p.SRCId = strSelezionato)
            Case "ARK_J_AmbienteServizio_Server"
                cToModify = lNodoAMBSER_SRV.Find(Function(p) p.SSRId = strSelezionato)
            Case "ARK_J_AmbienteServizio"
                cToModify = lNodoAMBSER.Find(Function(p) p.AMSId = strSelezionato)

        End Select


        Call Modificaoggetto(cToModify)
    End Sub

    Private Sub ModificaOggetto(ByRef OggettoScelto As Object)
        frmCreateModify.ModifyOggettoClasse(OggettoScelto, "M")
        'RefreshTabella(strOggettoAbbrev)

        RefreshTabella(strPrimoAttuale, strSecondoAttuale)
    End Sub

    Private Sub DataGridViewJoin_ColumnHeaderMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridViewJoin.ColumnHeaderMouseDoubleClick
        'MsgBox(e.ColumnIndex)
        'Dim unused = sender.Columns(e.ColumnIndex).ToString
        'MsgBox(unused)
    End Sub
End Class