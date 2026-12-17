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

        'crea una nuova lista di oggetti ClassUtente per memorizzare gli utenti letti dal file XML
        Dim lista As New List(Of ClassUtente)
        'se il file XML non esiste, restituisce la lista vuota
        If Not File.Exists(nomeFile) Then
            Return lista
        End If
        'crea un nuovo oggetto XmlDocument per caricare il file XML
        Dim doc As New XmlDocument()
        doc.Load(nomeFile)
        'per ogni nodo "Utente" nel documento XML, crea un nuovo oggetto ClassUtente
        'con i valori dei nodi figli e lo aggiunge alla lista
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
        'ritorna la lista di oggetti ClassUtente letti dal file XML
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
        'creazione di un oggetto XmlNode per memorizzare il nodo figlio selezionato
        Dim nodo As XmlNode
        'utilizzo del metodo SelectSingleNode per selezionare il nodo figlio con il nome specificato
        nodo = parent.SelectSingleNode(nomeNodo)
        'se il nodo figlio esiste, restituisce il suo valore come stringa, altrimenti restituisce una stringa vuota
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
        'crea le colonne della tabella dati corrispondenti ai campi degli utenti
        dt.Columns.Add("NomeUtente")
        dt.Columns.Add("DominioUtente")
        dt.Columns.Add("NomePC")
        dt.Columns.Add("IP")
        dt.Columns.Add("MacAddress")
        dt.Columns.Add("DataUltimoLog")

        'crea una lista di oggetti ClassUtente 
        Dim lista As List(Of ClassUtente)
        'legge tutti gli utenti dal file XML e li assegna alla lista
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

        'restituisce la tabella dati come origine dati della griglia dati (DataGridView)
        DataGridView1.DataSource = dt

    End Sub
    ''' <summary>
    ''' sul load del form, legge il percorso del file XML dal MDIParent1 e carica gli utenti in griglia. 
    ''' Gestisce eventuali eccezioni legate al file XML e mostra messaggi di errore appropriati.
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
    ''' <summary>
    ''' chiude il form al click del tasto chiudi
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub BtnChiudi_Click(sender As Object, e As EventArgs) Handles BtnChiudi.Click
        Me.Visible = False
    End Sub
End Class