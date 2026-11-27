
Module CaricamentoListe
    Public lNodoAMBSER As New List(Of ClassAmbienteServizio)
    Public lNodoAMBSER_SRV As New List(Of ClassAmbienteServizio_Server)
    Public lNodoSER As New List(Of ClassServizio)
    Public lNodoCAR As New List(Of ClassCaratteristica)
    Public lNodoSRV As New List(Of ClassServer)
    Public lNodoAMB As New List(Of ClassAmbiente)
    Public lNodoSRVCAR As New List(Of ClassServerCaratteristiche)
    Public lNodoV_AMBSER As New List(Of ClassVAmbienteServizio)
    Public lNodoV_AMBSER_SRV As New List(Of ClassVAmbienteServizio_Server)
    Public lNodoV_SRVCAR As New List(Of ClassVServerCaratteristiche)


    ''' <summary>
    ''' carica le caratteristiche dal database e le memorizza nella lista lNodoCAR
    ''' </summary>
    Public Sub CaricaCaratteristiche() ''ByVal sColonnaOrd As String, ByVal sOrderby As String)
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            frmTree.logger.Info("CaricaCaratteristiche() - inizio")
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


                        strsql = SQL_FROM + "sphera_bper.dbo.ARK_Caratteristica"

                        ' [AMBid] [int] IDENTITY(1,1) NOT NULL,
                        '[AMBdescri] [nvarchar](20) NULL,
                        '[AMBabbrev] [nvarchar](5) NULL,
                        '[AMBaggior] [date] NULL,
                        '[AMBuser] [int] NULL,


                        strSqlDett = SQL_SELECT + "CARid,CARdescri,CARabbrev,CARaggior,CARuser,CARUnivoco" & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql

                        ''                        strsqlGroup = SQL_SELECT + "Stato = RPR.RPRstato, Totale = count(*) " & strsql & " group by rpr.rprstato"



                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = frmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = frmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            '     Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lNodoCAR.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()
                                '                               
                                lNodoCAR.Add(New ClassCaratteristica(rs1("CARid"), rs1("CARdescri"), rs1("CARabbrev"), rs1("CARaggior"), rs1("CARuser"), rs1("CARUnivoco")))
                                '   MDIParent1.ProgressBar1.Value = MDIParent1.ProgressBar1.Value + 1
                                '  If MDIParent1.ProgressBar1.Value Mod 100 = 0 Then
                                'System.Threading.Thread.Sleep(1)
                                'End If
                            End While

                        Else
                            frmTree.logger.Info("CaricaCaratteristiche() - Stringa  non definita")
                        End If
                    Else
                        frmTree.logger.Info("CaricaCaratteristiche() - Errore connessione a DB")
                    End If
                    frmTree.Sql.Chiudi()
                Else
                    frmTree.logger.Info("CaricaCaratteristiche() - Errore apertura connessione DB")
                End If
            Else
                frmTree.logger.Info("CaricaCaratteristiche() - Errore test connessione DB")
            End If
            frmTree.logger.Info("CaricaCaratteristiche() - Finish")
        Catch ex As SqlClient.SqlException
            frmTree.logger.Error("CaricaCaratteristiche() - Errore durante recupero dati dal db " & ex.Message)
            MsgBox("CaricaCaratteristiche() - Errore durante recupero dati dal db " & ex.Message, MsgBoxStyle.Critical)
        Catch ex As Exception
            frmTree.logger.Error("CaricaCaratteristiche() Exception - " & ex.Message)
            MsgBox("CaricaCaratteristiche() Exception - " & ex.Message, MsgBoxStyle.Critical)


        End Try

    End Sub

    Public Sub CaricaServer() ''ByVal sColonnaOrd As String, ByVal sOrderby As String)
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            frmTree.logger.Info("CaricaListaServer() - inizio")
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


                        strsql = SQL_FROM + "sphera_bper.dbo.ARK_SERVER"


                        strSqlDett = SQL_SELECT + "SRVid,SRVname,srvip=isnull(SRVip,'mancante'),SRVdescri,SRVaggior,SRVuser" & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql

                        ''                        strsqlGroup = SQL_SELECT + "Stato = RPR.RPRstato, Totale = count(*) " & strsql & " group by rpr.rprstato"



                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = frmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = frmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            '     Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lNodoSRV.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()
                                '                               
                                lNodoSRV.Add(New ClassServer(rs1("SRVid"), rs1("SRVname"), rs1("SRVip"), rs1("SRVdescri"), rs1("SRVaggior"), rs1("SRVuser")))
                                '   MDIParent1.ProgressBar1.Value = MDIParent1.ProgressBar1.Value + 1
                                '  If MDIParent1.ProgressBar1.Value Mod 100 = 0 Then
                                'System.Threading.Thread.Sleep(1)
                                'End If
                            End While

                        Else
                            frmTree.logger.Info("CaricaListaServer() - Stringa  non definita")
                        End If
                    Else
                        frmTree.logger.Info("CaricaListaServer() - Errore connessione a DB")
                    End If
                    frmTree.Sql.Chiudi()
                Else
                    frmTree.logger.Info("CaricaListaServer() - Errore apertura connessione DB")
                End If
            Else
                frmTree.logger.Info("CaricaListServer() - Errore test connessione DB")
            End If
            frmTree.logger.Info("CaricaListaServer() - Finish")
        Catch ex As SqlClient.SqlException
            frmTree.logger.Error("CaricaListaServer() - Errore durante recupero dati dal db " & ex.Message)
            MsgBox("CaricaListaServer() - Errore durante recupero dati dal db " & ex.Message, MsgBoxStyle.Critical)
        Catch ex As Exception
            frmTree.logger.Error("CaricaListaServer() Exception - " & ex.Message)
            MsgBox("CaricaListaServer() Exception - " & ex.Message, MsgBoxStyle.Critical)


        End Try

    End Sub
    Public Sub CaricaAmbienteServizio()
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            frmTree.logger.Info("CaricaListaAmbienteServizio() - inizio")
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


                        strsql = SQL_FROM + "sphera_bper.dbo.ARK_J_AMBIENTESERVIZIO"


                        strSqlDett = SQL_SELECT + "*" & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql


                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = frmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = frmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            '     Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lNodoAMBSER.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()

                                lNodoAMBSER.Add(New ClassAmbienteServizio(rs1("AMSid"), rs1("SERId"), rs1("AMBid"), rs1("AMSaggior"), rs1("AMSuser")))

                            End While

                        Else
                            frmTree.logger.Info("CaricaListaAmbienteServizi() - Stringa  non definita")
                        End If
                    Else
                        frmTree.logger.Info("CaricaListaAmbienteServizi() - Errore connessione a DB")
                    End If
                    frmTree.Sql.Chiudi()
                Else
                    frmTree.logger.Info("CaricaListaAmbienteServizi() - Errore apertura connessione DB")
                End If
            Else
                frmTree.logger.Info("CaricaListAMbienteServizi() - Errore test connessione DB")
            End If
            frmTree.logger.Info("CaricaListaAmbineteServizi() - Finish")
        Catch ex As SqlClient.SqlException
            frmTree.logger.Error("CaricaListaAmbineteServizi() - Errore durante recupero dati dal db " & ex.Message)

        Catch ex As Exception


            frmTree.logger.Error("CaricaListaAmbineteServizi() Exception - " & ex.Message)

        End Try
    End Sub

    'CREATE TABLE [dbo].[ARK_J_AmbienteServizio_Server](

    Public Sub CaricaAmbienteServizio_Server()
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            frmTree.logger.Info("CaricaListaAmbienteServizio_Server() - inizio")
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


                        strsql = SQL_FROM + "sphera_bper.dbo.ARK_J_AmbienteServizio_Server"


                        strSqlDett = SQL_SELECT + "*" & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql


                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = frmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = frmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            '     Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lNodoAMBSER_SRV.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()
                                '	[SSRid] [int] IDENTITY(1,1) NOT NULL,
                                '	[SRVid] [int] NULL,
                                '	[AMSid] [int] NULL,
                                '	[SSRAggior] [date] NULL,
                                '	[SSRuser] [int] NULL,
                                lNodoAMBSER_SRV.Add(New ClassAmbienteServizio_Server(rs1("SSRid"), rs1("SRVId"), rs1("AMSid"), rs1("SSRaggior"), rs1("SSRuser")))

                            End While

                        Else
                            frmTree.logger.Info("CaricaListaAmbienteServizi_server() - Stringa  non definita")
                        End If
                    Else
                        frmTree.logger.Info("CaricaListaAmbienteServizi_server() - Errore connessione a DB")
                    End If
                    frmTree.Sql.Chiudi()
                Else
                    frmTree.logger.Info("CaricaListaAmbienteServizi_server() - Errore apertura connessione DB")
                End If
            Else
                frmTree.logger.Info("CaricaListAMbienteServizi_server() - Errore test connessione DB")
            End If
            frmTree.logger.Info("CaricaListaAmbineteServizi_server() - Finish")
        Catch ex As SqlClient.SqlException
            frmTree.logger.Error("CaricaListaAmbineteServizi_server() - Errore durante recupero dati dal db " & ex.Message)

        Catch ex As Exception


            frmTree.logger.Error("CaricaListaAmbienteServizi_server() Exception - " & ex.Message)

        End Try
    End Sub

    'CREATE TABLE [dbo].[ARK_J_Server_Caratteristiche](
    '	[SRCid] [int] IDENTITY(1,1) NOT NULL,
    '	[SRVid] [int] NULL,
    '	[CARid] [int] NULL,
    '	[SRCvalore] [nvarchar](50) NULL,
    '	[SRCnota] [nvarchar](255) NULL,
    '	[SRCaggior] [date] NULL,
    '	[SRCuser] [int] NULL
    Public Sub CaricaServer_Caratteristiche()
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            frmTree.logger.Info("CaricaServer_Caratteristiche() - inizio")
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


                        strsql = SQL_FROM + "sphera_bper.dbo.ARK_J_Server_Caratteristiche"


                        strSqlDett = SQL_SELECT + "*" & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql


                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = frmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = frmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            '     Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lNodoSRVCAR.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()
                                '	[SRCid] [int] IDENTITY(1,1) NOT NULL,
                                '	[SRVid] [int] NULL,
                                '	[CARid] [int] NULL,
                                '	[SRCvalore] [nvarchar](50) NULL,
                                '	[SRCnota] [nvarchar](255) NULL,
                                '	[SRCaggior] [date] NULL,
                                '	[SRCuser] [int] NULL
                                lNodoSRVCAR.Add(New ClassServerCaratteristiche(rs1("SRCid"), rs1("SRVId"), rs1("CARid"), rs1("SRCValore"), rs1("SRCNota"), rs1("SRCAggior"), rs1("SRCUser")))

                            End While

                        Else
                            frmTree.logger.Info("CaricaServer_Caratteristiche() - Stringa  non definita")
                        End If
                    Else
                        frmTree.logger.Info("CaricaServer_Caratteristiche() - Errore connessione a DB")
                    End If
                    frmTree.Sql.Chiudi()
                Else
                    frmTree.logger.Info("CaricaServer_Caratteristiche() - Errore apertura connessione DB")
                End If
            Else
                frmTree.logger.Info("CaricaServer_Caratteristiche() - Errore test connessione DB")
            End If
            frmTree.logger.Info("CaricaServer_Caratteristiche() - Finish")
        Catch ex As SqlClient.SqlException
            frmTree.logger.Error("CaricaServer_Caratteristiche() - Errore durante recupero dati dal db " & ex.Message)

        Catch ex As Exception


            frmTree.logger.Error("CaricaServer_Caratteristiche() Exception - " & ex.Message)

        End Try
    End Sub


    Public Sub CaricaServizi() ''ByVal sColonnaOrd As String, ByVal sOrderby As String)
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            frmTree.logger.Info("CaricaListaServizi() - inizio")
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


                        strsql = SQL_FROM + "sphera_bper.dbo.ARK_SERVIZIO"


                        strSqlDett = SQL_SELECT + "*" & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql

                        ''                        strsqlGroup = SQL_SELECT + "Stato = RPR.RPRstato, Totale = count(*) " & strsql & " group by rpr.rprstato"



                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = frmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = frmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            '     Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lnodoSER.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()
                                '                               [SERId] [int] IDENTITY(1,1) NOT NULL,
                                '[SERDescri] [nvarchar](100) NULL,
                                '[SERAbbrev] [nvarchar](15) NULL,
                                '[SERAggior] [datetime] NULL,
                                '[SERUser]
                                lnodoSER.Add(New ClassServizio(rs1("SERid"), rs1("SERdescri"), rs1("SERabbrev"), rs1("SERaggior"), rs1("SERuser")))
                                '   MDIParent1.ProgressBar1.Value = MDIParent1.ProgressBar1.Value + 1
                                '  If MDIParent1.ProgressBar1.Value Mod 100 = 0 Then
                                'System.Threading.Thread.Sleep(1)
                                'End If
                            End While

                        Else
                            frmTree.logger.Info("CaricaListaServizi() - Stringa di Dipendenti non definita")
                        End If
                    Else
                        frmTree.logger.Info("CaricaListaServizi() - Errore connessione a DB")
                    End If
                    frmTree.Sql.Chiudi()
                Else
                    frmTree.logger.Info("CaricaListaServizi() - Errore apertura connessione DB")
                End If
            Else
                frmTree.logger.Info("CaricaListServizi() - Errore test connessione DB")
            End If
            frmTree.logger.Info("CaricaListaServizi() - Finish")
        Catch ex As SqlClient.SqlException
            frmTree.logger.Error("CaricaListaServizi() - Errore durante recupero dati dal db " & ex.Message)
            MsgBox("CaricaListaServizi() - Errore durante recupero dati dal db " & ex.Message, MsgBoxStyle.Critical)
        Catch ex As Exception
            frmTree.logger.Error("CaricaListaServizi() Exception - " & ex.Message)
            MsgBox("CaricaListaServizi() Exception - " & ex.Message, MsgBoxStyle.Critical)


        End Try

    End Sub

    Public Sub CaricaAmbienti() ''ByVal sColonnaOrd As String, ByVal sOrderby As String)
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            frmTree.logger.Info("CaricaListaServer() - inizio")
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


                        strsql = SQL_FROM + "sphera_bper.dbo.ARK_AMBIENTE"

                        ' [AMBid] [int] IDENTITY(1,1) NOT NULL,
                        '[AMBdescri] [nvarchar](20) NULL,
                        '[AMBabbrev] [nvarchar](5) NULL,
                        '[AMBaggior] [date] NULL,
                        '[AMBuser] [int] NULL,


                        strSqlDett = SQL_SELECT + "AMBid,AMBdescri,AMBabbrev,AMBaggior,AMBuser" & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql

                        ''                        strsqlGroup = SQL_SELECT + "Stato = RPR.RPRstato, Totale = count(*) " & strsql & " group by rpr.rprstato"



                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = frmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = frmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            '     Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lNodoAMB.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()
                                '                               
                                lNodoAMB.Add(New ClassAmbiente(rs1("AMBid"), rs1("AMBdescri"), rs1("AMBabbrev"), rs1("AMBaggior"), rs1("AMBuser")))
                                '   MDIParent1.ProgressBar1.Value = MDIParent1.ProgressBar1.Value + 1
                                '  If MDIParent1.ProgressBar1.Value Mod 100 = 0 Then
                                'System.Threading.Thread.Sleep(1)
                                'End If
                            End While

                        Else
                            frmTree.logger.Info("CaricaListaAmbiente() - Stringa  non definita")
                        End If
                    Else
                        frmTree.logger.Info("CaricaListaAmbiente() - Errore connessione a DB")
                    End If
                    frmTree.Sql.Chiudi()
                Else
                    frmTree.logger.Info("CaricaListaAmbiente() - Errore apertura connessione DB")
                End If
            Else
                frmTree.logger.Info("CaricaListaAmbiente() - Errore test connessione DB")
            End If
            frmTree.logger.Info("CaricaListaAmbiente() - Finish")
        Catch ex As SqlClient.SqlException
            frmTree.logger.Error("CaricaListaAmbiente() - Errore durante recupero dati dal db " & ex.Message)
            MsgBox("CaricaListaAmbiente() - Errore durante recupero dati dal db " & ex.Message, MsgBoxStyle.Critical)
        Catch ex As Exception
            frmTree.logger.Error("CaricaListaAmbiente() Exception - " & ex.Message)
            MsgBox("CaricaListaAmbiente() Exception - " & ex.Message, MsgBoxStyle.Critical)


        End Try

    End Sub

    Public Sub CaricaVAmbienteServizio()
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            FrmTree.logger.Info("CaricaListaVAmbienteServizio() - inizio")
            'testa la connessione al db
            If FrmTree.Sql.TestConnessione() Then

                'apre la connessione
                If FrmTree.Sql.Apri() Then

                    If FrmTree.Sql.Connesso Then
                        ' se é connesso correttamente
                        'inizializza progressivo
                        i = 1
                        'inizializza variabili
                        strsql = ""
                        strSqlTOT = ""
                        strSqlDett = ""

                        ''prepara la query di estrazione 


                        strsql = SQL_FROM + "sphera_bper.dbo.V_ARK_AmbienteServizio"


                        strSqlDett = SQL_SELECT + "*" & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql


                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = FrmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = FrmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            '     Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lNodoV_AMBSER.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()

                                lNodoV_AMBSER.Add(New ClassVAmbienteServizio(rs1("AMSid"), rs1("SERDescri"), rs1("AMBDescri"), rs1("AMSaggior"), rs1("AMSuser")))

                            End While

                        Else
                            FrmTree.logger.Info("CaricaListaVAmbienteServizi() - Stringa  non definita")
                        End If
                    Else
                        FrmTree.logger.Info("CaricaListaVAmbienteServizi() - Errore connessione a DB")
                    End If
                    FrmTree.Sql.Chiudi()
                Else
                    FrmTree.logger.Info("CaricaListaVAmbienteServizi() - Errore apertura connessione DB")
                End If
            Else
                FrmTree.logger.Info("CaricaListaVAmbienteServizi() - Errore test connessione DB")
            End If
            FrmTree.logger.Info("CaricaListaVAmbienteServizi() - Finish")
        Catch ex As SqlClient.SqlException
            FrmTree.logger.Error("CaricaListaVAmbienteServizi() - Errore durante recupero dati dal db " & ex.Message)

        Catch ex As Exception


            FrmTree.logger.Error("CaricaListaVAmbienteServizi() Exception - " & ex.Message)

        End Try
    End Sub




    Public Sub CaricaVAmbienteServizio_Server()
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            FrmTree.logger.Info("CaricaListaVAmbienteServizio_Server() - inizio")
            'testa la connessione al db
            If FrmTree.Sql.TestConnessione() Then

                'apre la connessione
                If FrmTree.Sql.Apri() Then

                    If FrmTree.Sql.Connesso Then
                        ' se é connesso correttamente
                        'inizializza progressivo
                        i = 1
                        'inizializza variabili
                        strsql = ""
                        strSqlTOT = ""
                        strSqlDett = ""

                        ''prepara la query di estrazione 


                        strsql = SQL_FROM + "sphera_bper.dbo.V_ARK_AmbienteServizio_Server"


                        strSqlDett = SQL_SELECT + "*" & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql


                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = FrmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = FrmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            '     Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lNodoV_AMBSER_SRV.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()

                                lNodoV_AMBSER_SRV.Add(New ClassVAmbienteServizio_Server(rs1("SSRid"), rs1("SERDescri"), rs1("AMBDescri"), rs1("SRVName"), rs1("SRVDescri"), rs1("SSRaggior"), rs1("SSRuser")))

                            End While

                        Else
                            FrmTree.logger.Info("CaricaListaVAmbienteServizio_Server() - Stringa  non definita")
                        End If
                    Else
                        FrmTree.logger.Info("CaricaListaVAmbienteServizio_Server() - Errore connessione a DB")
                    End If
                    FrmTree.Sql.Chiudi()
                Else
                    FrmTree.logger.Info("CaricaListaVAmbienteServizio_Server() - Errore apertura connessione DB")
                End If
            Else
                FrmTree.logger.Info("CaricaListaVAmbienteServizio_Server() - Errore test connessione DB")
            End If
            FrmTree.logger.Info("CaricaListaVAmbienteServizio_Server() - Finish")
        Catch ex As SqlClient.SqlException
            FrmTree.logger.Error("CaricaListaVAmbienteServizio_Server() - Errore durante recupero dati dal db " & ex.Message)

        Catch ex As Exception


            FrmTree.logger.Error("CaricaListaVAmbienteServizio_Server() Exception - " & ex.Message)

        End Try
    End Sub

    Public Sub CaricaVServer_Caratteristiche()
        'definisce variabili 
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim strSqlDett As String
        Dim strSqlTOT As String
        '' Dim strsqlGroup As String
        Dim i As Integer


        Try
            FrmTree.logger.Info("CaricaVServer_Caratteristiche() - inizio")
            'testa la connessione al db
            If FrmTree.Sql.TestConnessione() Then

                'apre la connessione
                If FrmTree.Sql.Apri() Then

                    If FrmTree.Sql.Connesso Then
                        ' se é connesso correttamente
                        'inizializza progressivo
                        i = 1
                        'inizializza variabili
                        strsql = ""
                        strSqlTOT = ""
                        strSqlDett = ""

                        ''prepara la query di estrazione 


                        strsql = SQL_FROM + "sphera_bper.dbo.V_ARK_ServerCaratteristiche"


                        strSqlDett = SQL_SELECT + "*" & strsql
                        strSqlTOT = SQL_SELECT + "count(*) tot " & strsql


                        ''apre il recordset
                        If strsql <> "" Then
                            rs1 = FrmTree.Sql.RitornaValore(strSqlTOT)
                            rs1.Read()
                            'MDIParent1.ProgressBar1.Maximum = rs1("TOT")

                            rs1 = FrmTree.Sql.RitornaValore(strSqlDett) ' & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby)
                            '     Me.TextBox1.Text = strSqlDett & SQL_ORDER_BY & sColonnaOrd & " " & sOrderby
                            lNodoV_SRVCAR.Clear()
                            'per ogni dipendente crea un nodo legato anche all'idced
                            While rs1.Read()
                                '	[SRCid] [int] IDENTITY(1,1) NOT NULL,
                                '	[SRVid] [int] NULL,
                                '	[CARid] [int] NULL,
                                '	[SRCvalore] [nvarchar](50) NULL,
                                '	[SRCnota] [nvarchar](255) NULL,
                                '	[SRCaggior] [date] NULL,
                                '	[SRCuser] [int] NULL
                                lNodoV_SRVCAR.Add(New ClassVServerCaratteristiche(rs1("SRCid"), rs1("CARDescri"), rs1("SRVName"), rs1("SRCValore"), rs1("SRCNota"), rs1("SRCAggior"), rs1("SRCUser")))

                            End While

                        Else
                            FrmTree.logger.Info("CaricaVServer_Caratteristiche() - Stringa  non definita")
                        End If
                    Else
                        FrmTree.logger.Info("CaricaVServer_Caratteristiche() - Errore connessione a DB")
                    End If
                    FrmTree.Sql.Chiudi()
                Else
                    FrmTree.logger.Info("CaricaVServer_Caratteristiche() - Errore apertura connessione DB")
                End If
            Else
                FrmTree.logger.Info("CaricaVServer_Caratteristiche() - Errore test connessione DB")
            End If
            FrmTree.logger.Info("CaricaVServer_Caratteristiche() - Finish")
        Catch ex As SqlClient.SqlException
            FrmTree.logger.Error("CaricaVServer_Caratteristiche() - Errore durante recupero dati dal db " & ex.Message)

        Catch ex As Exception


            FrmTree.logger.Error("CaricaVServer_Caratteristiche() Exception - " & ex.Message)

        End Try
    End Sub


End Module