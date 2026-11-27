Imports System.IO
Imports System.Xml
Public Class frmUtentiXML
    Inherits FormPersistente


    ''' <summary>
    ''' recupera tutti gli utenti dal file XML e li restituisce come una lista di oggetti ClassUtente
    ''' </summary>
    ''' <param name="nomeFile">percorso completo xml che contiene utenti</param>
    ''' <returns></returns>
    Public Function LeggiTuttiUtenti(ByVal nomeFile As String) As List(Of ClassUtente)

        Dim lista As New List(Of ClassUtente)

        If Not File.Exists(nomeFile) Then
            Return lista
        End If

        Dim doc As New XmlDocument()
        doc.Load(nomeFile)

        For Each nodo As XmlNode In doc.DocumentElement.SelectNodes("Utente")

            Dim utente As New ClassUtente(
            GetValoreNodo(nodo, "NomeUtente"),
            GetValoreNodo(nodo, "DominioUtente"),
            GetValoreNodo(nodo, "NomePC"),
            GetValoreNodo(nodo, "IP"),
            GetValoreNodo(nodo, "MacAddress"),
            DateTime.Parse(GetValoreNodo(nodo, "DataUltimoLog")))

            lista.Add(utente)

        Next

        Return lista

    End Function
    ''' <summary>
    ''' legge il valore di un nodo figlio specifico di un nodo genitore e lo restituisce come stringa. Se il nodo non esiste, restituisce una stringa vuota.
    ''' </summary>
    ''' <param name="parent"></param>
    ''' <param name="nomeNodo"></param>
    ''' <returns></returns>
    Private Function GetValoreNodo(ByVal parent As XmlNode,
                                      ByVal nomeNodo As String) As String

        Dim nodo As XmlNode

        nodo = parent.SelectSingleNode(nomeNodo)

        If nodo Is Nothing Then
            Return ""
        Else
            Return nodo.InnerText
        End If

    End Function
    ''' <summary>
    ''' legge tutti gli utenti dal file XML e li carica in una griglia dati (DataGridView)
    ''' </summary>
    ''' <param name="nomeFile">percorso completo xml che contiene utenti</param>
    Private Sub CaricaUtentiInGriglia(ByVal nomeFile As String)

        Dim dt As New DataTable

        dt.Columns.Add("NomeUtente")
        dt.Columns.Add("DominioUtente")
        dt.Columns.Add("NomePC")
        dt.Columns.Add("IP")
        dt.Columns.Add("MacAddress")
        dt.Columns.Add("DataUltimoLog")

        Dim lista As List(Of ClassUtente)

        lista = LeggiTuttiUtenti(nomeFile)

        'scorre la lista di utenti e aggiunge ogni utente come una nuova riga nella tabella dati

        For Each u As ClassUtente In lista

            dt.Rows.Add(
            u.NomeUtente,
            u.DominioUtente,
            u.NomePC,
            u.IP,
            u.MacAddress,
            u.DataUltimoLog.ToString("dd/MM/yyyy HH:mm:ss"))

        Next

        DataGridView1.DataSource = dt

    End Sub
    ''' <summary>
    ''' sul load del form, legge il percorso del file XML dal MDIParent1 e carica gli utenti in griglia. Gestisce eventuali eccezioni legate al file XML e mostra messaggi di errore appropriati.
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim fileXML As String = MDIParent1.filePC.FileName
        Try

            'carica gli utenti in griglia dal file XML
            CaricaUtentiInGriglia(fileXML)

        Catch ex As FileNotFoundException

            MessageBox.Show(
            "File XML non trovato:" & vbCrLf & fileXML,
            "Errore",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning)

        Catch ex As DirectoryNotFoundException

            MessageBox.Show(
            "Cartella non raggiungibile:" & vbCrLf & fileXML,
            "Errore",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning)

        Catch ex As UnauthorizedAccessException

            MessageBox.Show(
            "Accesso negato al file XML." & vbCrLf & ex.Message,
            "Errore",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

        Catch ex As Xml.XmlException

            MessageBox.Show(
            "Il file XML è corrotto o non valido." & vbCrLf & ex.Message,
            "Errore",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

        Catch ex As IO.IOException

            MessageBox.Show(
            "Impossibile accedere al file XML." & vbCrLf & ex.Message,
            "Errore",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

        Catch ex As Exception

            MessageBox.Show(
            "Errore imprevisto." & vbCrLf & ex.Message,
            "Errore",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Visible = False
    End Sub
End Class