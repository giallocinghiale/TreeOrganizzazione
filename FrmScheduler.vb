Option Strict On
Option Explicit On
Imports log4net.Repository.Hierarchy

Public Class FrmScheduler
    Inherits FormPersistente

#Region "Variabili"

    Private _scheduler As ClassScheduler

#End Region

#Region "Load"

    Private Sub FrmScheduler_Load(
        sender As Object,
        e As EventArgs) Handles MyBase.Load

        ConfiguraGrid()

        ModScheduler.Inizializza()

        _scheduler = ModScheduler.Scheduler

        CreaMenuContestuale()

        CaricaTree()

    End Sub

    Private Sub CreaMenuContestuale()

        CmsScheduler = New ContextMenuStrip()

        mnuNuovoPiano =
        New ToolStripMenuItem("Nuovo Piano")

        mnuModificaPiano =
        New ToolStripMenuItem("Modifica Piano")

        mnuCancellaPiano =
        New ToolStripMenuItem("Cancella Piano")

        mnuRipristinaPiano =
        New ToolStripMenuItem("Ripristina Piano")

        mnuNuovaFase =
        New ToolStripMenuItem("Nuova Fase")

        mnuModificaFase =
        New ToolStripMenuItem("Modifica Fase")

        mnuCancellaFase =
        New ToolStripMenuItem("Cancella Fase")

        mnuRipristinaFase =
        New ToolStripMenuItem("Ripristina Fase")

        CmsScheduler.Items.AddRange({
        mnuNuovoPiano,
        New ToolStripSeparator(),
        mnuModificaPiano,
        mnuCancellaPiano,
        mnuRipristinaPiano,
        New ToolStripSeparator(),
        mnuNuovaFase,
        mnuModificaFase,
        mnuCancellaFase,
        mnuRipristinaFase
    })

        AddHandler mnuNuovoPiano.Click, AddressOf mnuNuovoPiano_Click

        AddHandler mnuModificaPiano.Click, AddressOf mnuModificaPiano_Click

        AddHandler mnuCancellaPiano.Click, AddressOf mnuCancellaPiano_Click

        AddHandler mnuRipristinaPiano.Click, AddressOf mnuRipristinaPiano_Click

        AddHandler mnuNuovaFase.Click, AddressOf mnuNuovaFase_Click

        AddHandler mnuModificaFase.Click, AddressOf mnuModificaFase_Click

        AddHandler mnuCancellaFase.Click, AddressOf mnuCancellaFase_Click

        AddHandler mnuRipristinaFase.Click, AddressOf mnuRipristinaFase_Click

        TreeSchedulazioni.ContextMenuStrip = CmsScheduler

    End Sub
    Private Sub CercaSchedulazioni(
    testoRicerca As String)

        If String.IsNullOrWhiteSpace(
        testoRicerca) Then

            Exit Sub

        End If

        Dim dt As New DataTable

        dt.Columns.Add("Tipo")
        dt.Columns.Add("CodicePiano")
        dt.Columns.Add("CodiceFase")
        dt.Columns.Add("Descrizione")
        dt.Columns.Add("Referente")
        dt.Columns.Add("Progetto")
        dt.Columns.Add("Schedule")
        dt.Columns.Add("Orario")
        dt.Columns.Add("Stato")
        dt.Columns.Add("Note")

        Dim ricerca =
        testoRicerca.ToUpperInvariant()

        For Each piano In ModScheduler.Scheduler.Piani

            If ContieneTestoPiano(
            piano,
            ricerca) Then

                dt.Rows.Add(
                "PIANO",
                piano.CodicePiano,
                "",
                piano.DescrizionePiano,
                piano.Referente,
                piano.Progetto,
                piano.Schedule,
                piano.Orario,
                piano.Stato.ToString(),
                piano.Note)

            End If

            For Each fase In piano.Fasi

                If ContieneTestoFase(
                fase,
                ricerca) Then

                    dt.Rows.Add(
                    "FASE",
                    fase.CodicePiano,
                    fase.CodiceFase,
                    fase.Descrizione,
                    "",
                    "",
                    "",
                    "",
                    fase.Stato.ToString(), "")

                End If

            Next

        Next

        'Dim frm As New frmSearchSched


        frmSearchSched.DataGridSched.DataSource = dt


        frmSearchSched.MdiParent = MDIParent1
        frmSearchSched.Visible = True




    End Sub

    Private Function ContieneTestoPiano(
    piano As ClassPiano,
    testo As String) As Boolean

        Dim foundPiano As Boolean

        foundPiano = piano.CodicePiano.ToUpper().Contains(testo) OrElse
        piano.Referente.ToUpper().Contains(testo) OrElse
        piano.DescrizionePiano.ToUpper().Contains(testo) OrElse
        piano.Schedule.ToUpper().Contains(testo) OrElse
        piano.Orario.ToUpper().Contains(testo) OrElse
        piano.Progetto.ToUpper().Contains(testo) OrElse
        piano.Stato.ToString().ToUpper().Contains(testo)

        Return foundPiano
    End Function

    Private Function ContieneTestoFase(
    fase As ClassFase,
    testo As String) As Boolean

        Dim foundFase As Boolean

        foundFase = fase.CodicePiano.ToUpper().Contains(testo) OrElse
        fase.CodiceFase.ToUpper().Contains(testo) OrElse
        fase.FasePrec.ToUpper().Contains(testo) OrElse
        fase.Descrizione.ToUpper().Contains(testo) OrElse
        fase.Stato.ToString().ToUpper().Contains(testo)

        Return foundFase

    End Function






    Private Sub TreeSchedulazioni_MouseDown(
    sender As Object,
    e As MouseEventArgs) _
    Handles TreeSchedulazioni.MouseDown

        If e.Button <> MouseButtons.Right Then Exit Sub

        Dim nodo =
        TreeSchedulazioni.GetNodeAt(
            e.Location)

        TreeSchedulazioni.SelectedNode = nodo

        ConfiguraMenu()

    End Sub

    Private Sub ConfiguraMenu()

        Dim nodo =
        TreeSchedulazioni.SelectedNode

        mnuNuovoPiano.Visible = True

        mnuModificaPiano.Visible = False
        mnuCancellaPiano.Visible = False
        mnuRipristinaPiano.Visible = False

        mnuNuovaFase.Visible = False
        mnuModificaFase.Visible = False
        mnuCancellaFase.Visible = False
        mnuRipristinaFase.Visible = False

        If nodo Is Nothing Then Exit Sub

        If TypeOf nodo.Tag Is ClassPiano Then

            mnuModificaPiano.Visible = True
            mnuCancellaPiano.Visible = True
            mnuRipristinaPiano.Visible = True

            mnuNuovaFase.Visible = True

        End If

        If TypeOf nodo.Tag Is ClassFase Then

            mnuModificaFase.Visible = True
            mnuCancellaFase.Visible = True
            mnuRipristinaFase.Visible = True

        End If

    End Sub

    Private Sub mnuNuovoPiano_Click(
    sender As Object,
    e As EventArgs)

        Using frm As New FrmPiano

            If frm.ShowDialog() = DialogResult.OK Then

                Dim p = frm.Piano

                ModScheduler.NuovoPiano(
                p.CodicePiano.ToUpper,
                p.Referente,
                p.DescrizionePiano,
                p.Schedule,
                p.Orario,
                p.Progetto, p.Note)

                RefreshScheduler()

            End If

        End Using

    End Sub
    'Private Sub mnuModificaFase_Click(
    'sender As Object,
    'e As EventArgs)

    '    If TreeSchedulazioni.SelectedNode Is Nothing Then Exit Sub

    '    If Not TypeOf TreeSchedulazioni.SelectedNode.Tag Is ClassFase Then Exit Sub

    '    Dim fase =
    '    DirectCast(
    '        TreeSchedulazioni.SelectedNode.Tag,
    '        ClassFase)

    '    MessageBox.Show(
    '    "Modifica fase: " &
    '    fase.CodiceFase)

    'End Sub



    Private Sub mnuModificaPiano_Click(
    sender As Object,
    e As EventArgs)

        If TreeSchedulazioni.SelectedNode Is Nothing Then Exit Sub

        If Not TypeOf TreeSchedulazioni.SelectedNode.Tag Is ClassPiano Then Exit Sub

        Dim piano =
        DirectCast(
            TreeSchedulazioni.SelectedNode.Tag,
            ClassPiano)

        Using frm As New FrmPiano

            frm.Piano = piano

            If frm.ShowDialog() = DialogResult.OK Then

                piano.Referente =
                frm.Piano.Referente

                piano.DescrizionePiano =
                frm.Piano.DescrizionePiano

                piano.Schedule =
                frm.Piano.Schedule

                piano.Orario =
                frm.Piano.Orario

                piano.Progetto =
                frm.Piano.Progetto

                piano.Note = frm.Piano.Note

                ModScheduler.ModificaPiano(
                piano)

                RefreshScheduler()

            End If

        End Using

    End Sub
    Private Sub mnuCancellaFase_Click(
    sender As Object,
    e As EventArgs)

        If TreeSchedulazioni.SelectedNode Is Nothing Then Exit Sub

        If Not TypeOf TreeSchedulazioni.SelectedNode.Tag Is ClassFase Then Exit Sub

        Dim fase As ClassFase =
        DirectCast(
            TreeSchedulazioni.SelectedNode.Tag,
            ClassFase)

        ModScheduler.CancellaFase(
        fase.CodicePiano,
        fase.CodiceFase)

        RefreshScheduler()

    End Sub

    Private Sub mnuRipristinaFase_Click(
    sender As Object,
    e As EventArgs)

        If TreeSchedulazioni.SelectedNode Is Nothing Then Exit Sub

        If Not TypeOf TreeSchedulazioni.SelectedNode.Tag Is ClassFase Then Exit Sub

        Dim fase As ClassFase =
        DirectCast(
            TreeSchedulazioni.SelectedNode.Tag,
            ClassFase)

        ModScheduler.RipristinaFase(
        fase.CodicePiano,
        fase.CodiceFase)

        RefreshScheduler()

    End Sub

    Private Sub mnuCancellaPiano_Click(
    sender As Object,
    e As EventArgs)

        Dim piano =
        DirectCast(
            TreeSchedulazioni.SelectedNode.Tag,
            ClassPiano)

        ModScheduler.CancellaPiano(
        piano.CodicePiano)

        RefreshScheduler()

    End Sub

    Private Sub mnuRipristinaPiano_Click(
    sender As Object,
    e As EventArgs)

        Dim piano =
        DirectCast(
            TreeSchedulazioni.SelectedNode.Tag,
            ClassPiano)

        ModScheduler.RipristinaPiano(
        piano.CodicePiano)

        RefreshScheduler()

    End Sub
    'Private Sub mnuNuovaFase_Click(
    'sender As Object,
    'e As EventArgs)

    '    Dim piano =
    '    DirectCast(
    '        TreeSchedulazioni.SelectedNode.Tag,
    '        ClassPiano)

    '    MessageBox.Show(
    '    "Nuova fase per " &
    '    piano.CodicePiano)

    'End Sub
