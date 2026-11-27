Public Class FrmElementiGestServ
    Private strOggettoAbbrev As String
    Private strOggettoCaption As String
    Private OggettoScelto As Object


    Public Sub RefreshTabella(ByVal parStrAbbrevOggetto As String) ''ByVal sColonnaOrd As String, ByVal sOrderby As String)

        Dim source1 As New BindingSource()

        DataGridView1.DataSource = Nothing

        FrmTree.CollegaDB(MDIParent1.intDBScelto)
        strOggettoAbbrev = parStrAbbrevOggetto

        'Select Case strOggettoAbbrev
        '    Case "CAR"
        '        CaricamentoListe.CaricaCaratteristiche()
        '        ''          source1.DataSource = lNodoCAR
        '        OggettoScelto = lNodoCAR
        '        strOggettoCaption = "CARATTERISTICHE"
        '    Case "SER"
        '        CaricamentoListe.CaricaServizi()
        '        ''            source1.DataSource = lNodoSER
        '        OggettoScelto = lNodoSER
        '        strOggettoCaption = "SERVIZI"
        '    Case "SRV"
        '        CaricamentoListe.CaricaServer()
        '        ''              source1.DataSource = lNodoSRV
        '        OggettoScelto = lNodoSRV
        '        strOggettoCaption = "SERVER"

        '    Case "AMB"
        '        CaricamentoListe.CaricaAmbienti()
        '        ''                source1.DataSource = lNodoAMB
        '        OggettoScelto = lNodoAMB
        '        strOggettoCaption = "AMBIENTI"

        'End Select

        source1.DataSource = OggettoScelto

        DataGridView1.DataSource = source1

        DataGridView1.Refresh()
        Me.Visible = True
        Me.Text = strOggettoCaption

    End Sub



    Private Sub FrmServer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        '' PrivcolOrderby = "RPRid"
        ''PrivsOrderby = "desc"
        'RefreshTabella() ''PrivcolOrderby, PrivsOrderby)

        'Me.Top = 0
        'Me.Left = 0
        'Me.Width = MDIParent1.Width - 30
    End Sub

    Private Sub CancellazioneLogicaOggetto(ByRef OggettoScelto As Object)
        frmCreateModify.ModifyOggettoClasse(OggettoScelto, "D")
        RefreshTabella(strOggettoAbbrev)
    End Sub



    Private Sub ModificaOggetto(ByRef OggettoScelto As Object)
        frmCreateModify.ModifyOggettoClasse(OggettoScelto, "M")
        RefreshTabella(strOggettoAbbrev)
    End Sub

    Private Sub InserisciNuovoOggetto(ByRef OggettoScelto As Object)
        frmCreateModify.ModifyOggettoClasse(OggettoScelto, "S")
        RefreshTabella(strOggettoAbbrev)
    End Sub


    Private Sub ModificaToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ModificaToolStripMenuItem.Click


        Dim strSelezionato As String
        Dim cToModify As New Object

        strSelezionato = DataGridView1.CurrentRow.Cells(0).Value.ToString

        'Select Case strOggettoAbbrev
        '    Case "CAR"
        '        cToModify = lNodoCAR.Find(Function(p) p.CARId = strSelezionato)
        '    Case "SER"
        '        cToModify = lNodoSER.Find(Function(p) p.SERid = strSelezionato)
        '    Case "SRV"
        '        cToModify = lNodoSRV.Find(Function(p) p.SRVid = strSelezionato)
        '    Case "AMB"
        '        cToModify = lNodoAMB.Find(Function(p) p.AMBId = strSelezionato)
        '    Case Else

        'End Select


        Call ModificaOggetto(cToModify)


    End Sub

    Private Sub NuovoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NuovoToolStripMenuItem.Click
        Dim cToNew As New Object

        'Select Case strOggettoAbbrev
        '    Case "CAR"
        '        cToNew = New ClassCaratteristica(-1, "", "", Now, MDIParent1.gCURRENTUSER, 1)
        '    Case "SER"
        '        cToNew = New ClassServizio(-1, "", "", Now, MDIParent1.gCURRENTUSER)
        '    Case "SRV"
        '        cToNew = New ClassServer(-1, "", "", "", Now, MDIParent1.gCURRENTUSER)
        '    Case "AMB"
        '        cToNew = New ClassAmbiente(-1, "", "", Now, MDIParent1.gCURRENTUSER)

        'End Select



        InserisciNuovoOggetto(cToNew)


    End Sub

    Private Sub CancellaSelezioneToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CancellaSelezioneToolStripMenuItem.Click

        Dim strSelezionato As String
        Dim cToDel As New Object

        strSelezionato = DataGridView1.CurrentRow.Cells(0).Value.ToString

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

        CancellazioneLogicaOggetto(cToDel)

    End Sub




End Class