Imports System.Reflection

Public Class frmCreateModify

    Private ModOrSaveorDelete As String


    Public Sub ModifyOggettoClasse(ByVal OggettoClasse As System.Object, ByRef TipoModifica As String)
        Dim fi() As FieldInfo
        Dim campo As FieldInfo
        Dim ty As Type = OggettoClasse.GetType
        Dim newbox As System.Windows.Forms.TextBox
        Dim newlabel As System.Windows.Forms.Label
        Dim i As Integer = 0

        ModOrSaveOrDelete = TipoModifica

        AggiornaIP.Visible = False




        Select Case ModOrSaveorDelete

            Case "M"
                Me.Text = "Modifica"
                btnSalva.Text = "Salva Modifiche ed Esci"
            Case "S"
                Me.Text = "Nuovo"
                btnSalva.Text = "Salva Nuovo ed Esci"
            Case "D"
                Me.Text = "Cancella"
                btnSalva.Text = "Cancella Elemento ed Esci"
        End Select













        fi = ty.GetFields(BindingFlags.NonPublic Or BindingFlags.Instance Or BindingFlags.Public Or BindingFlags.Static)



        For Each campo In fi


            newlabel = New System.Windows.Forms.Label With {
                .Top = 30 + (i * 30),
                .Name = "lblName" & campo.Name,
                .Left = 30,
                .Text = campo.Name
            }
            Me.Panel1.Controls.Add(newlabel)

            '-----------------------------------------------------------
            newbox = New System.Windows.Forms.TextBox With {
                .Enabled = Not (campo.Name.Equals("_Tabella") Or campo.Name.Equals("_TabKey") Or campo.Name.Contains("Id") Or campo.Name.Contains("Aggior") Or campo.Name.Contains("User") Or (ModOrSaveorDelete = "D")),
                .Top = 30 + (i * 30),
                .Name = "tbxName" & campo.Name,
                .Left = 250,
                .Width = 250,
                .Text = campo.GetValue(OggettoClasse).ToString
            }
            Me.Panel1.Controls.Add(newbox)

            If campo.Name.Equals("_Tabella") Then
                If campo.GetValue(OggettoClasse).ToString = "ARK_Server" Then
                    AggiornaIP.Visible = True

                End If

            End If



            'MsgBox(campo.Name & " = " & campo.GetValue(OggettoClasse).ToString)
            i += 1
        Next

        Me.ShowDialog()

    End Sub


    Private Sub BtnSalva_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalva.Click
        Dim strTabella As String = ""
        Dim strCampoID As String = ""
        Dim strValoreID As String = ""
        Dim strCampoUser As String = ""
        Dim strCampoAggior As String = ""
        Dim strUpdate As String = ""
        Dim strSet As String
        Dim strCampiIns As String = ""
        Dim strValori As String = ""
        Dim ctrl As Control
        Dim ilog As Integer
        strSet = ""
        Try


            For Each ctrl In Me.Panel1.Controls
                If (ctrl.GetType() Is GetType(System.Windows.Forms.TextBox)) Then
                    If ctrl.Name.Contains("_TabKey") Then
                        strCampoID = ctrl.Text
                    End If
                    If ctrl.Name.Contains("User") Then
                        strCampoUser = ctrl.Name.ToString.Replace("tbxName_", "")
                    End If
                    If ctrl.Name.Contains("Aggior") Then
                        strCampoAggior = ctrl.Name.ToString.Replace("tbxName_", "")
                    End If
                    If ctrl.Name.Contains("_Tabella") Then
                        strTabella = ctrl.Text.ToString
                    End If
                    If Not (ctrl.Name.Contains("_Tabella") Or ctrl.Name.Contains("_TabKey") Or ctrl.Name.Contains("Id") Or ctrl.Name.Contains("Aggior") Or ctrl.Name.Contains("User")) Then
                        If strSet = "" Then
                            strSet = ctrl.Name.Replace("tbxName_", "") & " = '" & ctrl.Text & "'"
                            strCampiIns = ctrl.Name.Replace("tbxName_", "")
                            strValori = "'" & ctrl.Text & "'"
                        Else
                            strSet = strSet & " , " & ctrl.Name.Replace("tbxName_", "") & " = '" & ctrl.Text & "'"
                            strCampiIns = strCampiIns & ", " & ctrl.Name.Replace("tbxName_", "")
                            strValori = strValori & "," & "'" & ctrl.Text & "'"
                        End If
                    End If

                End If
            Next

            For Each ctrl In Me.Panel1.Controls
                If (ctrl.GetType() Is GetType(System.Windows.Forms.TextBox)) Then
                    If ctrl.Name.Contains(strCampoID) Then
                        strValoreID = ctrl.Text
                    End If
                End If
            Next







            strSet = IIf(strSet > "", strSet & ", ", "") & strCampoUser & " = " & MDIParent1.gCURRENTUSER & ", " & strCampoAggior & " = getdate()"
            strCampiIns = strCampiIns & "," & strCampoUser & ", " & strCampoAggior
            strValori = strValori & "," & MDIParent1.gCURRENTUSER & ", getdate()"

            Select Case ModOrSaveorDelete
                Case "M"
                    strUpdate = SQL_UPDATE & "sphera_bper.dbo." & strTabella & " set " & strSet & SQL_WHERE & strCampoID & " = " & strValoreID
                Case "S"
                    strUpdate = SQL_INSERT_INTO & "sphera_bper.dbo." & strTabella & "(" & strCampiIns & ") values (" & strValori & ")"
                Case "D"
                    strUpdate = SQL_DELETE & SQL_FROM & "sphera_bper.dbo." & strTabella & SQL_WHERE & strCampoID & " = " & strValoreID
            End Select

            FrmTree.Sql.Apri()
            FrmTree.Sql.Execute(strUpdate, ILog)
            If ilog = -547 Then
                MsgBox("IMPOSSIBILE rimuovere il record. Ha collegamenti su altre tabelle.")
            End If
            If ilog = -1 Then
                MsgBox("Campi testo troppo lunghi.")
            End If
            FrmTree.Sql.Chiudi()
            Me.Panel1.Controls.Clear()

            Me.Close()
        Catch ex As Exception
            MsgBox(ex.StackTrace & "  " & ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Panel1.Controls.Clear()

        Me.Close()
    End Sub

    Private Function IPdaDNS(sDNS As String) As String
        Dim sIP As String
        Try
            sIP = System.Net.Dns.GetHostAddresses(sDNS.Trim)(0).ToString
            IPdaDNS = sIP
        Catch ex As Exception
            MsgBox("Errore durante recupero ip da nome server " & Err.Number & " " & Err.Description)
            IPdaDNS = "mancante"

        End Try
    End Function

    Private Sub AggiornaIP_Click(sender As Object, e As EventArgs) Handles AggiornaIP.Click
        Dim sIP As String
        sIP = "mancante"
        For Each ctrl In Me.Panel1.Controls
            If ctrl.Name.Contains("tbxName_SRVName") Then
                sip = IPdaDNS(ctrl.text.ToString)
            End If
        Next
        For Each ctrl In Me.Panel1.Controls
            If ctrl.Name.Contains("tbxName_SRVIp") Then
                ctrl.text = sIP
            End If
        Next
    End Sub
End Class