Imports System.IO
Imports System.Xml
''' <summary>
''' classe per la gestione degli utenti in un file XML. 
''' Fornisce metodi per salvare o aggiornare le informazioni di un utente e 
''' per leggere le informazioni di un utente dal file XML.
''' </summary>
Public Class GestioneUtentiXML

    Public Shared Sub SalvaOAggiornaUtente(ByVal nomeFile As String,
                                           ByVal utente As ClassUtente)

        Dim doc As New XmlDocument()

        ' Se il file non esiste oppure è vuoto lo crea
        If Not File.Exists(nomeFile) OrElse New FileInfo(nomeFile).Length = 0 Then
            'crea un nuovo documento XML con la dichiarazione XML e il nodo radice "Utenti"
            Dim dichiarazione As XmlDeclaration
            dichiarazione = doc.CreateXmlDeclaration("1.0", "utf-8", Nothing)
            'aggiunge la dichiarazione XML al documento
            doc.AppendChild(dichiarazione)
            'crea il nodo radice "Utenti" e lo aggiunge al documento
            Dim root As XmlElement
            root = doc.CreateElement("Utenti")
            'aggiunge il nodo radice al documento
            doc.AppendChild(root)

        Else
            'carica il documento XML esistente dal file
            doc.Load(nomeFile)
            'se il documento non ha un nodo radice, crea il nodo radice "Utenti"
            If doc.DocumentElement Is Nothing Then
                Dim root As XmlElement
                root = doc.CreateElement("Utenti")
                doc.AppendChild(root)
            End If

        End If

        Dim nodoUtente As XmlNode = Nothing
        'per ogni nodo "Utente" nel documento XML, confronta il nome dell'utente con quello passato come parametro.
        For Each nodo As XmlNode In doc.DocumentElement.SelectNodes("Utente")

            Dim nomeNodo As XmlNode = nodo.SelectSingleNode("NomeUtente")
            'se il nodo "NomeUtente" esiste, confronta il suo valore con il nome dell'utente passato come parametro.
            If nomeNodo IsNot Nothing Then

                If String.Compare(nomeNodo.InnerText.Trim,
                                  utente.NomeUtente.Trim,
                                  True) = 0 Then

                    nodoUtente = nodo
                    Exit For

                End If

            End If

        Next

        ' Utente non trovato -> crea nuovo nodo
        If nodoUtente Is Nothing Then

            nodoUtente = doc.CreateElement("Utente")
            doc.DocumentElement.AppendChild(nodoUtente)

        End If

        ' Aggiorna i valori dei nodi dell'utente con i dati forniti. Se un nodo non esiste, lo crea.
        ImpostaValoreNodo(doc, nodoUtente, "NomeUtente", utente.NomeUtente)
        ImpostaValoreNodo(doc, nodoUtente, "DominioUtente", utente.DominioUtente)
        ImpostaValoreNodo(doc, nodoUtente, "NomePC", utente.NomePC)
        ImpostaValoreNodo(doc, nodoUtente, "IP", utente.IP)
        ImpostaValoreNodo(doc, nodoUtente, "MacAddress", utente.MacAddress)
        ImpostaValoreNodo(doc, nodoUtente, "DataUltimoLog", utente.DataUltimoLog.ToString("yyyy-MM-dd HH:mm:ss"))

        doc.Save(nomeFile)

    End Sub
    ''' <summary>
    ''' imposta il valore di un nodo XML. Se il nodo non esiste, lo crea e lo aggiunge al nodo padre.
    ''' </summary>
    ''' <param name="doc"></param>
    ''' <param name="parent"></param>
    ''' <param name="nomeNodo"></param>
    ''' <param name="valore"></param>
    Private Shared Sub ImpostaValoreNodo(ByVal doc As XmlDocument,
                                         ByVal parent As XmlNode,
                                         ByVal nomeNodo As String,
                                         ByVal valore As String)

        Dim nodo As XmlNode
        'cerca il nodo con il nome specificato all'interno del nodo padre
        nodo = parent.SelectSingleNode(nomeNodo)
        'se il nodo non esiste, lo crea e lo aggiunge al nodo padre
        If nodo Is Nothing Then

            nodo = doc.CreateElement(nomeNodo)
            parent.AppendChild(nodo)

        End If

        nodo.InnerText = valore

    End Sub
    ''' <summary>
    ''' legge le informazioni di un utente dal file XML. Se l'utente non viene trovato, restituisce Nothing.
    ''' </summary>
    ''' <param name="nomeFile">nome e percorso del file xml </param>
    ''' <param name="nomeUtente">utente da cercare</param>
    ''' <returns></returns>
    Public Shared Function LeggiUtente(ByVal nomeFile As String,
                                       ByVal nomeUtente As String) As ClassUtente
        'se il file non esiste restituisce Nothing
        If Not File.Exists(nomeFile) Then
            Return Nothing
        End If

        Dim doc As New XmlDocument()
        'carica il file xml
        doc.Load(nomeFile)
        'per ogni nodo "Utente" nel file xml, confronta il nome dell'utente con quello passato come parametro.
        For Each nodo As XmlNode In doc.DocumentElement.SelectNodes("Utente")

            Dim nomeNodo As XmlNode = nodo.SelectSingleNode("NomeUtente")

            If nomeNodo IsNot Nothing Then

                If String.Compare(nomeNodo.InnerText.Trim,
                                  nomeUtente.Trim,
                                  True) = 0 Then

                    Return New ClassUtente(
                        GetValoreNodo(nodo, "NomeUtente"),
                        GetValoreNodo(nodo, "DominioUtente"),
                        GetValoreNodo(nodo, "NomePC"),
                        GetValoreNodo(nodo, "IP"),
                        GetValoreNodo(nodo, "MacAddress"),
                        DateTime.Parse(GetValoreNodo(nodo, "DataUltimoLog")))

                End If

            End If

        Next

        Return Nothing

    End Function
    ''' <summary>
    ''' ritorna il valore di un nodo XML. Se il nodo non esiste, restituisce una stringa vuota.
    ''' </summary>
    ''' <param name="parent"></param>
    ''' <param name="nomeNodo"></param>
    ''' <returns></returns>
    Private Shared Function GetValoreNodo(ByVal parent As XmlNode,
                                          ByVal nomeNodo As String) As String

        Dim nodo As XmlNode

        nodo = parent.SelectSingleNode(nomeNodo)

        If nodo Is Nothing Then
            Return ""
        Else
            Return nodo.InnerText
        End If

    End Function

End Class