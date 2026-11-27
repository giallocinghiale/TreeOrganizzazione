Public Class ScegliData



    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        MDIParent1.gstrDataRiferimentoC = Format((DateTimePicker1.Value), ("yyyyMMdd")) + "000000"
        MDIParent1.gstrDataRiferimentoA = Format((DateTimePicker1.Value), ("yyyyMMdd")) + "999999"
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub
    Private Function ToDateTime(ByVal dataYyyyMmDd _
            As String) As DateTime
        Dim myCultureInfo As _
            New System.Globalization.CultureInfo("it-IT", True)
        Dim formato As String = "yyyyMMdd"
        Return System.DateTime.ParseExact(dataYyyyMmDd, _
            formato, myCultureInfo)
    End Function


    Private Sub ScegliData_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' setta data all'ultima selezionata
        DateTimePicker1.Value = ToDateTime(Mid(MDIParent1.gstrDataRiferimentoC, 1, 8))

    End Sub
End Class