#End Region

#Region "TreeView"

    Private Sub CaricaTree()

        TreeSchedulazioni.BeginUpdate()

        Try

            TreeSchedulazioni.Nodes.Clear()

            If _scheduler Is Nothing Then Exit Sub

            Dim nodiProgetto As New Dictionary(Of String, TreeNode)(
            StringComparer.OrdinalIgnoreCase)

            For Each piano As ClassPiano In _scheduler.Piani

                '---------------------------------------
                ' 1. Individua il progetto
                '---------------------------------------

                Dim nomeProgetto As String =
                If(piano.Progetto, "").Trim()

                If nomeProgetto = "" Then
                    nomeProgetto = "(Senza progetto)"
                End If

                Dim nodoProgetto As TreeNode = Nothing

                '---------------------------------------
                ' 2. Crea il nodo progetto se necessario
                '---------------------------------------

                If Not nodiProgetto.TryGetValue(
                nomeProgetto,
                nodoProgetto) Then

                    nodoProgetto = New TreeNode With {
                    .Name = "PROGETTO_" & nomeProgetto,
                    .Text = nomeProgetto,
                    .Tag = nomeProgetto
                }

                    nodiProgetto.Add(
                    nomeProgetto,
                    nodoProgetto)

                    TreeSchedulazioni.Nodes.Add(
                    nodoProgetto)

                End If

                '---------------------------------------
                ' 3. Crea il nodo piano
                '---------------------------------------

                Dim nodoPiano As New TreeNode With {
                .Name = piano.CodicePiano,
                .Text = piano.CodicePiano &
                        " - " &
                        piano.DescrizionePiano,
                .Tag = piano
            }

                If piano.Stato = Enumerazioni.CANCELLATO Then

                    nodoPiano.ForeColor = Color.Red

                    nodoPiano.NodeFont =
                    New Font(
                        TreeSchedulazioni.Font,
                        FontStyle.Strikeout)

                End If

                nodoProgetto.Nodes.Add(nodoPiano)

                '---------------------------------------
                ' 4. Crea i nodi fase
                '---------------------------------------

                For Each fase As ClassFase In piano.Fasi

                    Dim nodoFase As New TreeNode With {
                    .Name = fase.CodiceFase,
                    .Text = fase.CodiceFase &
                            " - " &
                            fase.Descrizione,
                    .Tag = fase
                }

                    If fase.Stato = Enumerazioni.CANCELLATO Then

                        nodoFase.ForeColor = Color.Red

                        nodoFase.NodeFont =
                        New Font(
                            TreeSchedulazioni.Font,
                            FontStyle.Strikeout)

                    End If

                    nodoPiano.Nodes.Add(nodoFase)

                Next

            Next
            TreeSchedulazioni.CollapseAll()

        Finally

            TreeSchedulazioni.EndUpdate()

        End Try

    End Sub

    'Private Sub CaricaTree()

    '    TreeSchedulazioni.BeginUpdate()

    '    Try

    '        TreeSchedulazioni.Nodes.Clear()

    '        For Each piano As ClassPiano In _scheduler.Piani

    '            Dim nodoPiano As New TreeNode With {
    '                .Name = piano.CodicePiano,
    '                .Text = piano.CodicePiano,
    '            .Tag = piano
    '            }

    '            If piano.Stato = Enumerazioni.CANCELLATO Then

    '                nodoPiano.ForeColor = Color.Red

    '                nodoPiano.NodeFont =
    '                    New Font(
    '                        TreeSchedulazioni.Font,
    '                        FontStyle.Strikeout)

    '            End If

    '            TreeSchedulazioni.Nodes.Add(
    '                nodoPiano)

    '            For Each fase As ClassFase In piano.Fasi

    '                Dim nodoFase As New TreeNode With {
    '                    .Name = fase.CodiceFase,
    '                    .Text = fase.CodiceFase,
    '                    .Tag = fase
    '                }

    '                If fase.Stato = Enumerazioni.CANCELLATO Then

    '                    nodoFase.ForeColor = Color.Red

    '                    nodoFase.NodeFont =
    '                        New Font(
    '                            TreeSchedulazioni.Font,
    '                            FontStyle.Strikeout)

    '                End If

    '                nodoPiano.Nodes.Add(
    '                    nodoFase)

    '            Next

    '        Next

    '        TreeSchedulazioni.CollapseAll()

    '    Finally

    '        TreeSchedulazioni.EndUpdate()

    '    End Try

    'End Sub

