Public Class frmGestioneServer



    Private Sub BtnServizi_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnServizi.Click
        'frmServizi.Show()
        FrmElementiGestServ.RefreshTabella("SER")
    End Sub

    Private Sub BtnServer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnServer.Click
        'FrmServer.Show()
        FrmElementiGestServ.RefreshTabella("SRV")
    End Sub


    Private Sub BtnAmbienti_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAmbienti.Click
        'frmAmbienti.Show()
        FrmElementiGestServ.RefreshTabella("AMB")
    End Sub


    Private Sub BtnCaratteristiche_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCaratteristiche.Click
        'frmCaratteristiche.Show()
        FrmElementiGestServ.RefreshTabella("CAR")
    End Sub


    Private Sub Btn_JServiziAmbienti_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_JServiziAmbienti.Click
        frmJoin.RefreshTabella("SER", "AMB")

    End Sub

    Private Sub Btn_JServerCaratteristiche_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_JServerCaratteristiche.Click
        frmJoin.RefreshTabella("SRV", "CAR")
    End Sub


    Private Sub Btn_ambser_srv_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ambser_srv.Click
        'ARK_J_AmbienteServizio_Server
        FrmJoin.RefreshTabella("AMBSER", "SRV")
    End Sub

    Private Sub frmGestioneServer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FrmJoin.MdiParent = MDIParent1
        FrmElementiGestServ.MdiParent = MDIParent1
    End Sub
End Class