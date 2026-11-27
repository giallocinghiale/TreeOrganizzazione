Imports System.IO
Imports System.Runtime.InteropServices.WindowsRuntime
Imports System.Xml.Linq
Imports log4net.Repository.Hierarchy

Public Class LocalXML
    ''' <summary>
    ''' Scrivi la password criptata in un file XML
    ''' </summary>
    ''' <param name="pathXml">percorso completo dell'xml</param>
    ''' <param name="password">password in chiaro</param>
    Public Function ScriviPasswordSuXml(pathXml As String, password As String) As Boolean
        Try
            'cripta la password prima di salvarla
            Dim pwdCriptata As String = CryptoHelper.EncryptString(password)

            Dim xml As New XElement("Root",
                New XElement("Password", pwdCriptata)
            )
            'salva la password nel file XML
            xml.Save(pathXml)
            Return True
        Catch ex As Exception

            MsgBox("Errore durante la scrittura della password su XML: " & ex.Message, MsgBoxStyle.Critical, "Errore")
            Return False
        End Try
    End Function
    ''' <summary>
    ''' legge la password criptata da un file XML e la decripta restituendola in chiaro
    ''' </summary>
    ''' <param name="pathXml">percorso completo del file XML</param>
    ''' <returns>password in chiaro</returns>
    Public Function LeggiPasswordDaXml(pathXml As String) As String
        Try


            'se il file XML non esiste, lancia un'eccezione
            If Not File.Exists(pathXml) Then
                Throw New FileNotFoundException("File XML non trovato.", pathXml)
            End If

            'altrimenti, carica il file XML e leggi la password criptata
            Dim xml As XElement = XElement.Load(pathXml)

            Dim nodoPassword As XElement = xml.Element("Password")

            If nodoPassword Is Nothing Then
                Throw New Exception("Nodo Password non trovato.")
            End If

            'ritorna la password decriptata
            Return CryptoHelper.DecryptString(nodoPassword.Value)
        Catch ex As Exception
            MsgBox("LeggiPasswordDaXML() errore durante il recupero della password per la connessione a oracle " & ex.Message, MsgBoxStyle.Critical, "Errore")
            Return ""
        End Try

    End Function
    ''' <summary>
    ''' verifica se il file XML esiste
    ''' </summary>
    ''' <param name="pathXml">percorso del file xml</param>
    ''' <returns>true se il file esiste</returns>
    Public Shared Function EsisteXML(pathXml As String) As Boolean
        Return File.Exists(pathXml)
    End Function

End Class