#End Region

#Region "Selezione Nodo"
    Private Sub TreeSchedulazioni_AfterSelect(
    sender As Object,
    e As TreeViewEventArgs) _
    Handles TreeSchedulazioni.AfterSelect

        If e.Node Is Nothing Then Exit Sub

        If e.Node.Tag Is Nothing Then Exit Sub

        If TypeOf e.Node.Tag Is ClassPiano Then

            VisualizzaPiano(
            DirectCast(e.Node.Tag, ClassPiano))

        ElseIf TypeOf e.Node.Tag Is ClassFase Then

            VisualizzaFase(
            DirectCast(e.Node.Tag, ClassFase))

        ElseIf TypeOf e.Node.Tag Is String Then

            VisualizzaProgetto(
            DirectCast(e.Node.Tag, String))

        End If

    End Sub

    Private Sub VisualizzaProgetto(
    nomeProgetto As String)

        PulisciGrid()

        Dim numeroPiani As Integer = 0
        Dim numeroFasi As Integer = 0

        For Each piano As ClassPiano In _scheduler.Piani

            Dim progetto As String =
            If(piano.Progetto, "").Trim()

            If progetto = "" Then
                progetto = "(Senza progetto)"
            End If

            If String.Equals(
            progetto,
            nomeProgetto,
            StringComparison.OrdinalIgnoreCase) Then

                numeroPiani += 1

                numeroFasi += piano.Fasi.Count

            End If

        Next

        dgvDettaglio.Rows.Add(
        "Tipo",
        "PROGETTO")

        dgvDettaglio.Rows.Add(
        "Nome Progetto",
        nomeProgetto)

        dgvDettaglio.Rows.Add(
        "Numero Piani",
        numeroPiani)

        dgvDettaglio.Rows.Add(
        "Numero Fasi",
        numeroFasi)

    End Sub

    'Private Sub TreeSchedulazioni_AfterSelect(
    '    sender As Object,
    '    e As TreeViewEventArgs) _
    '    Handles TreeSchedulazioni.AfterSelect

    '    If e.Node Is Nothing Then Exit Sub

    '    If e.Node.Tag Is Nothing Then Exit Sub

    '    If TypeOf e.Node.Tag Is ClassPiano Then

    '        VisualizzaPiano(
    '            DirectCast(
    '                e.Node.Tag,
    '                ClassPiano))

    '    ElseIf TypeOf e.Node.Tag Is ClassFase Then

    '        VisualizzaFase(
    '            DirectCast(
    '                e.Node.Tag,
    '                ClassFase))

    '    End If

    'End Sub

