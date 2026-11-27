Imports log4net.Repository.Hierarchy

Public Class frmPwdOracle
    Inherits FormPersistente
    ''' <summary>
    ''' al click sul pulsante Salva, salva la password in memoria e nell'XML
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub btnSalvaPWD_Click(sender As Object, e As EventArgs) Handles btnSalvaPWD.Click
        Try
            'Verifica che il campo password non sia vuoto e nel caso lo segnala con un messaggio di avviso
            If String.IsNullOrWhiteSpace(txtPassword.Text) Then
                MessageBox.Show("Inserire una password.", "Attenzione",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim filexml As New LocalXML

            'Memorizza la password in memoria
            MDIParent1.gOracleDWHPWD = txtPassword.Text

            'Salva la password criptata nell'XML
            filexml.ScriviPasswordSuXml(
                MDIParent1.gPathXMLFileoraPWD,
                txtPassword.Text)

            MessageBox.Show("Password salvata correttamente.",
                            "OK",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

            'rilegge la password dall'XML per confermare che sia stata salvata correttamente
            MDIParent1.gOracleDWHPWD = filexml.LeggiPasswordDaXml(MDIParent1.gPathXMLFileoraPWD)
            VerificaPresenzaFilePWD()

        Catch ex As Exception
            MessageBox.Show("Errore durante il salvataggio: " & ex.Message,
                            "Errore",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub
    ''' <summary>
    ''' al click sul pulsante Test, verifica la connessione a Oracle usando la password salvata
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnTest.Click
        Try
            Dim filexml As New LocalXML
            MDIParent1.gOracleDWHPWD = filexml.LeggiPasswordDaXml(MDIParent1.gPathXMLFileoraPWD)
            VerificaPresenzaFilePWD()
            If OracleToXML.TestaConnection() Then
                MessageBox.Show("Connessione Oracle OK",
                                "Test Connessione",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
            Else
                MessageBox.Show("Errore di connessione Oracle",
                                "Test Connessione",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
            End If


        Catch ex As Exception
            FrmTree.logger.Error("frmPwdOracle() Test Connessione Errore: " & ex.Message)
            MessageBox.Show("Errore: " & ex.Message,
                            "Test Connessione",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try

    End Sub
    ''' <summary>
    ''' verifica la presenza del file XML contenente la password e aggiorna l'etichetta Label2 di conseguenza
    ''' </summary>
    Private Sub VerificaPresenzaFilePWD()
        Try
            'controlla esistenza file xml
            If LocalXML.EsisteXML(MDIParent1.gPathXMLFileoraPWD) Then

                Label2.Text = "File password presente"
                Label2.ForeColor = Color.Black

            Else
                Label2.Text = "File password assente"
                Label2.ForeColor = Color.Red
            End If

        Catch ex As Exception
            Label2.Text = "Errore durante recupero File "
            Label2.ForeColor = Color.Red
            FrmTree.logger.Error("VerificaPresenzaFilePWD() errore durante recupero file " & ex.Message)
        End Try

    End Sub
    ''' <summary>
    ''' all'apertura del form, verifica la presenza del file XML contenente la password
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub frmPwdOracle_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        VerificaPresenzaFilePWD()
    End Sub
    ''' <summary>
    ''' su click chiusura mette visible a false
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Visible = False
    End Sub
End Class