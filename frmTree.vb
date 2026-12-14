' you need to install Microsoft Office and find last version of this file.
Imports System.ComponentModel
Imports System.Configuration
Imports System.IO
Imports System.Xml
Imports Oracle.ManagedDataAccess.Client


Public Class FrmTree
    Inherits FormPersistente

    Private CampiDettaglio As Dictionary(Of String, TextBox)

    Private ReadOnly strUserLogin As String
    Private iniFile As ClsINI

    Public Shared logger As log4net.ILog

    'Public Sql As ClsSQL
    Private strDirectory As String
    Private ReadOnly aFile As String()

    Private direzioneCrescente As Boolean = True ' Variabile per tenere traccia della direzione di ordinamento

    Private Sub TextProcesso_KeyDown(sender As Object, e As KeyEventArgs) Handles textProcesso.KeyDown
        'premendo enter o tab da dentro il campo
        Dim txtFind As String
        Try
            If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                'salvo la stringa da ricercare
                txtFind = textProcesso.Text.Trim
                'carica i dipendenti in base al testo ricercato
                Call CaricaProcessiInGriglia(txtFind, "Processi")
            End If
        Catch ex As Exception
            logger.Error("frmtree.searchDIP_KeyDown() - " & ex.Message)
        End Try

    End Sub




    Private Sub AggiungiMenuEstraiProcesso()
        Try
            If ContextMenuStrip2 Is Nothing Then Exit Sub

            ' Verifica se il menu esiste già per evitare duplicati
            Dim menuEsiste = ContextMenuStrip2.Items.Cast(Of ToolStripItem)().
                Any(Function(item) item.Name = "ToolStripMenuItem3")

            If menuEsiste Then Exit Sub

            ' Crea il nuovo menu item
            Dim menuEstraiProcesso As New ToolStripMenuItem With {
                .Name = "ToolStripMenuItem3",
                .Text = "Estrai Processo"
            }

            AddHandler menuEstraiProcesso.Click, AddressOf EstraiProcessoToolStripMenuItem_Click
            ContextMenuStrip2.Items.Add(menuEstraiProcesso)

        Catch ex As Exception
            logger.Error("AggiungiMenuEstraiProcesso() - " & ex.Message, ex)
        End Try
    End Sub

    ''' <summary>
    ''' Gestore evento click per il menu "Estrai Processo"
    ''' Estrae dal root al nodo selezionato e tutti i suoi figli in un foglio Excel con indentazione basata sul livello
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub EstraiProcessoToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try


            logger.Info("EstraiProcessoToolStripMenuItem_Click() - Start")
            Dim nodoSelezionato As TreeNode = TreeProcess.SelectedNode
            ' Verifica che esista un nodo selezionato
            If nodoSelezionato Is Nothing Then
                MsgBox("Selezionare un nodo dall'albero", vbExclamation)
                logger.Warn("EstraiProcessoToolStripMenuItem_Click() - Nessun nodo selezionato")
                Exit Sub
            End If
            EstraiProcesso_to_xlsx(nodoSelezionato)

            logger.Info("EstraiProcessoToolStripMenuItem_Click() - Fine click su esportazione")

        Catch ex As Exception
            logger.Error("EstraiProcessoToolStripMenuItem_Click() - " & ex.Message, ex)
            MsgBox("Errore durante l'estrazione del processo: " & ex.Message, vbCritical)
        End Try
    End Sub






    Private Sub FrmTree_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MdiParent = MDIParent1
        CampiDettaglio = New Dictionary(Of String, TextBox)()

        AggiungiMenuEstraiProcesso()  ' Added before CreaPannelloDettaglio()

        Call CreaPannelloDettaglio()

    End Sub


    Private Sub CreaPannelloDettaglio()

        Dim tlp As New TableLayoutPanel

        With tlp
            .Dock = DockStyle.Fill
            .ColumnCount = 2
            .AutoScroll = True
            .Padding = New Padding(5)
            .ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 180))
            .ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        End With

        Dim campi() As String = {
        "AmbitoCd",
        "AmmContabileFl",
        "AreaDs",
        "FaseDs",
        "FinalitaProcessoDl",
        "IdAlberoProcessiCd",
        "ProcessOwner",
        "InizioValiditaDt",
        "IstitutoCd",
        "MacroprocessoDs",
        "MacroProcessOwner",
        "ProcessoDs",
        "Rilevanza23101Fl",
        "SottoprocessoDs"
    }

        For Each nomeCampo In campi

            Dim lbl As New Label With {
                .Text = nomeCampo,
                .AutoSize = True,
                .Margin = New Padding(3, 8, 3, 3)
            }

            Dim txt As New TextBox

            With txt
                .Name = "txt" & nomeCampo
                .ReadOnly = True
                .Dock = DockStyle.Fill
            End With

            If nomeCampo = "FinalitaProcessoDl" Then
                txt.Multiline = True
                txt.Height = 80
            End If

            tlp.RowCount += 1
            tlp.RowStyles.Add(New RowStyle())

            tlp.Controls.Add(lbl)
            tlp.Controls.Add(txt)

            CampiDettaglio.Add(nomeCampo, txt)

        Next

        SplitContainerProcess.Panel2.Controls.Clear()
        SplitContainerProcess.Panel2.Controls.Add(tlp)

    End Sub

    ''' <summary>
    ''' incrementa e aggiorna la progressbar
    ''' </summary>
    ''' <param name="strADDtestostatus">Testo aggiunto al testo già presente nel tag definito</param>
    Public Sub Incrementa_progressbar(Optional strADDtestostatus As String = Nothing)
        ' Incrementa il valore della progress bar
        If MDIParent1.ProgressBar1.Value < MDIParent1.ProgressBar1.Maximum Then
            MDIParent1.ProgressBar1.Value += 1
        End If

        ' Calcola la percentuale di completamento
        Dim percentuale As Integer = CInt((MDIParent1.ProgressBar1.Value / MDIParent1.ProgressBar1.Maximum) * 100)

        'se é definito un testo aggiuntivo
        If Not String.IsNullOrEmpty(strADDtestostatus) Then
            'aggiunge testo alla stringa base della toolstrip (recuperato da tag) e la percentuale di completamento
            MDIParent1.ToolStripStatusLabel.Text = MDIParent1.ToolStripStatusLabel.Tag & " (" & strADDtestostatus & ") Completamento: " & percentuale.ToString() & "%"
        Else
            MDIParent1.ToolStripStatusLabel.Text = MDIParent1.ToolStripStatusLabel.Tag & " Completamento: " & percentuale.ToString() & "%"
        End If
        'restiuisce tempo al sistema
        System.Windows.Forms.Application.DoEvents()
    End Sub

    ''' <summary>
    ''' inizializza la progressbar con testo valore max e min e colore
    ''' </summary>
    ''' <param name="intmin">valore minimo della progressbar</param>
    ''' <param name="intmax">valore massimo della progressbar</param>
    ''' <param name="strtestostatus">testo della tooltip</param>
    ''' <param name="forecolor">colore primo piano </param>
    Public Sub Inizializza_ProgressBar(ByVal intmin As Integer, ByVal intmax As Integer, ByVal strtestostatus As String, Optional forecolor As Color = Nothing)
        ' Setta min e max della progressbar
        MDIParent1.ProgressBar1.Minimum = intmin
        MDIParent1.ProgressBar1.Maximum = intmax
        'imposta valore iniziale della progressbar
        MDIParent1.ProgressBar1.Value = intmin
        ' Optionally change the fore color of the progress bar se definito il colore altrimenti mantiene il blu di default
        If Not IsNothing(BackColor) Then
            MDIParent1.ProgressBar1.ForeColor = forecolor
        Else
            ' se non é stata definito il colore assegna il colore di default
            MDIParent1.ProgressBar1.ForeColor = Color.Blue
        End If
        'setta il testo e lo salva anche su tag per utlizzarlo successivamente per la stringa aggiornata durante incremento
        MDIParent1.ToolStripStatusLabel.Tag = strtestostatus
        MDIParent1.ToolStripStatusLabel.Text = strtestostatus
        MDIParent1.Refresh()
        System.Windows.Forms.Application.DoEvents()

    End Sub

    ''' <summary>
    ''' ricerca le uop corrispondenti all'idced o alla uopid o alla descrizione o alla uopcodice e le carica in una griglia
    ''' </summary>
    ''' <param name="pUopDescri">testo da ricercare</param>
    ''' <remarks></remarks>
    Public Sub CaricaUnitaOperativaInGriglia(ByVal pUopDescri As String) '', ByVal intOrderby As Integer)
        'crea la lista delle unitaoperativa
        Dim ltemp As New List(Of ClassNodoUnitaOperativa)
        Dim bltemp As BindingList(Of ClassNodoUnitaOperativa)
        Try
            'se il testo é definito
            If Trim(pUopDescri) <> "" Then
                'ricerca il testo digitato su uopdescri, uopcodice , idced
                ltemp = lNodoUnitaOperativa.FindAll(Function(p) Trim(UCase(p.CED)) + Trim(UCase(p.IDced)) + Trim(UCase(p.UOPdescri)) Like "*" + Trim(UCase(pUopDescri) + "*"))

                'associa la lista alla griglia

                bltemp = New BindingList(Of ClassNodoUnitaOperativa)(ltemp)

                FrmUnitaOperativa.DataGridView2.DataSource = bltemp

                'posiziona la finestra in base alla finestra principale

                'visualizza la finestra e assegna la parent
                FrmUnitaOperativa.MdiParent = MDIParent1
                FrmUnitaOperativa.Visible = True
            End If
        Catch ex As Exception
            logger.Error("frmtree.CaricaUnitaOperativaInGriglia() - " & ex.Message)
        End Try

    End Sub



    ''' <summary>
    '''  ricerca gli utenti che corrispondono alla definizione
    ''' </summary>
    ''' <param name="pDaRicercare">testo da ricercare</param>
    ''' <param name="strTipoRicerca">tipologia di ricerca "DIPdescri" o "PROFILOid"</param>
    ''' <remarks></remarks>
    Public Sub CaricaDipendenteInGriglia(ByVal pDaRicercare As String, ByVal strTipoRicerca As String)
        'crea una lista di nodi dipendente
        Dim lDIPdaCaricareaVideo As New List(Of ClassNodoDipendente)
        Dim ltempDIP As New List(Of ClassNodoDipendente)
        Dim ltempUOP As New List(Of ClassNodoUnitaOperativa)
        Dim bltemp As BindingList(Of ClassNodoDipendente)

        Try
            logger.Debug("frmtree.CaricaDipendenteInGriglia() per pdaricercare = " & pDaRicercare & " , strtiporicerca " & strTipoRicerca)

            If Trim(pDaRicercare) <> "" Then
                If strTipoRicerca = "DIPdescri" Then
                    'se la stringa é stata definita

                    'ricerca il testo digitato su matricola e su descrizione
                    lDIPdaCaricareaVideo = lNodoDipendente.FindAll(Function(p) Trim(UCase(p.Matricola)) + Trim(UCase(p.Descrizione)) Like "*" + Trim(UCase(pDaRicercare) + "*"))
                Else

                End If
                bltemp = New BindingList(Of ClassNodoDipendente)(lDIPdaCaricareaVideo)
                'associa la lista alla griglia



                FrmDipendente.DataGridView2.DataSource = bltemp

                FrmDipendente.DataGridView2.Columns(0).Visible = True



                'visualizza il form
                FrmDipendente.MdiParent = MDIParent1
                FrmDipendente.Visible = True
                'posizione il form relativamente alla form principale
                'FrmDipendente.Left = 0 'Me.Left + Me.Width
                'FrmDipendente.Top = MDIParent1.Height - FrmDipendente.Height - 100  ' (Me.Top + Me.Height) - frmDipendente.Height
                'lo assegna alla parent principale


            End If

        Catch ex As Exception
            logger.Error("frmtree.CaricaDipendenteInGriglia() - " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' procedura ricorsiva per il caricamento dei nodi di tipo nodounitaoperativa  all'interno dell'albero 
    ''' </summary>
    ''' <param name="cnode">nuova radice di riferimento</param>
    ''' <param name="idpadre">identificativo del padre</param>
    ''' <param name="iNumNodi">progressivo nodi caricati</param>

    Public Sub LoadNode(ByRef cnode As TreeNode, ByVal idpadre As Integer, ByRef iNumNodi As Integer)
        Try
            Dim subList = lNodoUnitaOperativa.FindAll(Function(p) p.IDpadre = idpadre)

            For Each nodo In subList
                ' la tipologia é uguale alla key dell'immagine 
                Dim imageKey = nodo.Tipologia.ToUpper
                'creo un nuovo nodo

                Dim testoNodo As String

                Select Case nodo.Tipologia

                    Case "Filiale", "Filiale Spoke", "Filiale Hub"
                        testoNodo = $"({nodo.IDced}) {nodo.CED} - {nodo.UOPdescri} [{nodo.Tipologia}]"

                    Case Else
                        testoNodo = $"({nodo.IDced}) {nodo.UOPdescri} [{nodo.Tipologia}]"

                End Select

                Dim newNode = cnode.Nodes.Add(
    CStr(nodo.IDced),
    testoNodo,
    imageKey,
    imageKey)



                newNode.ContextMenuStrip = ContextMenuStrip1




                iNumNodi += 1
                'incrementa progressbar
                Incrementa_progressbar()


                LoadNode(newNode, nodo.IDced, iNumNodi)
            Next
        Catch ex As SqlClient.SqlException
            logger.Error("LoadNode() - Errore durante recupero dati dal db ", ex)
            MsgBox("LoadNode() - Errore durante recupero dati dal db " & ex.Message)
        Catch ex As Exception
            logger.Error("LoadNode() - ", ex)
            MsgBox("LoadNode() - " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Carica ricorsivamente i nodi di tipo ClassNodoAlberoProcessi all'interno dell'albero dei processi
    ''' </summary>
    ''' <param name="cnode">nodo da caricare</param>
    ''' <param name="idNodoPadre">id del nodo padre</param>
    ''' <param name="istitutoCd">abi di rif</param>
    ''' <param name="iNumNodi">numero dei nodi caricati</param>
    Public Sub LoadNodeProcessi(ByRef cnode As TreeNode,
                            ByVal idNodoPadre As String,
                            ByVal istitutoCd As String,
                            ByRef iNumNodi As Integer)

        Dim chiave As String = ""
        Try
            'dichiarazione lista dei figli del nodo padre
            Dim figli As List(Of ClassNodoAlberoProcessi) = Nothing

            'setta la chiave su istituto e id 
            chiave = istitutoCd & "|" & idNodoPadre

            'se non esiste la chiave esce dalla procedura
            If Not dictFigli.TryGetValue(chiave, figli) Then
                Exit Sub
            End If

            'per ogni figlio del nodo padre crea un nuovo nodo e richiama la procedura ricorsiva per caricare i figli del nodo appena creato
            For Each nodo In figli

                'crea il testo del nodo con la tipologia, la descrizione e l'id del nodo
                Dim testoNodo As String = String.Format("[{0}] {1} [{2}]", nodo.TipoNodoDescrizione, nodo.DescrizioneNodo, nodo.Id_Albero_Processi_Cd)
                'creazione di un nodo con chiave composta da istituto e id del nodo e con il testo creato sopra
                Dim newNode As TreeNode = cnode.Nodes.Add(nodo.Istituto_Cd & "_" & nodo.Id_Albero_Processi_Cd, testoNodo)
                'nodo.Id_Albero_Processi_Cd

                '20261109 inizio
                newNode.Tag = nodo
                '20261109 fine 
                newNode.ContextMenuStrip = ContextMenuStrip2


                iNumNodi += 1

                Incrementa_progressbar()

                LoadNodeProcessi(
                newNode,
                nodo.Id_Albero_Processi_Cd,
                nodo.Istituto_Cd,
                iNumNodi)

            Next

        Catch ex As SqlClient.SqlException

            logger.Error("LoadNodeProcessi() - Errore durante recupero dati dal db", ex)

            MsgBox("LoadNodeProcessi() - Errore durante recupero dati dal db " &
               ex.Message)

        Catch ex As Exception


            logger.Error(
                $"LoadNodeProcessi() " &
                $"chiave={chiave} " &
                $"padre={idNodoPadre} " &
                $"istituto={istitutoCd}",
                ex)

            Throw

            MsgBox("LoadNodeProcessi() - " & ex.Message)

        End Try

    End Sub


    ''' <summary>
    ''' alla selezione del nodo dell'albero dei processi, 
    ''' se il nodo ha un idprocessowner valorizzato, cerca il nodo corrispondente nell'albero delle uop e lo seleziona
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        If TreeProcess.SelectedNode Is Nothing Then Exit Sub

        Dim nodoProc As ClassNodoAlberoProcessi = TryCast(TreeProcess.SelectedNode.Tag, ClassNodoAlberoProcessi)

        If nodoProc Is Nothing Then Exit Sub
        If nodoProc.Id_Process_Owner_Cd <> "" Then
            ApriNodoUOP(nodoProc.Id_Process_Owner_Cd)
        End If

    End Sub

    ''' <summary>
    ''' apri il nodo relativo all'idced selezionato
    ''' </summary>
    ''' <param name="idCed">idced dell'unità operativa</param>
    Private Sub ApriNodoUOP(idCed As String)

        ' Seleziona il Tab UO
        TabControl1.SelectedTab = TabPageUO

        'cerca il nodo nell'albero delle uop
        Dim foundNodes() As TreeNode =
            TreeOrg.Nodes.Find(idCed, True)

        'se non trova il nodo esce dalla procedura
        If foundNodes.Length = 0 Then Exit Sub

        'seleziona il primo nodo trovato
        Dim nodo As TreeNode = foundNodes(0)

        'espande tutti i nodi genitori per rendere visibile il nodo trovato
        nodo.EnsureVisible()

        'seleziona il nodo trovato e cambia il colore di sfondo per evidenziarlo
        TreeOrg.SelectedNode = nodo

        nodo.BackColor = Color.Yellow

        treeOrg.Focus()

    End Sub

    ''' <summary>
    ''' richiama il caricmamento dei processi sulla griglia dei processi relativi alla uop selezionata
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        Dim tuop As TreeOrganizzazione.ClassNodoUnitaOperativa = lNodoUnitaOperativa.Find(Function(p) p.IDced = treeOrg.SelectedNode.Name)

        Call CaricaProcessiInGriglia(tuop.IDced, "UOP")
        Me.TabControl1.SelectedTab = TabPageProcess

    End Sub


    ''' <summary>
    ''' ricerca i dati e li carica nella griglia
    ''' </summary>
    ''' <param name="pProcessoDescri">testo da ricercare nell'albero dei processi</param>
    ''' <param name="origine">se la richiesta arriva dai processi o dalle uop</param>
    Public Sub CaricaProcessiInGriglia(ByVal pProcessoDescri As String, ByVal origine As String)
        'crea la lista delle unitaoperativa
        Dim ltemp As New List(Of ClassNodoAlberoProcessi)
        Dim bltemp As BindingList(Of ClassNodoAlberoProcessi)
        Try
            logger.Info("CaricaProcessiInGriglia - ProcessoDescri = " & pProcessoDescri & " INIZIO")
            'se il testo é definito
            If Trim(pProcessoDescri) <> "" Then
                'ricerca il testo digitato su uopdescri, uopcodice , idced
                'ltemp = lNodoAlbProc.FindAll(Function(p) Trim(UCase(p.DescrizioneNodo)) Like "*" + Trim(UCase(pProcessoDescri) + "*"))
                If origine = "Processi" Then
                    ltemp = lNodoAlbProc.FindAll(Function(p) Trim(UCase(p.DescrizioneNodo)) Like ("*" & Trim(UCase(pProcessoDescri)) & "*") OrElse p.Id_Albero_Processi_Cd.ToString.Contains(Trim(pProcessoDescri)))
                ElseIf origine = "UOP" Then
                    ltemp = lNodoAlbProc.FindAll(Function(p) Trim(UCase(p.Id_Process_Owner_Cd)) Like ("*" & Trim(UCase(pProcessoDescri)) & "*"))
                End If





                'associa la lista alla griglia
                bltemp = New BindingList(Of ClassNodoAlberoProcessi)(ltemp)
                FrmProcesso.DataGridView2.DataSource = bltemp
                'posiziona la finestra in base alla finestra principale
                'visualizza la finestra e assegna la parent
                With FrmProcesso
                    .MdiParent = MDIParent1
                    .Visible = True
                    '.Left = Me.Left + Me.Width
                    '.Top = MDIParent1.Height - .Height - 100

                End With
            End If
            logger.Info("CaricaProcessiInGriglia - ProcessoDescri = " & pProcessoDescri & " FINE")
        Catch ex As Exception
            logger.Error("frmtree.CaricaProcessiInGriglia() - ", ex)
        End Try
    End Sub

    ''' <summary>
    ''' lancia il caricamento degli utenti assegnati alla uop
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TreeTreeOrg_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles treeOrg.AfterSelect
        If Not (precnode Is Nothing) Then
            precnode.BackColor = Color.Transparent
        End If
        Try
            '' richiama il caricamento dei dipendenti in base al nodo delle uop scelto
            Call CaricaDipendentiInGriglia(treeOrg.SelectedNode.Name, 1)
        Catch ex As Exception
            logger.Error("frmtree.treeTreeOrg_AfterSelect() - " & ex.Message)
        End Try

        precnode = treeOrg.SelectedNode



    End Sub

    ''' <summary>
    ''' funzione per ordinare i dipendenti in base alla colonna scelta
    ''' </summary>
    ''' <param name="dipendenti"></param>
    ''' <param name="colonna"></param>
    ''' <returns></returns>
    Private Function OrdinaDipendenti(
    dipendenti As IEnumerable(Of ClassNodoDipendente),
    colonna As Integer) As List(Of ClassNodoDipendente)

        Select Case colonna

            Case 1 : Return dipendenti.OrderBy(Function(p) p.Descrizione).ToList()
            Case 2 : Return dipendenti.OrderBy(Function(p) p.Resp()).ToList()
            Case 3 : Return dipendenti.OrderBy(Function(p) p.OrgCode).ToList()
            Case 4 : Return dipendenti.OrderBy(Function(p) p.IDced).ToList()
            Case 5 : Return dipendenti.OrderBy(Function(p) p.Vicariato).ToList()
            Case 6 : Return dipendenti.OrderBy(Function(p) p.DescrTeam).ToList()
            Case 7 : Return dipendenti.OrderBy(Function(p) p.PosTeam).ToList()

            Case Else
                Return dipendenti.OrderBy(Function(p) p.Matricola).ToList()

        End Select

    End Function

    ''' <summary>
    ''' Carica nella griglia i dipendenti appartenenti all'unità organizzativa
    ''' identificata dall'IDCED specificato, ordinandoli in base alla colonna richiesta.
    ''' </summary>
    ''' <param name="pIDced">ID CED dell'unità organizzativa di appartenenza.</param>
    ''' <param name="pColonna">Indice della colonna utilizzata per l'ordinamento.</param>
    Private Sub CaricaDipendentiInGriglia(ByVal pIDced As Integer,
                                      ByVal pColonna As Integer)

        Try

            logger.Info(
            "frmtree.CaricaDipendentiInGriglia() - " &
            "IDced: " & pIDced &
            " - Colonna: " & pColonna &
            " - INIZIO"
        )

            Dim dipendenti = lNodoDipendente.
            Where(Function(p) p.IDced = pIDced)

            Dim dipendentiOrdinati =
    OrdinaDipendenti(
        lNodoDipendente.Where(Function(p) p.IDced = pIDced),
        pColonna)

            Me.DataGridDipendenti.DataSource = dipendentiOrdinati

            txtNumMatrUOP.Text = dipendentiOrdinati.Count.ToString()

            Dim unitaOperative = lNodoUnitaOperativa.
            Where(Function(p) p.IDced = pIDced).
            ToList()

            If unitaOperative.Count = 1 Then

                txtUOPidSphera.Text = unitaOperative(0).IDced.ToString()

                If treeOrg.SelectedNode IsNot Nothing Then
                    txtNUopSottostanti.Text =
                    treeOrg.SelectedNode.GetNodeCount(True).ToString()
                Else
                    txtNUopSottostanti.Text = "0"
                End If

            Else

                txtUOPidSphera.Clear()
                txtNUopSottostanti.Clear()

            End If

            logger.Info(
            "frmtree.CaricaDipendentiInGriglia() - " &
            "IDced: " & pIDced &
            " - Dipendenti: " & dipendentiOrdinati.Count &
            " - FINE"
        )

        Catch ex As Exception

            logger.Error(
            "frmtree.CaricaDipendentiInGriglia() - " &
            "ERRORE - IDced: " & pIDced &
            " - Colonna: " & pColonna,
            ex
        )

        End Try

    End Sub
    '''' <summary>
    '''' all'uscita dalla casella searchdip scatena il processo di ricerca dei dipendenti
    '''' </summary>
    '''' <param name="sender"></param>
    '''' <param name="e"></param>
    'Private Sub SearchDIP_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles searchDIP.LostFocus

    '    Try
    '        Call Ricerca_DIP()
    '    Catch ex As Exception
    '        logger.Error("frmtree.searchDIP_LostFocus() - " & ex.Message)
    '    End Try
    'End Sub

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
                Call CaricaDipendenteInGriglia(txtFind, "DIPdescri")
            End If
        Catch ex As Exception
            logger.Error("frmtree.searchDIP_KeyDown() - " & ex.Message)
        End Try


    End Sub

    ''' <summary>
    ''' recupera il testo da ricerca dalla casella searchdip e scatena la chiamata alla ricerca
    ''' </summary>
    Private Sub Ricerca_DIP()
        Dim txtFind As String
        Try
            'salvo la stringa da ricercare
            txtFind = searchDIP.Text.Trim
            If txtFind <> "" Then
                'carica la lista dei dipendenti in base al testo ricercato
                Call CaricaDipendenteInGriglia(txtFind, "DIPdescri")
            End If
        Catch ex As Exception
            logger.Error("frmtree.ricerca_DIP() - " & ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' recupera il testo da ricerca dalla casella searchuop e scatena la chiamata alla ricerca
    ''' </summary>
    Private Sub Ricerca_UOP()
        Dim txtFind As String
        Try
            'salvo il testo da ricercare
            txtFind = searchUOP.Text.Trim
            If txtFind <> "" Then
                'carica la lista delle uop in base al testo ricercato
                Call CaricaUnitaOperativaInGriglia(txtFind)
            End If
        Catch ex As Exception
            logger.Error("frmtree.ricerca_UOP() - " & ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' recupera il testo da ricerca dalla casella searchteams e scatena la chiamata alla ricerca 
    ''' </summary>
    Private Sub Ricerca_Teams()
        Dim txtFind As String
        Try
            'salvo il testo da ricercare
            txtFind = searchTeams.Text.Trim
            If txtFind <> "" Then
                'carica la lista delle uop in base al testo ricercato
                Call CaricaTeamsInGriglia(txtFind)
            End If
        Catch ex As Exception
            logger.Error("frmtree.ricerca_teams() - " & ex.Message)
        End Try
    End Sub


    ''' <summary>
    ''' ricerca nella lista dei teams il testo 
    ''' </summary>
    ''' <param name="pTeamsDescri">testo da cercare nella lista dei teams</param>

    Public Sub CaricaTeamsInGriglia(ByVal pTeamsDescri As String)
        'crea la lista delle unitaoperativa
        Dim ltemp As New List(Of ClassNodoTeam)
        Dim bltemp As BindingList(Of ClassNodoTeam)
        Try
            logger.Info("CaricaTeamsInGriglia - TeamDescri = " & pTeamsDescri & " INIZIO")
            'se il testo é definito
            If Trim(pTeamsDescri) <> "" Then
                'ricerca il testo digitato su uopdescri, uopcodice , idced
                ltemp = lNodoTeams.FindAll(Function(p) Trim(UCase(p.DescrizioneTeam)) Like "*" + Trim(UCase(pTeamsDescri) + "*"))

                'associa la lista alla griglia

                bltemp = New BindingList(Of ClassNodoTeam)(ltemp)

                frmTeam.DataGridView2.DataSource = bltemp

                'posiziona la finestra in base alla finestra principale

                'visualizza la finestra e assegna la parent
                With frmTeam
                    .MdiParent = MDIParent1
                    .Visible = True
                    '.Left = Me.Left + Me.Width
                    '.Top = MDIParent1.Height - .Height - 100

                End With
            End If
            logger.Info("CaricaTeamsInGriglia - TeamDescri = " & pTeamsDescri & " FINE")
        Catch ex As Exception
            logger.Error("frmtree.CaricaTeamsInGriglia() - ", ex)
        End Try
    End Sub

    ''' <summary>
    ''' alla pressione del tasto invio all'interno della casella searchteams scatena il processo di ricerca dei teams
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>

    Private Sub SearchTeams_KeyDown(sender As Object, e As KeyEventArgs) Handles searchTeams.KeyDown
        Try
            ''      MsgBox(e.KeyCode)

            If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                Call Ricerca_Teams()

            End If
        Catch ex As Exception
            logger.Error("frmtree.searchteams_KeyDown() - " & ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' alla pressione del tasto invio all'interno della casella searchuop scatena il processo di ricerca delle uop
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub SearchUOP_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles searchUOP.KeyDown
        Try


            If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                Call Ricerca_UOP()

            End If
        Catch ex As Exception
            logger.Error("frmtree.searchUOP_KeyDown() - " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' al click su albero processi apre il nodo relativo e carica i dettagli
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub TreeView1_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles TreeProcess.AfterSelect
        If e.Node Is Nothing Then Exit Sub

        Dim nodo As ClassNodoAlberoProcessi =
            TryCast(e.Node.Tag, ClassNodoAlberoProcessi)

        If nodo Is Nothing Then Exit Sub

        CaricaDettaglioProcessoSelezionato(nodo)
    End Sub
    ''' <summary>
    ''' dato il nodo selezionato carica i campi di dettaglio del processo nella tabella di dettaglio
    ''' </summary>
    ''' <param name="nodo">nodo selezionato</param>

    Private Sub CaricaDettaglioProcessoSelezionato(ByVal nodo As ClassNodoAlberoProcessi)


        If nodo Is Nothing Then Exit Sub

        CampiDettaglio("AmbitoCd").Text = nodo.Ambito_Cd
        CampiDettaglio("AmmContabileFl").Text = nodo.Amm_Contabile_Fl
        CampiDettaglio("AreaDs").Text = nodo.Area_Ds
        CampiDettaglio("FaseDs").Text = nodo.Fase_Ds
        CampiDettaglio("FinalitaProcessoDl").Text = nodo.Finalita_Processo_Dl

        CampiDettaglio("IdAlberoProcessiCd").Text = nodo.Id_Albero_Processi_Cd

        CampiDettaglio("IstitutoCd").Text = nodo.Istituto_Cd

        CampiDettaglio("MacroprocessoDs").Text = nodo.Macroprocesso_Ds

        CampiDettaglio("ProcessoDs").Text = nodo.Processo_Ds

        CampiDettaglio("Rilevanza23101Fl").Text = nodo.Rilevanza_231_01_Fl

        CampiDettaglio("SottoprocessoDs").Text = nodo.Sottoprocesso_Ds

        CampiDettaglio("InizioValiditaDt").Text = nodo.Inizio_Validita_Dt.ToString("dd/MM/yyyy")

        CampiDettaglio("ProcessOwner").Text = GetDescrizioneUO(nodo.Id_Process_Owner_Cd)

        CampiDettaglio("MacroProcessOwner").Text = GetDescrizioneUO(nodo.Id_Macro_Process_Owner_Cd)


    End Sub

    ''' <summary>
    ''' recupera la descrizione del process owner dato il suo codice
    ''' </summary>
    ''' <param name="idOwnerCd">codice del process owner</param>
    ''' <returns>descrizione del process owner </returns> 
    Public Function GetDescrizioneUO(
    ByVal idOwnerCd As String) As String

        Try

            Dim nodes As List(Of XmlNode) = Nothing
            'se non trova il nodo ritorna il codice del process owner
            If Not UnitaOrganizzativaDict.TryGetValue(
            idOwnerCd.Trim(),
            nodes) Then

                Return idOwnerCd

            End If

            If nodes.Count = 0 Then
                Return idOwnerCd
            End If

            Dim nodo As XmlNode = nodes(0)

            Dim ced As String = ""
            Dim descrizione As String = ""

            If nodo("c_id") IsNot Nothing Then
                ced = nodo("c_id").InnerText
            End If

            If nodo("s_description") IsNot Nothing Then
                descrizione = nodo("s_description").InnerText
            End If

            Return String.Format(
            "({0}) {1}",
            idOwnerCd,
            descrizione)

        Catch ex As Exception

            logger.Error(
            "GetDescrizioneProcessOwner()",
            ex)

            Return idOwnerCd

        End Try

    End Function
    ''' <summary>
    ''' ''' al click sul menu contestuale dell'albero delle unità operative richiama l'estrazione dell'organigramma della uop selezionata su excel
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ExportUOPToExcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExportUOPToExcel.Click
        Try
            ' restituisce il nodo selezionato
            Dim tuop As TreeOrganizzazione.ClassNodoUnitaOperativa = lNodoUnitaOperativa.Find(Function(p) p.IDced = treeOrg.SelectedNode.Name)
            'richiama l'estrazione in excel di tutti i dipendenti del nodo selezionato
            If Not (tuop Is Nothing) Then
                Call ModReport.EstraiXLSDipendentiSingolaUnita(tuop.IDced)
            End If
        Catch ex As Exception
            logger.Error("frmtree.ExportUOPToExcel_Click() - Errore " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' al click sul menu contestuale dell'albero delle unità operative richiama l'estrazione dell'organigramma del ramo sottostante della uop selezionata su excel
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ExportRamoToExcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExportRamoToExcel.Click


        Try
            ' restituisce il nodo selezionato
            Dim tuop As TreeOrganizzazione.ClassNodoUnitaOperativa = lNodoUnitaOperativa.Find(Function(p) p.IDced = treeOrg.SelectedNode.Name)
            'richiama l'estrazione in excel di tutti i dipendenti di tutti i nodi del nodo selezionato
            Call ModReport.EstraiXLSDipendentiRamo(tuop.IDced)
        Catch ex As Exception
            logger.Error("frmtree.ExportRamoToExcel_Click() - Errore " & ex.Message)
        End Try
    End Sub



    Private Sub UOPcodiceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UOPcodiceToolStripMenuItem.Click
        Try
            Dim tuop As TreeOrganizzazione.ClassNodoUnitaOperativa = lNodoUnitaOperativa.Find(Function(p) p.IDced = treeOrg.SelectedNode.Name)
            Clipboard.SetText(tuop.IDced)
        Catch ex As Exception
            logger.Error("frmtree.UOPcodiceToolStripMenuItem_Click() - Errore " & ex.Message)
        End Try
    End Sub

    Private Sub UOPidToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UOPidToolStripMenuItem.Click
        Try
            Dim tuop As TreeOrganizzazione.ClassNodoUnitaOperativa = lNodoUnitaOperativa.Find(Function(p) p.IDced = treeOrg.SelectedNode.Name)
            Clipboard.SetText(tuop.CED)
        Catch ex As Exception
            logger.Error("frmtree.UOPidToolStripMenuItem_Click() - Errore " & ex.Message)
        End Try
    End Sub

    Private Sub UOPdescriToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UOPdescriToolStripMenuItem.Click
        Try
            Dim tuop As TreeOrganizzazione.ClassNodoUnitaOperativa = lNodoUnitaOperativa.Find(Function(p) p.IDced = treeOrg.SelectedNode.Name)
            Clipboard.SetText(tuop.UOPdescri)
        Catch ex As Exception
            logger.Error("frmtree.UOPdescriToolStripMenuItem_Click() - Errore " & ex.Message)
        End Try
    End Sub

    Private Sub IDcedToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IDcedToolStripMenuItem.Click
        Try
            Dim tuop As TreeOrganizzazione.ClassNodoUnitaOperativa = lNodoUnitaOperativa.Find(Function(p) p.IDced = treeOrg.SelectedNode.Name)
            Clipboard.SetText(tuop.IDced)
        Catch ex As Exception
            logger.Error("frmtree.IDcedToolStripMenuItem_Click() - Errore " & ex.Message)
        End Try
    End Sub




    ''' <summary>
    ''' export dell'albero delle unita operative figlie del nodo
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EsportaRamoStrutturaInExcelToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EsportaRamoStrutturaInExcelToolStripMenuItem.Click
        Try
            ' restituisce il nodo selezionato
            Dim tuop As TreeOrganizzazione.ClassNodoUnitaOperativa = lNodoUnitaOperativa.Find(Function(p) p.IDced = treeOrg.SelectedNode.Name)
            'richiama l'estrazione in excel di tutti i dipendenti di tutti i nodi del nodo selezionato
            Call EstraiXLSuOPRamo(tuop.IDced)
        Catch ex As Exception
            logger.Error("frmtree.EsportaRamoStrutturainExcelToolStripMenuItem_Click() - Errore " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' al click sull'intestazione della colonna della griglia dei dipendenti ordina la lista in base alla colonna selezionata
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridDipendenti_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridDipendenti.ColumnHeaderMouseClick
        Dim nomeColonna As String = DataGridDipendenti.Columns(e.ColumnIndex).DataPropertyName

        ' Recupera la lista attuale dal DataSource
        Dim lista As List(Of ClassNodoDipendente) = DirectCast(DataGridDipendenti.DataSource, List(Of ClassNodoDipendente))

        If lista IsNot Nothing AndAlso Not String.IsNullOrEmpty(nomeColonna) Then
            ' Ordina dinamicamente usando Reflection o una logica specifica
            If direzioneCrescente Then
                lista = lista.OrderBy(Function(x) x.GetType().GetProperty(nomeColonna).GetValue(x, Nothing)).ToList()
            Else
                lista = lista.OrderByDescending(Function(x) x.GetType().GetProperty(nomeColonna).GetValue(x, Nothing)).ToList()
            End If

            ' Inverti la direzione per il prossimo clic
            direzioneCrescente = Not direzioneCrescente

            ' Aggiorna la griglia e mostra la freccetta di ordinamento
            DataGridDipendenti.DataSource = Nothing
            DataGridDipendenti.DataSource = lista
            DataGridDipendenti.Columns(e.ColumnIndex).HeaderCell.SortGlyphDirection = If(direzioneCrescente, SortOrder.Descending, SortOrder.Ascending)
        End If
    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged

    End Sub

    Private Sub searchDIP_TextChanged(sender As Object, e As EventArgs) Handles searchDIP.TextChanged

    End Sub
End Class