#End Region

#Region "Grid"

    Private Sub ConfiguraGrid()

        With dgvDettaglio

            .Columns.Clear()

            .Rows.Clear()

            .AllowUserToAddRows = False

            .AllowUserToDeleteRows = False

            .AllowUserToResizeRows = False

            .ReadOnly = True

            .RowHeadersVisible = False

            .AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill

            .Columns.Add(
                "Campo",
                "Campo")

            .Columns.Add(
                "Valore",
                "Valore")

        End With

    End Sub

    Private Sub PulisciGrid()

        dgvDettaglio.Rows.Clear()

    End Sub

#End Region

#Region "Visualizza Piano"

    Private Sub VisualizzaPiano(
        piano As ClassPiano)

        PulisciGrid()

        dgvDettaglio.Rows.Add(
            "Tipo",
            "PIANO")

        dgvDettaglio.Rows.Add(
            "Codice Piano",
            piano.CodicePiano)

        dgvDettaglio.Rows.Add(
            "Referente",
            piano.Referente)

        dgvDettaglio.Rows.Add(
            "Descrizione",
            piano.DescrizionePiano)

        dgvDettaglio.Rows.Add(
            "Schedule",
            piano.Schedule)

        dgvDettaglio.Rows.Add(
            "Orario",
            piano.Orario)

        dgvDettaglio.Rows.Add(
            "Progetto",
            piano.Progetto)

        dgvDettaglio.Rows.Add(
            "Stato",
            piano.Stato.ToString)

        dgvDettaglio.Rows.Add(
            "Note",
            piano.Note.ToString)

        dgvDettaglio.Rows.Add(
            "Creato Da",
            piano.CreatoDa)

        dgvDettaglio.Rows.Add(
            "Data Creazione",
            piano.DataCreazione)

        dgvDettaglio.Rows.Add(
            "Modificato Da",
            piano.ModificatoDa)

        dgvDettaglio.Rows.Add(
            "Ultima Modifica",
            piano.DataUltimaModifica)

        dgvDettaglio.Rows.Add(
            "Numero Fasi",
            piano.Fasi.Count)

    End Sub

