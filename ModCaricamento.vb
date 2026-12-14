Imports System.Configuration
Imports System.Dynamic
Imports System.IO
Imports System.Reflection.Emit
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Xml
Imports log4net.Repository.Hierarchy
Imports Microsoft.Office.Interop.Excel




''' <summary>
''' modulo dedicato al caricamento dei dati da file XML e alla costruzione delle liste di nodi per la visualizzazione nell'albero e 
''' nelle altre form. Contiene funzioni per definire i file XML, caricare i documenti XML, popolare i dizionari e le liste di nodi, 
''' e gestire la visualizzazione dei dati nelle treeview.
''' </summary>
Module ModCaricamento

    Public dictFigli As Dictionary(Of String, List(Of ClassNodoAlberoProcessi))

    Public lNodoUnitaOperativa As New List(Of ClassNodoUnitaOperativa)

    Public lNodoDipendente As New List(Of ClassNodoDipendente)


    Public lNodoTeams As New List(Of ClassNodoTeam)
    Public lNodoAlbProc As New List(Of ClassNodoAlberoProcessi)



    Public strtempocaricamentoXML As String
    Public precnode As TreeNode


    Public fileDIP As ClassFileXML
    Public fileINC As ClassFileXML
    Public fileATTRUO As ClassFileXML
    Public fileALBPROC As ClassFileXML

    Public fileUO As ClassFileXML

    ' Crea i dizionari

    Public UnitaOrganizzativaDict As New Dictionary(Of String, List(Of XmlNode))()
    Public DipendenteDict As New Dictionary(Of String, List(Of XmlNode))()
    Public incarichiDict As New Dictionary(Of String, List(Of XmlNode))()
    Public AttrStrutturaBancaDict As New Dictionary(Of String, List(Of XmlNode))()
    Public AlberoProcessiDict As New Dictionary(Of String, List(Of XmlNode))()


    ''' <summary>
    ''' Definisce i file XML da utilizzare per il caricamento dei dati, recuperando le informazioni dai parametri di configurazione. Crea gli oggetti ClassFileXML per ciascun tipo di file (Dipendenti, Incarichi Dipendenti, Attributi Unità Organizzative, Unità Organizzative) e registra le informazioni nel log.
    ''' </summary>
    Private Sub DefinisciFileXML()
        Try

            ' Recupera i percorsi locali e remoti dei file XML dai parametri di configurazione
            Dim strPathLocale As String = ConfigurationManager.AppSettings("tempFolder")
            Dim strPathRemoto As String = ConfigurationManager.AppSettings("remoteFolder")


            '   crea gli oggetti ClassFileXML per ciascun tipo di file XML, utilizzando i percorsi locali e remoti e le informazioni dai parametri di configurazione

            fileDIP = New ClassFileXML("Dipendenti", strPathLocale, strPathRemoto, ConfigurationManager.AppSettings("FilePathDIP"), "Errore durante il caricamento Dipendenti." &
        vbCrLf &
        "Non sarà possibile ricercare e visualizzare i dipendenti.")
            fileINC = New ClassFileXML("Incarichi Dipendenti", strPathLocale, strPathRemoto, ConfigurationManager.AppSettings("FilePathINC"), "Errore durante il caricamento Incarichi." &
        vbCrLf &
        "Non sarà possibile ricercare e visualizzare correttamente i dipendenti.")
            fileATTRUO = New ClassFileXML("Attributi Unita Organizzative", strPathLocale, strPathRemoto, ConfigurationManager.AppSettings("FilePathATTRUO"), "Errore durante il caricamento degli attributi UO." &
        vbCrLf &
        "Non sarà possibile visualizzare correttamente i team.")
            fileUO = New ClassFileXML("Unita Organizzative", strPathLocale, strPathRemoto, ConfigurationManager.AppSettings("FilePathUO"), "Errore durante il caricamento delle Unità Organizzative.")
            fileALBPROC = New ClassFileXML("Albero Processi", strPathLocale, strPathRemoto, ConfigurationManager.AppSettings("FilePathALBPROC"), "Errore durante il caricamento dell'albero processi.")




            FrmTree.logger.Info("CheckFilesXML() " & fileDIP.Descrizione & " : " & fileDIP.FileName)
            FrmTree.logger.Info("CheckFilesXML() " & fileINC.Descrizione & " : " & fileINC.FileName)
            FrmTree.logger.Info("CheckFilesXML() " & fileATTRUO.Descrizione & " : " & fileATTRUO.FileName)
            FrmTree.logger.Info("CheckFilesXML() " & fileUO.Descrizione & " : " & fileUO.FileName)
            FrmTree.logger.Info("CheckFilesXML() " & fileALBPROC.Descrizione & " : " & fileALBPROC.FileName)
        Catch ex As Exception
            MsgBox("DefinisciFileXML() - Errore durante l'identificazione dei file XML: " & ex.Message, MsgBoxStyle.Critical)
            FrmTree.logger.Error("DefinisciFileXML() - Errore durante l'identificazione 'dei file XML: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' recupera i dati su XML e carica le relative liste 
    ''' </summary>
    ''' <param name="ForceXML"></param>
    Public Sub LoadingDati(ByVal ForceXML As Boolean)


        Dim DataInizioCaricaXML As DateTime
        Dim DataFineCaricaXML As DateTime
        Try
            '   Carica le immagini per l'albero
            '   Call CaricaImmagini()

            MDIParent1.LogMemoria("Avvio LoadingDati")

            'setta la progressbar
            MDIParent1.ProgressBar1.ForeColor = Color.Aqua
            MDIParent1.Refresh()




            '   Definisce i file XML da utilizzare per il caricamento dei dati
            Call DefinisciFileXML()

            '   se il parametro forcexml è True significa che è stato lanciato per forzare il caricamento dei dati da Oracle e copia i file XML in locale e in remoto
            If ForceXML Then
                Call AvviaOracleToXML()
                Call CopiaXMLLocale(False)
                Call CopiaXMLRemoto(True)
            Else
                '   altrimenti è un caricamento standard quindi, verifica la validità dei file XML remoti 
                If CheckFilesXMLRemoti() Then
                    '   se i file XML remoti sono validi, verifica se sono stati modificati nella data odierna 
                    If fileDIP.LastWriteTime.Date = Now.Date Then
                        ' se i dati presenti in remoto sono più "freschi" di quelli locali
                        If fileDIP.LastWriteTime > fileDIP.FileLocalLastWriteTime Then
                            ' copia i file XML in locale sovrascrivendo quelli esistenti
                            Call CopiaXMLLocale(True)
                        Else
                            '   altrimenti, se i file XML remoti non sono più "freschi" di quelli locali, carica i dati dai file XML locali
                            Call CopiaXMLLocale(False)
                        End If
                    Else
                        ' altrimenti, se i file XML remoti non sono validi, verifica se è possibile scaricare i dati da Oracle e copia i file XML in locale e in remoto
                        If MDIParent1.gOracleDWHPWD <> "" Then
                            If OracleToXML.TestaConnection Then
                                Call AvviaOracleToXML()
                                Call CopiaXMLLocale(False)
                                Call CopiaXMLRemoto(True)


                            Else
                                'non posso copiare i file dal remoto e non posso scaricare i file da oracle quindi carico i file xml locali
                                Call CopiaXMLLocale(False)

                            End If
                        End If

                    End If
                Else
                    If OracleToXML.TestaConnection Then
                        Call AvviaOracleToXML()
                        Call CopiaXMLLocale(False)
                        Call CopiaXMLRemoto(True)



                    Else
                        Call CopiaXMLLocale(False)
                        'non posso copiare i file dal remoto e non posso scaricare i file da oracle quindi carico i file xml locali
                    End If
                End If
            End If




            DataInizioCaricaXML = Now
            Call CaricaDocDaXML()

            Call CaricaDizionarioUnitaOperativaDaDocXML()
            Call CaricaDizionarioDipendentiDaDocXML()
            Call CaricaDizionarioAlberoProcessiDaDocXML()

            Call ProcessaDizionari()



            DataFineCaricaXML = Now

            strtempocaricamentoXML = DateDiff(DateInterval.Second, DataInizioCaricaXML, DataFineCaricaXML)
            'richiama la costruzione degli indici per i processi in modo da velocizzare caricamenti successivi
            Call CostruisciIndiceProcessi()

            MDIParent1.LogMemoria("Fine LoadingDati")


        Catch ex As Exception
            FrmTree.logger.Error("LoadingDati()  ", ex)
            MsgBox("LoadingDati() - " & ex.Message)
        Finally
            FrmTree.logger.Info("LoadingDati() - Finish")
        End Try

    End Sub

    ''' <summary>
    ''' costruisci indice dei processi per successivi accessi più veloci
    ''' </summary>
    Private Sub CostruisciIndiceProcessi()

        dictFigli = lNodoAlbProc _
        .GroupBy(Function(x) x.Istituto_Cd & "|" & x.Id_Padre_Albero_Proc_Cd) _
        .ToDictionary(
            Function(g) g.Key,
            Function(g) g.ToList())

    End Sub



    ''' <summary>
    ''' recupera il nome del team dalla descrizione dei team nella stringa recuperata da attributi uog
    ''' </summary>
    ''' <param name="DescriTeamdaUO">elenco con codice/descrteam provenienti da uog</param>
    ''' <param name="team">il codice del team dell'utente</param>
    ''' <returns>la descrizione del team relativo al codice passato</returns>
    Public Function GetTeamValue(DescriTeamdaUO As String, team As String) As String
        'splitta le diverse descrizioni
        Dim teams As String() = DescriTeamdaUO.Split("|"c)
        'per ogni descriz
        For Each t As String In teams
            'splitta ogni coppia in codice e descrizione
            Dim parts As String() = t.Split("="c)
            'se la parte codice é uguale a quella del team preso lato utente
            If parts(0) = team Then
                'ritorna la parte descri
                Return parts(1)
            End If
        Next
        Return String.Empty
    End Function
    ''' <summary>
    ''' carica i dati sugli alberi e li mostra nella form con le treeview
    ''' </summary>
    Public Sub CaricaAlberi()
        Try

            Dim cnode As TreeNode
            MDIParent1.LogMemoria("Avvio CaricaAlberi")
            'setta la progressbar e fissa il primo nodo dell'albero come radice

            MDIParent1.LogMemoria("Prima Clear TreeView")

            FrmTree.treeOrg.Nodes.Clear()

            MDIParent1.LogMemoria("Dopo Clear TreeView")

            FrmTree.Inizializza_ProgressBar(0, lNodoUnitaOperativa.Count, "Carica albero UnitaOrganizzativa", Color.DarkBlue)

            ' avvia il caricamento dei nodi dell'albero a partire dalla radice 
            FrmTree.logger.Info("ModCaricamento.CaricaAlberi() - Inizio Caricamento Albero UO")

            'aggiunge il nodo radice dell'albero con chiave 0 e testo "Gruppo"
            FrmTree.treeOrg.Nodes.Add(CStr(0), "Gruppo", 1, 1)
            cnode = FrmTree.treeOrg.Nodes(0)
            Call FrmTree.LoadNode(cnode, 0, 0)

            FrmTree.ComboBoxProfiliGlobali.Visible = False
            FrmTree.Label4.Visible = False
            FrmTree.searchTeams.Enabled = True
            MDIParent1.LogMemoria("Fine Carica TreeUOP")

            '---------------------------------------------

            MDIParent1.LogMemoria("Inizia Carica Albero Processi")
            FrmTree.Inizializza_ProgressBar(0, lNodoAlbProc.Count, "Carica albero processi", Color.DarkMagenta)

            MDIParent1.LogMemoria("Prima Clear TreePProc")
            'FrmTree.TreeView1.BeginUpdate()
            FrmTree.TreeProcess.Nodes.Clear()
            'FrmTree.TreeView1.EndUpdate()
            MDIParent1.LogMemoria("Dopo Clear TreePProc")

            Dim istituti = lNodoAlbProc.Select(Function(x) x.Istituto_Cd).Distinct()
            FrmTree.logger.Info("ModCaricamento.CaricaAlberi() - Inizio Caricamento Albero Processi")
            'per ogni istituto presente nella lista dei nodi dell'albero processi,
            'crea un nodo principale nell'albero della treeview e carica i processi relativi a quell'istituto
            For Each istituto In istituti
                Debug.Print("Caricamento nodo Istituto: " & istituto)
                FrmTree.logger.Info("ModCaricamento.CaricaAlberi() - Caricamento nodo Istituto: " & istituto)

                Dim nodoIstituto As TreeNode = FrmTree.TreeProcess.Nodes.Add(istituto & "_0", "Istituto " & istituto)

                FrmTree.LoadNodeProcessi(nodoIstituto, "", istituto, 0)

            Next

            'caricati i dati sugli alberi mostra la form con le treeview
            FrmTree.Show()
            FrmTree.treeOrg.Refresh()
            FrmTree.TreeProcess.Refresh()
            FrmTree.logger.Info("ModCaricamento.CaricaAlberi() - Fine caricamento treeview")
            MDIParent1.LogMemoria("Fine Carica Albero Processi")
            MDIParent1.LogMemoria("Fine CaricaAlberi")
        Catch ex As Exception
            FrmTree.logger.Error("ModCaricamento.CaricaAlberi() - Errore durante il caricamento della treeview: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Verifica esistenza singolo nodo e ne restituisce il valore o una stringa vuota in caso di null
    ''' </summary>
    ''' <param name="xmlNode">Nodo da verificare</param>
    ''' <param name="xpath">path del nodo da verificare</param>
    ''' <returns></returns>
    Public Function GetNodeInnerText(xmlNode As XmlNode, xpath As String) As String
        Dim node As XmlNode = xmlNode.SelectSingleNode(xpath)
        If node IsNot Nothing Then
            Return node.InnerText
        End If
        Return String.Empty
    End Function
    ''' <summary>
    ''' popola la lista dei teams presenti sul dictionary attributi struttura 
    ''' </summary>
    Private Sub ProcessTeam()
        Try

            FrmTree.logger.Info("ProcessTeam() Inizio Caricamento Lista Team su lista")
            ' per ogni attributo

            FrmTree.Inizializza_ProgressBar(0, AttrStrutturaBancaDict.Count, "Carica lista dei teams da attributi ", Color.LightGreen)

            FrmTree.Incrementa_progressbar("Carica lista dei teams " & " In corso")



            lNodoTeams = New List(Of ClassNodoTeam)

            For Each kvp As KeyValuePair(Of String, List(Of XmlNode)) In AttrStrutturaBancaDict
                For Each attrstrutturabanca As XmlNode In kvp.Value
                    Dim codice = GetNodeInnerText(attrstrutturabanca, "attributeId")
                    ' se si tratta di descrizione team
                    If codice = "DESCRIZIONE_TEAM" Then
                        'recupera il testo relativo
                        Dim DescriTeamdaUO = GetNodeInnerText(attrstrutturabanca, "valueText")
                        ' se è un testo valido
                        If Not String.IsNullOrEmpty(DescriTeamdaUO) Then
                            'splitta i diversi teams separati da |
                            Dim LTeamUO() As String = DescriTeamdaUO.Split("|"c)
                            'Debug.Print(DescriTeamdaUO)
                            'per ogni singolo team estratto
                            For Each SingleTeamUo In LTeamUO
                                'separa il codice dalla descrizione 
                                Dim values() As String = SingleTeamUo.Split("="c)
                                Dim CodiceTeam = values(0)
                                Dim DescrizioneTeam = values(1)
                                'Debug.Print(kvp.Key & " " & CodiceTeam & " " & DescrizioneTeam)
                                ' Verifica se il nodo esiste già nella lista
                                Dim esisteGia = lNodoTeams.Any(Function(a) a.CodiceTeam = CodiceTeam And a.DescrizioneTeam = DescrizioneTeam And a.OrganizationalUnitId = kvp.Key)
                                'Debug.Print("Verifica per" & kvp.Key & " " & CodiceTeam & " " & DescrizioneTeam)
                                If Not esisteGia Then
                                    'estrae la descrizione della uop dalla lista relativa 
                                    Dim uop = lNodoUnitaOperativa.Find(Function(a) a.IDced = kvp.Key)
                                    'crea un nuovo nodo di team 
                                    Dim nuovoNodo As New ClassNodoTeam(kvp.Key, kvp.Key, SingleTeamUo, uop.UOPdescri)

                                    'aggiungi il nodo creato alla lista dei teams
                                    lNodoTeams.Add(nuovoNodo)
                                    '    Debug.Print("Inserito" & kvp.Key & " " & CodiceTeam & " " & DescrizioneTeam)
                                Else
                                    FrmTree.logger.Info("TEAM già esistente in lista " & kvp.Key & " " & CodiceTeam & " " & DescrizioneTeam)
                                End If
                            Next

                        End If
                    End If
                Next
                FrmTree.Incrementa_progressbar("Carica lista dei teams " & " In corso")
            Next
            FrmTree.logger.Info("ProcessTeam() Fine Caricamento Lista Team su lista")
        Catch ex As Exception
            FrmTree.logger.Error("ProcessTeam() Errore " & ex.Message)

        End Try

    End Sub


    ''' <summary>
    ''' Popola dizionario di nodi da un xml
    ''' </summary>
    ''' <param name="doc"></param>
    ''' <param name="dict"></param>
    ''' <param name="key1"></param>
    ''' <param name="key2"></param>

    Private Sub PopulateDictionary(
    doc As XmlDocument,
    dict As Dictionary(Of String, List(Of XmlNode)),
    key1 As String,
    Optional key2 As String = Nothing)

        Try

            FrmTree.logger.Info("PopulateDictionary() - Inizio " &
                    doc.DocumentElement.Name)

            Dim counter As Integer = 0
            'per ogni nodo figlio del documento XML
            For Each node As XmlNode In doc.DocumentElement.ChildNodes

                counter += 1

                ' aggiorna UI ogni 100 record
                If (counter Mod 100) = 0 Then
                    FrmTree.Incrementa_progressbar()
                End If

                Dim value1 As String = String.Empty
                Dim value2 As String = String.Empty

                ' invece di XPath cerca direttamente tra i figli
                For Each child As XmlNode In node.ChildNodes

                    If child.Name.ToUpper = key1.ToUpper Then

                        value1 = child.InnerText

                        If key2 Is Nothing Then Exit For

                    ElseIf key2 IsNot Nothing AndAlso child.Name.ToUpper = key2.ToUpper Then

                        value2 = child.InnerText

                    End If

                Next

                If String.IsNullOrEmpty(value1) Then
                    Continue For
                End If

                Dim key As String = value1

                If key2 IsNot Nothing Then
                    key &= "_" & value2
                End If

                Dim nodeList As List(Of XmlNode) = Nothing

                If Not dict.TryGetValue(key, nodeList) Then

                    nodeList = New List(Of XmlNode)
                    dict.Add(key, nodeList)

                End If

                nodeList.Add(node)

            Next

            FrmTree.Incrementa_progressbar()

            FrmTree.logger.Info("PopulateDictionary() - Fine " &
                    doc.DocumentElement.Name)

        Catch ex As Exception

            FrmTree.logger.Error("PopulateDictionary() - " & ex.ToString())
            MsgBox(ex.Message)

        End Try

    End Sub
    ''' <summary>
    ''' Carica un documento XML in memoria e aggiorna le proprietà dell'oggetto ClassFileXML corrispondente, 
    ''' come il tempo di caricamento e il numero di record presenti nel documento. 
    ''' In caso di errore, visualizza un messaggio di errore.
    ''' </summary>
    ''' <param name="fileXml"></param>
    Private Sub CaricaDocumentoXml(
    ByVal fileXml As ClassFileXML)

        Dim tIniz As DateTime = Now

        Try
            ' Carica il documento XML dal file specificato nell'oggetto ClassFileXML
            fileXml.Documento.Load(fileXml.FileName)
            ' Aggiorna il tempo di caricamento del documento XML
            fileXml.TempoLoad = DateDiff(DateInterval.Second, tIniz, Now)

            'aggiorna il numero di record presenti nel documento XML, se l'elemento radice del documento non è nullo
            If fileXml.Documento.DocumentElement IsNot Nothing Then
                fileXml.Nrecord = fileXml.Documento.DocumentElement.ChildNodes.Count
            End If

        Catch ex As Exception

            MsgBox(
            fileXml.MessaggioErrore,
            vbCritical)

        End Try

    End Sub


    ''' <summary>
    ''' Carica i file XML dei dipendenti, incarichi, unita organizzative e attributi struttura banca in memoria
    ''' </summary>
    Private Sub CaricaDocDaXML()
        Try


            FrmTree.logger.Info("CaricaDocDaXML() - inizio")

            Dim listaFile As New List(Of ClassFileXML) From {
            fileDIP,
            fileINC,
            fileALBPROC,
            fileUO,
            fileATTRUO
        }

            FrmTree.Inizializza_ProgressBar(0, listaFile.Count, "Caricamento file XML", Color.DarkGreen)

            'per ogni file XML nella lista, carica il documento XML in memoria
            For Each f As ClassFileXML In listaFile
                CaricaDocumentoXml(f)
            Next

            FrmTree.logger.Info(
            "CaricaDocDaXML() - fine")

        Catch ex As Exception
            FrmTree.logger.Error("CaricaDocDaXML() Errore " & ex.Message)
        End Try
    End Sub


    ''' <summary>
    ''' prepara i vari oggetti per compilare la lista dei dipendenti
    ''' </summary>
    Private Sub CaricaDizionarioDipendentiDaDocXML()

        Try

            DipendenteDict.Clear()

            incarichiDict.Clear()
            ' Azzera la lista
            lNodoDipendente.Clear()

            FrmTree.logger.Info("CaricaDizionarioDipendentiDaDocXML() - Termine caricamento xml sui relativi xmldocument. Avvio caricamento su Dizionari")

            ' Popola i dizionari


            '------ dipendenti

            If fileDIP.Documento IsNot Nothing AndAlso
           fileDIP.Documento.DocumentElement IsNot Nothing Then

                FrmTree.logger.Info("CaricaDizionarioDipendentiDaDocXML() - Popola Dizionario Dipendenti da xmldoc")
                FrmTree.Inizializza_ProgressBar(0, fileDIP.Documento.DocumentElement.ChildNodes.Count, "Popola Dizionario Dipendenti da XMLDoc", Color.DarkOrange)
                PopulateDictionary(fileDIP.Documento, DipendenteDict, "c_matricola", "c_id_Unita_Organizzativa")
            Else
                FrmTree.logger.Info("CaricaDizionarioDipendentiDaDocXML() - Errore su Popola Dizionario Dipendenti da xmldoc file vuoto o nullo")
            End If


            '------ incarichi

            If fileINC.Documento IsNot Nothing AndAlso
           fileINC.Documento.DocumentElement IsNot Nothing Then
                FrmTree.logger.Info("CaricaDizionarioDipendentiDaDocXML() - Popola Dizionario Incarichi da xmldoc")
                FrmTree.Inizializza_ProgressBar(0, fileINC.Documento.DocumentElement.ChildNodes.Count, "Popola Dizionario Incarichi da XMLDoc", Color.DarkOrange)
                PopulateDictionary(fileINC.Documento, incarichiDict, "matricola", "idUnitaOrganizzativa")
            Else
                FrmTree.logger.Info("CaricaDizionarioDipendentiDaDocXML() - Errore su Popola Dizionario Incarichi da xmldoc file vuoto o nullo")
            End If






            FrmTree.logger.Info("CaricaDizionarioDipendentiDaDocXML() - termine caricamento dei dipendenti sulla lista lnodo")
        Catch ex As Exception
            FrmTree.logger.Error("CaricaDizionarioDipendentiDaDocXML() - " & ex.Message)
            MsgBox("CaricaDizionarioDipendentiDaDocXML() - " & ex.Message)


        End Try
    End Sub




    ''' <summary>
    ''' prepara i vari oggetti per compilare la lista albero processi
    ''' </summary>
    Private Sub CaricaDizionarioAlberoProcessiDaDocXML()

        Try

            'alb
            ' Azzera la lista
            'lNodoAlbProc.Clear()
            AlberoProcessiDict.Clear()

            FrmTree.logger.Info("CaricaDizionarioAlberoProcessiDaDocXML() - Termine caricamento xml sui relativi xmldocument. Avvio caricamento su Dizionari")

            ' Popola i dizionari


            '------  Albero Processi


            If fileALBPROC.Documento IsNot Nothing AndAlso
           fileALBPROC.Documento.DocumentElement IsNot Nothing Then

                FrmTree.logger.Info("CaricaDizionarioAlberoProcessiDaDocXML() - Popola Dizionario Albero Processi da xmldoc")
                FrmTree.Inizializza_ProgressBar(0, fileALBPROC.Documento.DocumentElement.ChildNodes.Count, "Popola Dizionario Albero Processi da XMLDoc", Color.DarkOrange)
                PopulateDictionary(fileALBPROC.Documento, AlberoProcessiDict, "Id_Albero_Processi_Cd", "Istituto_Cd")
            Else
                FrmTree.logger.Info("CaricaDizionarioAlberoProcessiDaDocXML() - Errore su Popola Dizionario  Albero Processi da xmldoc file vuoto o nullo")
            End If









            FrmTree.logger.Info("CaricaDizionarioAlberoProcessiDaDocXML() - termine caricamento albero processo sulla lista lnodo")
        Catch ex As Exception
            FrmTree.logger.Error("CaricaDizionarioAlberoProcessiDaDocXML() - " & ex.Message)
            MsgBox("CaricaDizionarioAlberoProcessiDaDocXML() - " & ex.Message)


        End Try
    End Sub


    ''' <summary>
    ''' carica il file xml delle uog su docxml e poi su dizionario e infine su lista
    ''' </summary>
    Private Sub CaricaDizionarioUnitaOperativaDaDocXML()
        Try


            ' ============================================================
            ' UNITÀ ORGANIZZATIVE
            ' ============================================================

            FrmTree.logger.Info("CaricaDizionarioUnitaOperativaDaDocXML() - inizio")
            FrmTree.logger.Info("CaricaDizionarioUnitaOperativaDaDocXML() - svuota dizionari")

            UnitaOrganizzativaDict.Clear()
            AttrStrutturaBancaDict.Clear()



            ' Popola dizionari delle unita organizzative
            FrmTree.Inizializza_ProgressBar(0, fileUO.Documento.DocumentElement.ChildNodes.Count, "Popola Dizionario delle UnitaOrganizzativa dall'XML", Color.DarkOrange)
            FrmTree.logger.Info("CaricaDizionarioUnitaOperativaDaDocXML() - Caricato  xmldocument su dizionario " & Now)
            PopulateDictionary(fileUO.Documento, UnitaOrganizzativaDict, "c_id")


            'popola dizionario degli attributi della struttura banca
            If Not (fileATTRUO.Documento.DocumentElement Is Nothing) Then
                FrmTree.logger.Info("CaricaDizionarioUnitaOperativaDaDocXML() - Popola Dizionario Attributi da xmldoc")
                FrmTree.Inizializza_ProgressBar(0, fileATTRUO.Documento.DocumentElement.ChildNodes.Count, "Popola Dizionario Attributi UO da XMLDoc", Color.DarkOrange)
                PopulateDictionary(fileATTRUO.Documento, AttrStrutturaBancaDict, "organizationalUnitId")
            Else
                FrmTree.logger.Info("CaricaDizionarioUnitaOperativaDaDocXML() - Errore su Popola Dizionario Attributi da xmldoc file vuoto o nullo")
            End If
            '----------------------
            FrmTree.logger.Info("CaricaDizionarioUnitaOperativaDaDocXML() - fine Caricato  xmldocument su dizionario " & Now)





            FrmTree.logger.Info("CaricaDizionarioUnitaOperativaDaDocXML() - termine caricamento delle unità operative sulla lista lnodo")






        Catch ex As Exception
            FrmTree.logger.Error("CaricaDizionarioUnitaOperativaDaDocXML() - " & ex.Message)
            MsgBox("CaricaDizionarioUnitaOperativaDaDocXML() - " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Carica i diversi dizionari e popola le liste dei nodi delle relative liste
    ''' </summary>
    Private Sub ProcessaDizionari()
        'processa i dizionari e popola la lista dei nodi dei dipendenti
        FrmTree.logger.Info("processaDizionari() - Popola Lista Dipendenti  dai dizionari")
        FrmTree.Inizializza_ProgressBar(0, DipendenteDict.Count, "Popola Lista Dipendenti dai dizionari caricati", Color.DarkOrange)
        lNodoDipendente.Clear()
        Call ProcessDipendenti(DipendenteDict, incarichiDict, AttrStrutturaBancaDict)


        'processa i dizionari e popola la lista dei nodi delle uop
        FrmTree.Inizializza_ProgressBar(0, UnitaOrganizzativaDict.Values.Sum(Function(x) x.Count), "Popola Lista delle UnitaOrganizzativa da Dizionari di UO e ATTR")
        ' Azzera la lista
        lNodoUnitaOperativa.Clear()
        Call ProcessUnitaOrganizzative(UnitaOrganizzativaDict, AttrStrutturaBancaDict)


        FrmTree.Inizializza_ProgressBar(0, AlberoProcessiDict.Values.Sum(Function(x) x.Count), "Popola Lista Albero Processi")
        lNodoAlbProc.Clear()
        Call ProcessAlberoProcessi(AlberoProcessiDict)

        FrmTree.Inizializza_ProgressBar(0, AttrStrutturaBancaDict.Values.Sum(Function(x) x.Count), "Popola Lista Team")

        lNodoTeams.Clear()

        Call ProcessTeam()


        'MDIParent1.LogMemoria("Prima Clear Dizionari")
        'UnitaOrganizzativaDict.Clear()
        'DipendenteDict.Clear()
        'incarichiDict.Clear()
        'AttrStrutturaBancaDict.Clear()
        'AlberoProcessiDict.Clear()

        'MDIParent1.LogMemoria("DOPO Clear Dizionari")

        'UnitaOrganizzativaDict = New Dictionary(Of String, List(Of XmlNode))()
        'DipendenteDict = New Dictionary(Of String, List(Of XmlNode))()
        'incarichiDict = New Dictionary(Of String, List(Of XmlNode))()
        'AttrStrutturaBancaDict = New Dictionary(Of String, List(Of XmlNode))()
        'AlberoProcessiDict = New Dictionary(Of String, List(Of XmlNode))()

    End Sub

    ''' <summary>
    ''' processa il dizionario dell'albero dei processi e popola la lista dei nodi dell'albero dei processi
    ''' </summary>
    ''' <param name="AlberoProcessiDict"></param>
    Private Sub ProcessAlberoProcessi(AlberoProcessiDict As Dictionary(Of String, List(Of XmlNode)))

        Try

            FrmTree.logger.Info("ProcessAlberoProcessi() - Inizio")

            Dim recordCount As Integer = 0

            ' Capacità iniziale per ridurre le riallocazioni
            Dim totaleNodi As Integer =
            AlberoProcessiDict.Values.Sum(Function(x) x.Count)

            lNodoAlbProc = New List(Of ClassNodoAlberoProcessi)(totaleNodi)

            For Each listaNodi As List(Of XmlNode) In AlberoProcessiDict.Values

                For Each xmlNode As XmlNode In listaNodi

                    recordCount += 1

                    ' Aggiorna la progress bar ogni 200 record
                    If recordCount Mod 200 = 0 Then
                        FrmTree.Incrementa_progressbar()
                    End If

                    ' Legge tutti i figli una sola volta
                    Dim valori As New Dictionary(Of String, String)(
                    StringComparer.OrdinalIgnoreCase)

                    For Each child As XmlNode In xmlNode.ChildNodes
                        valori(child.Name) = child.InnerText
                    Next

                    '-------------------------------------------------------------------
                    Dim AmbitoCd As String = ""
                    valori.TryGetValue("Ambito_Cd", AmbitoCd)

                    Dim AmmContabileFl As String = ""
                    valori.TryGetValue("Amm_Contabile_Fl", AmmContabileFl)

                    Dim AreaDs As String = ""
                    valori.TryGetValue("Area_Ds", AreaDs)

                    Dim FaseDs As String = ""
                    valori.TryGetValue("Fase_Ds", FaseDs)

                    Dim FinalitaProcessoDl As String = ""
                    valori.TryGetValue("Finalita_Processo_Dl", FinalitaProcessoDl)

                    Dim IdAlberoProcessiCd As String = ""
                    valori.TryGetValue("Id_Albero_Processi_Cd", IdAlberoProcessiCd)

                    Dim IdAreaCd As String = ""
                    valori.TryGetValue("Id_Area_Cd", IdAreaCd)

                    Dim IdFaseCd As String = ""
                    valori.TryGetValue("Id_Fase_Cd", IdFaseCd)

                    Dim IdMacroprocessoCd As String = ""
                    valori.TryGetValue("Id_Macroprocesso_Cd", IdMacroprocessoCd)

                    Dim IdMacroProcessOwnerCd As String = ""
                    valori.TryGetValue("Id_Macro_Process_Owner_Cd", IdMacroProcessOwnerCd)


                    Dim IdPadreAlberoProcCd As String = ""
                    valori.TryGetValue("Id_Padre_Albero_Proc_Cd", IdPadreAlberoProcCd)

                    Dim IdProcessExpertCd As String = ""
                    valori.TryGetValue("Id_Process_Expert_Cd", IdProcessExpertCd)

                    Dim IdProcessoCd As String = ""
                    valori.TryGetValue("Id_Processo_Cd", IdProcessoCd)

                    Dim IdProcessOwnerCd As String = ""
                    valori.TryGetValue("Id_Process_Owner_Cd", IdProcessOwnerCd)

                    Dim IdServiceTypeICd As String = ""
                    valori.TryGetValue("Id_Service_TypeICd", IdServiceTypeICd)

                    Dim IdSottoprocessoCd As String = ""
                    valori.TryGetValue("Id_Sottoprocesso_Cd ", IdSottoprocessoCd)

                    Dim InizioValiditaDt As String = ""
                    valori.TryGetValue("Inizio_Validita_Dt", InizioValiditaDt)

                    Dim IstitutoCd As String = ""
                    valori.TryGetValue("Istituto_Cd", IstitutoCd)

                    Dim MacroprocessoDs As String = ""
                    valori.TryGetValue("Macroprocesso_Ds", MacroprocessoDs)
                    Dim ProcessoDs As String = ""
                    valori.TryGetValue("Processo_Ds", ProcessoDs)

                    Dim Rilevanza23101Fl As String = ""
                    valori.TryGetValue("Rilevanza_231_01_Fl ", Rilevanza23101Fl)

                    Dim SottoprocessoDs As String = ""
                    valori.TryGetValue("Sottoprocesso_Ds", SottoprocessoDs)


                    '-------------------------------------------------------------------




                    lNodoAlbProc.Add(
                    New ClassNodoAlberoProcessi(
                    Ambito_Cd:=AmbitoCd,
                    Amm_Contabile_Fl:=AmmContabileFl,
                    Area_Ds:=AreaDs,
                    Fase_Ds:=FaseDs,
                    Finalita_Processo_Dl:=FinalitaProcessoDl,
                    Id_Albero_Processi_Cd:=IdAlberoProcessiCd,
                    Id_Area_Cd:=IdAreaCd,
                    Id_Fase_Cd:=IdFaseCd,
                    Id_Macroprocesso_Cd:=IdMacroprocessoCd,
                    Id_Macro_Process_Owner_Cd:=IdMacroProcessOwnerCd,
                    Id_Padre_Albero_Proc_Cd:=IdPadreAlberoProcCd,
                    Id_Process_Expert_Cd:=IdProcessExpertCd,
                    Id_Processo_Cd:=IdProcessoCd,
                    Id_Process_Owner_Cd:=IdProcessOwnerCd,
                    Id_Service_Type_I_Cd:=IdServiceTypeICd,
                    Id_Sottoprocesso_Cd:=IdSottoprocessoCd,
                    Inizio_Validita_Dt:=InizioValiditaDt,
                    Istituto_Cd:=IstitutoCd,
                    Macroprocesso_Ds:=MacroprocessoDs,
                    Processo_Ds:=ProcessoDs,
                    Rilevanza_231_01_Fl:=Rilevanza23101Fl,
                    Sottoprocesso_Ds:=SottoprocessoDs
                    )
                    )




                Next

            Next

            FrmTree.logger.Info(
            $"ProcessUnitaOrganizzative() - Fine. Elaborati {recordCount} record")

        Catch ex As Exception

            FrmTree.logger.Error("ProcessUnitaOrganizzative() - " & ex.ToString())
            MsgBox(ex.Message)

        End Try

    End Sub

    ''' <summary>
    '''  processa  le unitaorganizzative sul dizionario e carica i singoli nodi sulla lista
    ''' </summary>
    ''' <param name="UnitaOrganizzativaDict">dizionario delle uo</param>
    Private Sub ProcessUnitaOrganizzative(UnitaOrganizzativaDict As Dictionary(Of String, List(Of XmlNode)), AttrStrutturaBancaDict As Dictionary(Of String, List(Of XmlNode)))

        Try

            FrmTree.logger.Info("ProcessUnitaOrganizzative() - Inizio")

            Dim recordCount As Integer = 0

            ' Capacità iniziale per ridurre le riallocazioni
            Dim totaleNodi As Integer =
            UnitaOrganizzativaDict.Values.Sum(Function(x) x.Count)

            lNodoUnitaOperativa = New List(Of ClassNodoUnitaOperativa)(totaleNodi)

            For Each listaNodi As List(Of XmlNode) In UnitaOrganizzativaDict.Values

                For Each xmlNode As XmlNode In listaNodi

                    recordCount += 1

                    ' Aggiorna la progress bar ogni 200 record
                    If recordCount Mod 200 = 0 Then
                        FrmTree.Incrementa_progressbar()
                    End If

                    ' Legge tutti i figli una sola volta
                    Dim valori As New Dictionary(Of String, String)(
                    StringComparer.OrdinalIgnoreCase)

                    For Each child As XmlNode In xmlNode.ChildNodes
                        valori(child.Name) = child.InnerText
                    Next

                    Dim stato As String = ""

                    valori.TryGetValue("c_status", stato)

                    ' Salta le UO disattivate
                    If stato = "D" Then Continue For

                    Dim idCed As String = ""
                    valori.TryGetValue("c_id", idCed)

                    Dim idPadre As String = "0"
                    valori.TryGetValue("c_parent", idPadre)

                    Dim tmp As Integer

                    If Not Integer.TryParse(idPadre, tmp) Then
                        idPadre = "0"
                    End If

                    Dim descrizione As String = ""
                    valori.TryGetValue("s_description", descrizione)

                    Dim tipologia As String = ""
                    valori.TryGetValue("s_level_Name", tipologia)

                    Dim abi As String = ""
                    valori.TryGetValue("c_institute", abi)

                    ' =====================================
                    ' DESCRIZIONE TEAM
                    ' =====================================

                    Dim Ced As String = ""

                    Dim listaAttributi As List(Of XmlNode) = Nothing

                    If AttrStrutturaBancaDict.TryGetValue(idCed,
                                                      listaAttributi) Then

                        For Each attributo As XmlNode In listaAttributi

                            Dim attributeId As String = ""
                            Dim valueText As String = ""

                            For Each child As XmlNode In attributo.ChildNodes

                                Select Case child.Name

                                    Case "attributeId"
                                        attributeId = child.InnerText

                                    Case "valueText"
                                        valueText = child.InnerText

                                End Select

                            Next

                            If attributeId = "CONTR_ACC" Then

                                If Not String.IsNullOrEmpty(valueText) Then

                                    Ced = valueText.Substring(5, 5)
                                End If

                                Exit For

                            End If

                        Next

                    End If










                    lNodoUnitaOperativa.Add(
                    New ClassNodoUnitaOperativa(
                        idced:=idCed,
                        idPadre:=idPadre,
                        UOPdescri:=descrizione,
                        Tipologia:=tipologia,
                        ABI:=abi,
                        CED:=Ced
                    )
                )

                Next

            Next

            FrmTree.logger.Info(
            $"ProcessUnitaOrganizzative() - Fine. Elaborati {recordCount} record")

        Catch ex As Exception

            FrmTree.logger.Error("ProcessUnitaOrganizzative() - " & ex.ToString())
            MsgBox(ex.Message)

        End Try

    End Sub

    ''' <summary>
    ''' processa i dipendenti caricati sul dizionario e li carica sulla lista dei dipendenti
    ''' </summary>
    ''' <param name="DipendenteDict"></param>
    ''' <param name="incarichiDict"></param>
    ''' <param name="AttrStrutturaBancaDict"></param>
    Private Sub ProcessDipendenti(DipendenteDict As Dictionary(Of String, List(Of XmlNode)),
    incarichiDict As Dictionary(Of String, List(Of XmlNode)),
    AttrStrutturaBancaDict As Dictionary(Of String, List(Of XmlNode))
                                   )

        Try

            FrmTree.logger.Info("ProcessDipendenti() - Inizio")

            Dim recordCount As Integer = 0

            Dim totaleDipendenti As Integer =
            DipendenteDict.Values.Sum(Function(x) x.Count)

            lNodoDipendente = New List(Of ClassNodoDipendente)
            ''lNodoDipendente = New List(Of ClassNodoDipendente)(totaleDipendenti)

            For Each dipendenti As List(Of XmlNode) In DipendenteDict.Values

                For Each xmlNode As XmlNode In dipendenti

                    recordCount += 1

                    ' Aggiornamento UI ogni 100 record
                    If (recordCount Mod 100) = 0 Then
                        FrmTree.Incrementa_progressbar()
                    End If

                    ' =====================================
                    ' Carica tutti i valori una sola volta
                    ' =====================================

                    Dim valori As New Dictionary(Of String, String)(
                    StringComparer.OrdinalIgnoreCase)

                    For Each child As XmlNode In xmlNode.ChildNodes
                        valori(child.Name) = child.InnerText
                    Next

                    Dim stato As String = String.Empty

                    valori.TryGetValue("c_stato", stato)

                    Select Case stato
                        Case "X", "N", "S"
                            Continue For
                    End Select

                    Dim matricola As String = ""
                    valori.TryGetValue("c_matricola", matricola)

                    Dim unitaOrganizzativa As String = ""
                    valori.TryGetValue("c_id_Unita_Organizzativa", unitaOrganizzativa)

                    Dim orgCode As String = ""
                    valori.TryGetValue("c_abi_Di_Appartenenza", orgCode)

                    Dim cognome As String = ""
                    valori.TryGetValue("s_cognome", cognome)

                    Dim nome As String = ""
                    valori.TryGetValue("s_nome", nome)

                    Dim descrizione As String = cognome & " " & nome

                    Dim responsabile As String = ""
                    valori.TryGetValue("c_cod_Posizione", responsabile)

                    ' =====================================
                    ' DATI TEAM / VICARIATO
                    ' =====================================

                    Dim team As String = ""
                    Dim vicariato As String = ""
                    Dim posTeam As String = ""

                    Dim listaIncarichi As List(Of XmlNode) = Nothing

                    If incarichiDict.TryGetValue(matricola & "_" & unitaOrganizzativa, listaIncarichi) Then

                        For Each incarico As XmlNode In listaIncarichi

                            Dim codice As String = ""
                            Dim codValore As String = ""
                            Dim codPosizione As String = ""

                            For Each child As XmlNode In incarico.ChildNodes

                                Select Case child.Name

                                    Case "codice"
                                        codice = child.InnerText

                                    Case "codValore"
                                        codValore = child.InnerText

                                    Case "codPosizione"
                                        codPosizione = child.InnerText

                                End Select

                            Next

                            If codice = "TEAM" Then

                                team = codValore
                                posTeam = codPosizione

                            ElseIf codice = "VICARIATO" Then

                                vicariato = codValore

                            End If

                        Next

                    End If

                    ' =====================================
                    ' DESCRIZIONE TEAM
                    ' =====================================

                    Dim teamValue As String = ""

                    Dim listaAttributi As List(Of XmlNode) = Nothing

                    If AttrStrutturaBancaDict.TryGetValue(unitaOrganizzativa,
                                                      listaAttributi) Then

                        For Each attributo As XmlNode In listaAttributi

                            Dim attributeId As String = ""
                            Dim valueText As String = ""

                            For Each child As XmlNode In attributo.ChildNodes

                                Select Case child.Name

                                    Case "attributeId"
                                        attributeId = child.InnerText

                                    Case "valueText"
                                        valueText = child.InnerText

                                End Select

                            Next

                            If attributeId = "DESCRIZIONE_TEAM" Then

                                If Not String.IsNullOrEmpty(team) Then
                                    teamValue = GetTeamValue(valueText, team)
                                End If

                                Exit For

                            End If

                        Next

                    End If

                    'Descrizione UOP
                    Dim DescrUop As String = ""
                    Dim listaUOP As List(Of XmlNode) = Nothing
                    If UnitaOrganizzativaDict.TryGetValue(unitaOrganizzativa, listaUOP) AndAlso listaUOP.Count = 1 Then
                        DescrUop = GetNodeInnerText(listaUOP(0), "s_description")
                    End If


                    ' =====================================
                    ' AGGIUNGE RECORD
                    ' =====================================

                    lNodoDipendente.Add(
                    New ClassNodoDipendente(
                        Matricola:=matricola,
                        IDced:=unitaOrganizzativa,
                        Descrizione:=descrizione,
                        Resp:=responsabile,
                        OrgCode:=orgCode,
                        Vicariato:=vicariato,
                        DescrTeam:=teamValue,
                        PosTeam:=posTeam,
                        DescrUOP:=DescrUop
                    )
                )

                Next

            Next

            FrmTree.Incrementa_progressbar()

            FrmTree.logger.Info($"ProcessDipendenti() - Fine. Elaborati {recordCount} record")

        Catch ex As Exception

            FrmTree.logger.Error("ProcessDipendenti() - " & ex.ToString())
            MsgBox(ex.Message)

        End Try
    End Sub
    ''' <summary>
    ''' controlla presenza files xml
    ''' </summary>
    ''' <returns>OK se file xml esistenti</returns>
    Public Function CheckFilesXMLRemoti() As Boolean
        Try
            Dim bOK As Boolean = False
            FrmTree.logger.Info("inizio check files xml")


            ' Verifica l'esistenza dei file
            If fileDIP.FileExists AndAlso fileINC.FileExists AndAlso fileATTRUO.FileExists AndAlso fileUO.FileExists AndAlso fileALBPROC.FileExists Then


                ' Controlla che siano tutti file dello stesso giorno
                Dim sameDay As Boolean = (fileUO.LastWriteTime.Date = fileATTRUO.LastWriteTime.Date) AndAlso
                                     (fileUO.LastWriteTime.Date = fileDIP.LastWriteTime.Date) AndAlso
                                     (fileUO.LastWriteTime.Date = fileINC.LastWriteTime.Date) AndAlso
                                     (fileUO.LastWriteTime.Date = fileALBPROC.LastWriteTime.Date)

                Dim DimOK As Boolean = (fileUO.FileSize > 10) And (fileATTRUO.FileSize > 10) And (fileINC.FileSize > 10) And (fileDIP.FileSize > 10) And (fileALBPROC.FileSize > 10)



                If Not sameDay Then
                    MsgBox("I file XML d'origine non sono dello stesso giorno, verranno usati gli ultimi file corretti dei giorni passati ")
                    bOK = False
                Else
                    If Not DimOK Then
                        MsgBox("I file XML d'origine hanno una dimensione sospetta, verranno usati gli ultimi file corretti dei giorni passati ")
                        bOK = False
                    End If
                    bOK = True
                End If

            Else
                ' Segnala l'assenza dei file
                Dim strErrore As String = ""
                If Not fileDIP.FileExists Then
                    strErrore = strErrore & "Non è possibile trovare il file dei dipendenti: " & fileDIP.FileName & " verrà usata la copia disponibile in locale. "
                End If
                If Not fileINC.FileExists Then
                    strErrore = strErrore & "Non è possibile trovare il file degli incarichi: " & fileINC.FileName & " verrà usata la copia disponibile in locale. "
                End If
                If Not fileATTRUO.FileExists Then
                    strErrore = strErrore & "Non è possibile trovare il file degli attributi unitaorganizzative: " & fileATTRUO.FileName & " verrà usata la copia disponibile in locale. "
                End If
                If Not fileUO.FileExists Then
                    strErrore = strErrore & "Non è possibile trovare il file delle unitaorganizzative: " & fileUO.FileName & " verrà usata la copia disponibile in locale. "
                End If
                If Not fileALBPROC.FileExists Then
                    strErrore = strErrore & "Non è possibile trovare il file dei dipendenti: " & fileALBPROC.FileName & " verrà usata la copia disponibile in locale. "
                End If
                MsgBox(strErrore)
            End If
            FrmTree.logger.Info("fine check files xml")
            Return bOK
        Catch ex As Exception
            MsgBox("CheckFilesXML() : " & ex.Message)
            FrmTree.logger.Error("CheckFilesXML() : " & ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' copia dei file XML dalla sorgente in locale su cartella remota
    ''' </summary>
    ''' <param name="CopiaInRemoto"></param>
    Private Sub CopiaXMLRemoto(ByVal CopiaInRemoto As Boolean)
        Try
            FrmTree.logger.Info("inizio verifica e copia file xml in remoto")
            'per ogni struttura xml
            Dim a As String = "eee"
            For Each FileX In New List(Of ClassFileXML) From {fileDIP, fileINC, fileATTRUO, fileUO, fileALBPROC}
                'se true significa che i dati in cartella sorgente sono corretti (per alcune casistiche c'é da fare ulteriore verifica)
                If CopiaInRemoto Then
                    'se true sovrascrivo file in remoto
                    File.Copy(FileX.PercorsoCompletoLocalFilename, FileX.PercorsoCompletoRemoteFileName, True)
                    FrmTree.logger.Info(FileX.Descrizione & "File copiato in remoto:  " & FileX.PercorsoCompletoRemoteFileName)
                End If
            Next
            FrmTree.logger.Info("fine verifica e copia file xml in remoto")
        Catch ex As Exception
            MsgBox("CopiaXMLRemoto() : " & ex.Message)
            FrmTree.logger.Error("CopiaXMLRemoto() : " & ex.Message)
        End Try
    End Sub


    ''' <summary>
    ''' Copia dei file XML dalla sorgente in locale su cartella definita
    ''' </summary>
    ''' <param name="CopiaInLocale"></param>
    Private Sub CopiaXMLLocale(ByVal CopiaInLocale As Boolean)

        Dim temppath As String
        FrmTree.logger.Info("inizio verifica e copia file xml in locale")
        Try



            '  Crea percorso locale su cui verranno copiati i file xml
            Dim tempFolder As String = ConfigurationManager.AppSettings("tempFolder")
            If Not Directory.Exists(tempFolder) Then
                Directory.CreateDirectory(tempFolder)
            End If
            MDIParent1.ProgressBar1.Value = 0
            MDIParent1.ProgressBar1.Minimum = 0
            MDIParent1.ProgressBar1.Maximum = 4


            'per ogni struttura xml
            For Each FileX In New List(Of ClassFileXML) From {fileDIP, fileINC, fileATTRUO, fileUO, fileALBPROC}
                temppath = Path.Combine(tempFolder, Path.GetFileName(FileX.FileName))
                ' Copia il file XML nella cartella locale


                'se true significa che i dati in cartella sorgente sono corretti (per alcune casistiche c'é da fare ulteriore verifica)
                If CopiaInLocale Then
                    FrmTree.Incrementa_progressbar("Copia file in " & temppath)
                    'se true sovrascrivo file in locale
                    File.Copy(FileX.PercorsoCompletoRemoteFileName, FileX.PercorsoCompletoLocalFilename, True)

                    FrmTree.logger.Info(FileX.Descrizione & "File copiato in locale:  " & temppath)
                End If
                'altrimenti mantengo comunque i file in locale e faccio riferimento alle sue informazioni
                FileX.AggiornaPercorso(FileX.PercorsoCompletoLocalFilename)

            Next

            FrmTree.logger.Info("fine verifica e copia file xml in locale")

        Catch ex As Exception
            MsgBox("CopiaXMLLocale() : " & ex.Message)
            FrmTree.logger.Error("CopiaXMLLocale() : " & ex.Message)
        End Try



    End Sub

End Module
