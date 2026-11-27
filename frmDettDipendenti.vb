Imports System.ComponentModel

Public Class FrmDettDipendenti

    Public lAbilitazioniProfili As New List(Of ClassAbilitazioniProfilo)



    'Private Sub frmDettDipendenti_Resize(sender As Object, e As System.EventArgs) Handles Me.Resize
    '    Try
    '        Me.Height = 718
    '    Catch ex As Exception
    '        frmTree.logger.Error("frmdettdipendenti.resize() - " & ex.Message)
    '    End Try
    'End Sub




    Private Sub DataGridProfilazioni_CellDoubleClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridProfilazioni.CellDoubleClick

        Dim strProfiloId As String
        Dim blLista As BindingList(Of ClassAbilitazioniProfilo)
        Try
            frmTree.logger.Info("Ingresso in frmDettDipendenti.DataGridProfilazioni")
            If frmAbilitazioniProfili.Visible = True Then
                'chiude la form dei dettdipendenti
                frmAbilitazioniProfili.Close()
            End If

            strProfiloId = DataGridProfilazioni.CurrentRow.Cells(0).Value
            frmTree.logger.Info("frmDettDipendenti.DataGridProfilazioni richiesto profilo  " & strProfiloId)
            Call CaricaListaAbilitazioniProfili(strProfiloId)

            frmAbilitazioniProfili.MdiParent = MDIParent1

            blLista = New BindingList(Of ClassAbilitazioniProfilo)(lAbilitazioniProfili)
            frmAbilitazioniProfili.DataGridView1.DataSource = blLista

            ''frmAbilitazioniProfili.Visible = True
            frmAbilitazioniProfili.Focus()
        Catch ex As Exception
            frmTree.logger.Error("frmdettdipendenti.DataGridProfilazioni_CellDoubleClick - " & ex.Message)
        End Try

    End Sub



    Private Sub CaricaListaAbilitazioniProfili(ByVal pProfiloId As String)
        Dim rs1 As System.Data.SqlClient.SqlDataReader
        Dim strsql As String
        Dim i As Integer

        Try


            frmTree.logger.Info("frmDettDipendenti.CaricaListaAbilitazioniProfile per richiesto profilo  " & pProfiloId)

            'testa la connessione
            If frmTree.Sql.TestConnessione() Then


                '   logger.Info("CaricaListaSystemUserProfile() - Test di connessione")
                'apre la connessione al db
                If frmTree.Sql.Apri() Then


                    '    logger.Info("CaricaListaSystemUserProfile() - Apertura della connessione")
                    ' se é connesso correttamente
                    If frmTree.Sql.Connesso Then
                        '      logger.Info("CaricaListaSystemUserProfile() - Connessione effettuata al db")
                        ' inizializza contatore
                        i = 1


                        '      logger.Info("CaricaListaSystemUserProfile() - inizio caricamento del systemuserprofile sulla lista ")

                        ' prepara stringa per query
                        strsql = SQL_SELECT
                        strsql &= "Id, PROFILOid, TIPOLOGIA, VALORE, MUTEX, note=isnull(Note,''), Stato, Utente, Aggiornamento"
                        strsql &= SQL_FROM & "sphera_bper.dbo.Abilitazione_Profili"
                        strsql &= SQL_WHERE & "(PROFILOid = " & pProfiloId + ")"

                        'estrae i dati su recordset
                        rs1 = frmTree.Sql.RitornaValore(strsql)
                        'azzera lista
                        lAbilitazioniProfili.Clear()

                        'per ogni record
                        While rs1.Read()
                            'aggiunge un nodo alla lista
                            lAbilitazioniProfili.Add(New ClassAbilitazioniProfilo(ID:=rs1("id"), PROFILOid:=rs1("Profiloid"), Tipologia:=rs1("tipologia"), Valore:=rs1("Valore"), Note:=rs1("note"), Stato:=rs1("stato"), Utente:=rs1("utente"), Aggiornamento:=rs1("aggiornamento")))
                        End While
                        '     logger.Info("CaricaListaSystemUserProfile() - termine caricamento del systemuserprofile sulla lista ")
                    Else
                        frmTree.logger.Info("CaricaListaAbilitazioniProfili() - Errore connessione a DB")
                    End If
                    frmTree.Sql.Chiudi()
                Else
                    frmTree.logger.Info("CaricaListaAbilitazioniProfili() - Errore collegamento a DB")
                End If
            Else
                frmTree.logger.Info("CaricaListaAbilitazioniProfili() - Errore connessione test a DB")
            End If

        Catch ex As System.IndexOutOfRangeException
            frmTree.logger.Error("CaricaListaAbilitazioniProfili() system.indexoutofrangeexception - " & ex.Message)
            MsgBox("CaricaListaAbilitazioniProfili() - " & ex.Message)
        Catch ex As SqlClient.SqlException
            frmTree.logger.Error("CaricaListaAbilitazioniProfili() - Errore durante recupero dati dal db " & ex.Message)
            MsgBox("CaricaListaAbilitazioniProfili() - Errore durante recupero dati dal db " & ex.Message)
        Catch ex As Exception
            frmTree.logger.Error("CaricaListaAbilitazioniProfili() - " & ex.Message)
            MsgBox("CaricaListaAbilitazioniProfili() - " & ex.Message)
        Finally
            frmTree.logger.Info("CaricaListaAbilitazioniProfili() - Finish")
        End Try
    End Sub





End Class