#End Region

#Region "Visualizza Fase"

    Private Sub VisualizzaFase(
        fase As ClassFase)

        PulisciGrid()

        dgvDettaglio.Rows.Add(
            "Tipo",
            "FASE")

        dgvDettaglio.Rows.Add(
            "Codice Piano",
            fase.CodicePiano)

        dgvDettaglio.Rows.Add(
            "Codice Fase",
            fase.CodiceFase)

        dgvDettaglio.Rows.Add(
            "Fase Precedente",
            fase.FasePrec)

        dgvDettaglio.Rows.Add(
            "Descrizione",
            fase.Descrizione)

        dgvDettaglio.Rows.Add(
            "Stato",
            fase.Stato.ToString)

        dgvDettaglio.Rows.Add(
            "Creato Da",
            fase.CreatoDa)

        dgvDettaglio.Rows.Add(
            "Data Creazione",
            fase.DataCreazione)

        dgvDettaglio.Rows.Add(
            "Modificato Da",
            fase.ModificatoDa)

        dgvDettaglio.Rows.Add(
            "Ultima Modifica",
            fase.DataUltimaModifica)

    End Sub

#End Region

#Region "Refresh"

    Private Sub RefreshScheduler()

        ModScheduler.Scheduler =
            ModScheduler.Carica()

        _scheduler =
            ModScheduler.Scheduler

        CaricaTree()

    End Sub

