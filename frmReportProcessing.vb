Public Class frmReportProcessing
    Public lnodoRPR As New List(Of ClassNodoReportProcessing)
    'Private lnodoRPRStato As New Object ''List(Of ClassReportprocessing_Stato)
    Private filtroStato As String
    Private filtroMatricola As String
    Private RPRidSelezionato As String
    Private PrivsOrderby As String
    Private PrivcolOrderby As String



    Private Sub RefreshTabella(ByVal sColonnaOrd As String, ByVal sOrderby As String)
        'Dim strquery As Data.DataRowCollection
        'Dim bindingSource2 As BindingSource

        Dim queryGroup As List(Of ClassReportprocessing_Stato)
        Dim queryprincipale As List(Of ClassNodoReportProcessing)

        frmTree.CollegaDB(MDIParent1.intDBScelto)

        CaricaReportProcessing(sColonnaOrd, sOrderby)


        ''sorted = lst.OrderBy(Function(x) x.GetType().GetProperty(_strColumnName01).GetValue(x)).ToList()

        Dim pi = GetType(ClassNodoReportProcessing).GetProperty(sColonnaOrd)




        If filtroStato <> "" Then
            queryprincipale = lnodoRPR.FindAll(Function(x) x.Stato = filtroStato).ToList
        Else
            If filtroMatricola <> "" Then
                filtroMatricola = Microsoft.VisualBasic.Strings.Right(String.Concat("0000000", filtroMatricola), 7)
                queryprincipale = lnodoRPR.FindAll(Function(x) (x.Matricola = filtroMatricola)).ToList
            Else
                If sOrderby = "asc" Then
                    queryprincipale = lnodoRPR.OrderBy(Function(x) pi.GetValue(x, Nothing)).ToList
                Else
                    queryprincipale = lnodoRPR.OrderByDescending(Function(x) pi.GetValue(x, Nothing)).ToList
                End If

            End If
        End If
        filtroStato = ""
        filtroMatricola = ""

        DataGridView1.DataSource = queryprincipale





        queryGroup = lnodoRPR.GroupBy(Function(m) m.Stato).Select(Function(g) New ClassReportprocessing_Stato With
                                                                             {.Stato = g.Key, .Items = g.Count}).ToList                    ''.Items = g.ToList()}).ToList

        DataGridView2.DataSource = queryGroup



        DataGridView1.Refresh()
        DataGridView2.Refresh()

    End Sub

    Private Sub frmReportProcessing_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        PrivcolOrderby = "RPRid"
        PrivsOrderby = "desc"
        RefreshTabella(PrivcolOrderby, PrivsOrderby)
        If MDIParent1.In_Debug Then
            Me.TextBox1.Visible = True

        Else
            Me.TextBox1.Visible = False
        End If
        Me.Top = 0
        Me.Left = 0
        Me.Width = MDIParent1.Width - 30
    End Sub


    Private Sub CaricaReportProcessing(ByVal sColonnaOrd As String, ByVal sOrderby As String)
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            frmTree.logger.Info("CaricaListaDipendenti() - inizio")
            'testa la connessione al db
            If frmTree.Sql.TestConnessione() Then

                'apre la connessione
                If frmTree.Sql.Apri() Then

                    If frmTree.Sql.Connesso Then
                        ' se é connesso correttamente
                        'inizializza progressivo
                        i = 1
                        'inizializza variabili
                        strsql = ""
                        strSqlTOT = ""
                        strSqlDett = ""

                        ''prepara la query di estrazione 


                        strsql = SQL_FROM + "Reportprocessing RPR"

                        strsql = strsql + SQL_INNER_JOIN + "Rapporto RAP" + SQL_ON + "RPR.REPid=RAP.RAPid"
                        strsql = strsql + SQL_INNER_JOIN + "Organizzazione ORG" + SQL_ON + "RAP.ORGid=ORG.ORGid"
                        strsql = strsql + SQL_INNER_JOIN + "Personale PER" + SQL_ON + "RPR.RPRutente=PER.PERid"

                        strsql = strsql + SQL_WHERE + "RPR.RPRaggior > " + MDIParent1.gstrDataRiferimentoGiornoPrima + "000000"


                        strSqlDett = SQL_SELECT + "RPRid = RPR.RPRid , ABI = ORG.ORGcode , RAPid = RAP.RAPid , RAPfile= RAP.RAPfile , Matricola = PER.PERmatric , Utente = (PER.PerCognom + ' ' + PER.PERnome) , TipoReport = RAP.RAPdescri , Aggiornato = RPR.RPRaggior , Stato = RPR.RPRstato , Parametri = RPR.RPRparame , Messaggio = RPR.RPRmessag , Progress  = RPR.RPRprogre  " & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql

                        ''                        strsqlGroup = SQL_SELECT + "Stato = RPR.RPRstato, Totale = count(*) " & strsql & " group by rpr.rprstato"



                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = frmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = frmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lnodoRPR.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()
                                lnodoRPR.Add(New ClassNodoReportProcessing(rs1("RPRid"), rs1("ABI"), rs1("RAPid"), rs1("RAPfile"), rs1("Matricola"), rs1("Utente"), rs1("TipoReport"), rs1("Aggiornato"), rs1("Stato"), rs1("Parametri"), rs1("Messaggio"), rs1("Progress")))
                                '   MDIParent1.ProgressBar1.Value = MDIParent1.ProgressBar1.Value + 1
                                '  If MDIParent1.ProgressBar1.Value Mod 100 = 0 Then
                                'System.Threading.Thread.Sleep(1)
                                'End If
                            End While

                        Else
                            frmTree.logger.Info("CaricaReportProcessing() - Stringa di Dipendenti non definita")
                        End If
                    Else
                        frmTree.logger.Info("CaricaReportProcessing() - Errore connessione a DB")
                    End If
                    frmTree.Sql.Chiudi()
                Else
                    frmTree.logger.Info("CaricaReportProcessing() - Errore apertura connessione DB")
                End If
            Else
                frmTree.logger.Info("CaricaReportProcessing() - Errore test connessione DB")
            End If
            frmTree.logger.Info("CaricaReportProcessing() - Finish")
        Catch ex As SqlClient.SqlException
            frmTree.logger.Error("CaricaReportProcessing() - Errore durante recupero dati dal db " & ex.Message)
            MsgBox("CaricaReportProcessing() - Errore durante recupero dati dal db " & ex.Message, MsgBoxStyle.Critical)
        Catch ex As Exception
            frmTree.logger.Error("CaricaReportProcessing() Exception - " & ex.Message)
            MsgBox("CaricaReportProcessing() Exception - " & ex.Message, MsgBoxStyle.Critical)


        End Try

    End Sub

    Private Sub ChangeStatoRPRid()
        Dim newstato As String
        Dim corretti As String = "RPEX"
        Dim ritorno As Object = Nothing
        Dim sqlStringExec As String
        Try
            If RPRidSelezionato <> "" Then
                If MsgBox("Vuoi modificare lo stato del report con rprid=" & RPRidSelezionato & "?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    newstato = InputBox("che stato vuoi assegnare (R,P,X,E) ?", "Assegna nuovo stato").ToUpper
                    If (corretti.Contains(newstato) And newstato <> "") Then
                        sqlStringExec = "update reportprocessing set rprstato='" & newstato & "' where rprid = " & RPRidSelezionato
                        frmTree.Sql.Apri()
                        frmTree.Sql.Execute(sqlStringExec, ritorno)
                        frmTree.Sql.Chiudi()

                    Else
                        MsgBox("stato NON consentito " & newstato)
                    End If
                Else
                    MsgBox("Operazione Annullata")
                End If
            End If
            RPRidSelezionato = ""

        Catch ex As Exception
            frmTree.logger.Error("ChangeStatoRPRid() Exception - " & ex.Message)
            MsgBox("ChangeStatoRPRid() Exception - " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub


    Private Sub cmdRefresh_Click(sender As System.Object, e As System.EventArgs) Handles cmdRefresh.Click
        RefreshTabella(PrivcolOrderby, PrivsOrderby)
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        If e.RowIndex > -1 Then
            RPRidSelezionato = DataGridView1.CurrentRow.Cells(0).Value
            ChangeStatoRPRid()
            RefreshTabella(PrivcolOrderby, PrivsOrderby)
        End If
    End Sub

    Private Sub DataGridView1_ColumnHeaderMouseDoubleClick(sender As Object, e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView1.ColumnHeaderMouseDoubleClick
        Dim sNomeColonna As String
        sNomeColonna = Me.DataGridView1.Columns(e.ColumnIndex).HeaderText
        ''controllo se la colonna precedentemente ordinata era la stessa
        If (PrivcolOrderby = sNomeColonna) Then
            If PrivsOrderby = "desc" Then
                PrivsOrderby = "asc"
            Else
                PrivsOrderby = "desc"
            End If
        Else
            PrivsOrderby = "desc"
            PrivcolOrderby = sNomeColonna
        End If

        RefreshTabella(PrivcolOrderby, PrivsOrderby)
    End Sub









    Private Sub DataGridView2_CellDoubleClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellDoubleClick
        ''MsgBox(e.RowIndex)
        filtroStato = DataGridView2.CurrentRow.Cells(0).Value
        RefreshTabella(PrivcolOrderby, PrivsOrderby)
    End Sub

    Private Sub TextBox2_Leave(sender As Object, e As System.EventArgs) Handles TextBox2.Leave
        filtroMatricola = TextBox2.Text
        RefreshTabella(PrivcolOrderby, PrivsOrderby)
    End Sub


End Class