#End Region

#Region "Operazioni"

    Public Sub NuovoPiano(
        codice As String,
        referente As String,
        descrizione As String,
        schedule As String,
        orario As String,
        progetto As String,
        note As String)

        ModScheduler.NuovoPiano(
            codice,
            referente,
            descrizione,
            schedule,
            orario,
            progetto,
            note)

        RefreshScheduler()

    End Sub

    Public Sub NuovaFase(
        codicePiano As String,
        codiceFase As String,
        fasePrec As String,
        descrizione As String)

        ModScheduler.NuovaFase(
            codicePiano,
            codiceFase,
            fasePrec,
            descrizione)

        RefreshScheduler()

    End Sub

    Private Sub mnuNuovaFase_Click(
    sender As Object,
    e As EventArgs)

        If TreeSchedulazioni.SelectedNode Is Nothing Then Exit Sub

        If Not TypeOf TreeSchedulazioni.SelectedNode.Tag Is ClassPiano Then Exit Sub

        Dim piano =
        DirectCast(
            TreeSchedulazioni.SelectedNode.Tag,
            ClassPiano)

        Using frm As New FrmFase

            If frm.ShowDialog() = DialogResult.OK Then

                ModScheduler.NuovaFase(
                piano.CodicePiano.ToUpper,
                frm.Fase.CodiceFase.ToUpper,
                frm.Fase.FasePrec.ToUpper,
                frm.Fase.Descrizione)

                RefreshScheduler()

            End If

        End Using

    End Sub

    Private Sub mnuModificaFase_Click(
    sender As Object,
    e As EventArgs)

        If TreeSchedulazioni.SelectedNode Is Nothing Then Exit Sub

        If Not TypeOf TreeSchedulazioni.SelectedNode.Tag Is ClassFase Then Exit Sub

        Dim fase =
            DirectCast(
                TreeSchedulazioni.SelectedNode.Tag,
                ClassFase)

        Using frm As New FrmFase

            frm.Fase = fase

            If frm.ShowDialog() = DialogResult.OK Then

                fase.FasePrec =
                    frm.Fase.FasePrec.ToUpper

                fase.Descrizione =
                    frm.Fase.Descrizione

                ModScheduler.ModificaFase(
                    fase)

                RefreshScheduler()

            End If

        End Using

    End Sub

    Private Sub txtRicerca_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRicerca.KeyDown
        Try


            If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Tab Then
                CercaSchedulazioni(txtRicerca.Text.Trim())
            End If
        Catch ex As Exception
            FrmTree.logger.Error("frmscheduler.txtricerca_KeyDown() - " & ex.Message)
        End Try
    End Sub






#End Region

End Class