Imports System.Data.SqlClient
Imports ADODB


''' <summary>
''' classe per la gestione della connessione al Data Base e per l'esecuzione di query
''' </summary>
Public Class ClsSQL

    'dati
    Private m_Connesso As Boolean
    Private m_StringaConnessione As String
    Private m_NomeServer As String
    Private m_Utente As String
    Private m_Password As String
    Private m_Query As String
    Private m_NomeDataBase As String
    Private m_NumeroTransazioni As Int32
    Private m_TransazioneInProgress As Boolean
    Private m_TransazioneInProgressError As Boolean
    Private m_Provider As String
    Private m_Timeout As Int32
    Private m_Connessione As SqlConnection
    Private m_Comando As SqlCommand
    Private m_DataReader As SqlDataReader
    'variabili per connessione ADODB
    Private m_ADOConnection As ADODB.Connection
    Private m_RecordSet As ADODB.Recordset


#Region " Proprietà "

    Public ReadOnly Property Connessione() As SqlConnection
        Get
            'ritorna la connessione
            Return m_Connessione
        End Get
    End Property
    Public Property Connesso() As Boolean
        Get
            'ritorna se è connesso al server

            Return m_Connesso
        End Get
        Set(ByVal Value As Boolean)
            'setta se è connesso

            'se il valore è cambiato ...
            If (m_Connesso <> Value) Then
                'setta che è connesso
                m_Connesso = Value

            End If
        End Set
    End Property
    Public Property Provider() As String
        Get
            'ritorna il nome del provider

            Return m_Provider
        End Get
        Set(ByVal Value As String)
            'setta il nome del provider

            'se il valore è cambiato ...
            If (m_Provider <> Value) Then
                'setta il nome del provider
                m_Provider = Value

            End If
        End Set
    End Property


    Public Property Timeout() As Int32
        Get
            'ritorna il timeout della connessione

            Return m_Timeout
        End Get
        Set(ByVal Value As Int32)
            'setta il nome del server

            'se il valore è cambiato ...
            If (m_Timeout <> Value) Then
                'setta il nome del server
                m_Timeout = Value

            End If
        End Set
    End Property


    Public Property NomeServer() As String
        Get
            'ritorna il nome del server

            Return m_NomeServer
        End Get
        Set(ByVal Value As String)
            'setta il nome del server

            'se il valore è cambiato ...
            If (m_NomeServer <> Value) Then
                'setta il nome del server
                m_NomeServer = Value

            End If
        End Set
    End Property

    Public Property NomeDataBase() As String
        Get
            'ritorna il nome del DataBase

            Return m_NomeDataBase
        End Get
        Set(ByVal Value As String)
            'setta il nome del DataBase

            'se il valore è cambiato ...
            If (m_NomeDataBase <> Value) Then
                'setta il nome del DataBase
                m_NomeDataBase = Value

            End If
        End Set
    End Property

    Public Property Utente() As String
        Get
            'ritorna l'Utente

            Return m_Utente
        End Get
        Set(ByVal Value As String)
            'setta l'Utente

            'se il valore è cambiato ...
            If (m_Utente <> Value) Then
                'setta l'Utente
                m_Utente = Value

            End If
        End Set
    End Property

    Public Property Password() As String
        Get
            'ritorna la password

            Return m_Password
        End Get
        Set(ByVal Value As String)
            'setta la password

            'se il valore è cambiato ...
            If (m_Password <> Value) Then
                'setta la password
                m_Password = Value

            End If
        End Set
    End Property

    Public Property StringaConnessione() As String
        Get
            'ritorna la stringa di connessione

            Return m_StringaConnessione
        End Get
        Set(ByVal Value As String)
            'setta la stringa di connessione

            'se il valore è cambiato ...
            If (m_StringaConnessione <> Value) Then
                'setta la stringa di connessione
                m_StringaConnessione = Value

            End If
        End Set
    End Property

    Public Property Query() As String
        Get
            'ritorna la Query

            Return m_Query
        End Get
        Set(ByVal Value As String)
            'setta la Query

            'se il valore è cambiato ...
            If (m_Query <> Value) Then
                'setta la Query
                m_Query = Value

            End If
        End Set
    End Property

    Public Property NumeroTransazioni() As Int32
        Get
            'ritorna il numero delle transazioni

            Return m_NumeroTransazioni
        End Get
        Set(ByVal Value As Int32)
            'setta il numero delle transazioni

            'se il valore è cambiato ...
            If (m_NumeroTransazioni <> Value) Then
                'setta il numero delle transazioni
                m_NumeroTransazioni = Value

            End If
        End Set
    End Property

    Public Property TransazioneInProgress() As Boolean
        Get
            'ritorna se la transazione è in progress

            Return m_TransazioneInProgress
        End Get
        Set(ByVal Value As Boolean)
            'setta se la transazione è in progress

            'se il valore è cambiato ...
            If (m_TransazioneInProgress <> Value) Then
                'setta se la transazione è in progress
                m_TransazioneInProgress = Value

            End If
        End Set
    End Property

    Public Property TransazioneInProgressError() As Boolean
        Get
            'ritorna se la transazione in atto è andata in errore

            Return m_TransazioneInProgressError
        End Get
        Set(ByVal Value As Boolean)
            'setta se la transazione in atto è andata in errore

            'se il valore è cambiato ...
            If (m_TransazioneInProgressError <> Value) Then
                'setta se la transazione in atto è andata in errore
                m_TransazioneInProgressError = Value

            End If
        End Set
    End Property
#End Region

#Region " Metodi "

    ''' <summary>
    ''' Testa la connessione al Data Base e ritorna vero se la connessione è avvenuta correttamente
    ''' </summary>
    ''' <returns>ok se la connessione è avvenuta correttamente</returns>
    Public Function TestConnessione() As Boolean
        ' ' di default il la connessione non avviene
        Dim Ret As Boolean = False

        'creo la stringa di connessione
        StringaConnessione = "Data Source=" + m_NomeServer + ";Initial Catalog=" + m_NomeDataBase + ";User Id=" + m_Utente + ";Password=" + m_Password + ";MultipleActiveResultSets=True"

        ' istanzio la connessione
        m_Connessione = New SqlConnection(StringaConnessione)
        Try
            ' tenta la connessione
            m_Connessione.Open()
            'connessione avvenuta
            Ret = True
            'setto la proprietà
            'm_Connesso = True

        Catch ex As SqlException
            ' avviso l'utente dell'errore di connessione
            FrmTree.logger.Error("TestConnesione() Impossibile aprire la connessione! Descrizione: " + ex.Message)
        Catch ex As Exception
            ' avviso l'utente dell'errore di connessione
            FrmTree.logger.Error("TestConnesione() Impossibile aprire la connessione! Descrizione: " + ex.Message)
        Finally
            ' chiudo la connessione 
            m_Connessione.Close()
        End Try

        'valore di ritorno
        Return Ret
    End Function

    ''' <summary>
    ''' Apre la connessione al Data Base e ritorna vero se la connessione è avvenuta correttamente
    ''' </summary>
    ''' <returns>ok se connessione è avvenuta correttamente</returns>
    Public Function Apri() As Boolean
        ' valroe di ritorno
        Dim Ret As Boolean

        ' di default il la connessione non avviene
        Ret = False

        Try
            If Not m_Connesso Then
                ' tenta la connessione
                m_Connessione.Open()
                m_Connesso = True
            End If

            ''End If
            'connessione avvenuta
            Ret = True

        Catch ex As SqlException
            ' avviso l'utente dell'errore di connessione
            FrmTree.logger.Error("APRI() Impossibile aprire la connessione! Descrizione: " + ex.Message)
        Catch ex As Exception
            ' avviso l'utente dell'errore di connessione
            FrmTree.logger.Error("APRI() Impossibile aprire la connessione! Descrizione: " + ex.Message)
        End Try

        'valore di ritorno
        Return Ret
    End Function
    ''' <summary>
    ''' Chiude la connessione al Data Base
    ''' </summary>
    Public Sub Chiudi()
        Try


            'se la connessione è aperta
            If m_Connesso Then
                'chiudo la connessione
                m_Connessione.Close()
                'resetto la variabile
                m_Connesso = False

            End If
        Catch ex As Exception
            FrmTree.logger.Error("chiudi() errore durante chiusura della connessione: " + ex.Message)
        End Try
    End Sub

    ''' <summary>ritorna un SqlDataReader con i dati della query</summary> 
    ''' <param name="strSqlQuery">Query da effettuare</param>
    ''' <returns>Ritorna i dati compilati</returns>
    Public Function RitornaValore(ByVal strSqlQuery As String) As SqlDataReader
        'variabile di ritorno
        Dim MyDataReader As SqlDataReader

        'di default la query non ritorna nulla
        MyDataReader = Nothing
        Try
            If m_Connessione.State = ConnectionState.Closed Then
                FrmTree.logger.Debug("RitornaValore connessione in stato chiuso")
                m_Connessione.Open()
                FrmTree.logger.Debug("RitornaValore connessione riaperta")
            End If
            'istanzio il comando
            m_Comando = New SqlCommand(strSqlQuery, m_Connessione) With {
                .CommandTimeout = 600
            }
            'eseguo la query
            MyDataReader = m_Comando.ExecuteReader()

        Catch ex As Exception
            'log
            ''  LoggaInformazione("Errore funzione RitornaValore nella classe Sql: " + ex.Message, True)
            FrmTree.logger.Error("RitornaValore " & ex.Message & " per query " & strSqlQuery)
        End Try


        ' distruggo il comando
        m_Comando = Nothing

        'ritorna il DataReader con i dati
        Return MyDataReader
    End Function
    ''' <summary>Esegue query di modifica</summary>
    ''' <param name="strSqlQuery">Query di aggiornamento o inserimento</param>
    ''' <returns>Ritorna il numero di righe modificate o inserite</returns>
    ''' <remarks></remarks>
    Public Function ModificaValore(ByVal strSqlQuery As String) As Integer

        'valore di ritorno
        Dim Ret As Integer
        Ret = 0
        Try
            If m_Connessione.State = ConnectionState.Closed Then
                m_Connessione.Open()
            End If
            'istanzio il comando
            m_Comando = New SqlCommand(strSqlQuery, m_Connessione)
            'eseguo la query
            Ret = m_Comando.ExecuteNonQuery()

        Catch ex As Exception
            'log
            FrmTree.logger.Error("RitornaValore " & ex.Message)
        End Try

        'ritorna il valore
        Return Ret

    End Function

    Public Function ApriConnessioneADODB() As Boolean
        Dim Ret As Boolean
        'valore di default
        Ret = False

        'istanzio la connesione 
        m_ADOConnection = New ADODB.Connection With {
            .ConnectionString = "provider=" & m_Provider & ";server=" + m_NomeServer + "; Database=" + m_NomeDataBase + "; UID=" + m_Utente + " ; PWD=" + m_Password + " ; Timeout=" + m_Timeout + ";"}


        Try
            m_ADOConnection.ConnectionTimeout = m_Timeout
            'apro la connessione
            m_ADOConnection.Open()
            m_ADOConnection.CursorLocation = CursorLocationEnum.adUseClient

            'setto la connessione aperta
            Ret = True
        Catch ex As Exception
            'log
            FrmTree.logger.Error("Errore connessione al server: " + m_NomeServer + " Messaggio: " + ex.Message)
        End Try

        'ritorna il valore
        Return Ret
    End Function

    Public Sub EseguiQueryADODB(ByVal strSqlQuery As String, ByRef RetRecordSet As Recordset)
        Try


            'Imposto il cursore
            RetRecordSet.CursorType = ADODB.CursorTypeEnum.adOpenDynamic
            m_ADOConnection.CommandTimeout = 0
            'carico i dati nel recordset
            RetRecordSet.Open(strSqlQuery, m_ADOConnection)
        Catch ex As Exception
            FrmTree.logger.Error("EseguiQueryAdodb: " & ex.Message & " per query " & strSqlQuery)
        End Try
    End Sub

    Public Sub ChiudiConnessioneADODB()
        Try


            'se la connessione è aperta...
            If m_ADOConnection.State.Equals(1) Then
                'chiudo la connessione
                m_ADOConnection.Close()
            End If
        Catch ex As Exception
            FrmTree.logger.Error("ChiudiConnessioneADODB: " & ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' Data una tabella, un campo e una condizione restituisce i valori del campo separati da un separatore
    ''' </summary>
    ''' <param name="strNameTable"></param>
    ''' <param name="strNameField"></param>
    ''' <param name="strWhereCondition"></param>
    ''' <param name="strSeparator"></param>
    ''' <returns></returns>
    Public Function DBget_array(ByVal strNameTable As String, ByVal strNameField As String, ByVal strWhereCondition As String, ByVal strSeparator As String) As String
        Dim RS As System.Data.SqlClient.SqlDataReader
        Dim strSql As String
        Dim strResult As String
        'inizializza le variabili 
        strResult = Nothing
        ''  DBget_array = ""
        '' strSql = ""
        'prepara la stringa per la query in base ai parametri in input
        strSql = SQL_SELECT
        strSql &= strNameField
        strSql &= SQL_FROM
        strSql &= strNameTable
        If strWhereCondition > "" Then
            strSql &= SQL_WHERE
            strSql &= strWhereCondition
        End If
        'esegue la query e restituisce il risultato in un SqlDataReader
        ''MsgBox(m_Connesso)
        RS = RitornaValore(strSql)
        Try
            'inizia la lettura
            While RS.Read()
                'leggi il primo campo del primo record
                If strResult <> "" Then strResult &= strSeparator
                strResult &= RS(0)
            End While
            RS.Close()
            ' in caso di errore restituisci -1
        Catch ex As Exception
            FrmTree.logger.Error("DBget_array - Errore durante query " & strSql & " " & ex.Message)
            '' MsgBox(ex.Message)
        Finally

        End Try
        ''RS = Nothing
        Return strResult
    End Function

    ''' <summary>
    ''' Restituisce il valore del campo richiesto in base ai parametri Tabella,CampoRichiesto,Condizione
    ''' </summary>
    ''' <param name="strNameTable"> Nome Tabella </param>
    ''' <param name="strNameField"> Nome Campo </param>
    ''' <param name="strWhereCondition"> Condizione di ricerca </param>
    ''' <returns> risultato in stringa del Nome Campo </returns>
    ''' <remarks></remarks>
    Public Function DBget(ByRef strNameTable As String, ByRef strNameField As String, ByRef strWhereCondition As String) As String
        Dim RS As System.Data.SqlClient.SqlDataReader
        Dim strSql As String
        Dim strResult As String
        'inizializza le variabili 
        strResult = Nothing
        '' DBget = ""
        ''strSql = ""
        'prepara la stringa per la query in base ai parametri in input
        strSql = SQL_SELECT
        strSql &= strNameField
        strSql &= SQL_FROM
        strSql &= strNameTable
        If strWhereCondition > "" Then
            strSql &= SQL_WHERE
            strSql &= strWhereCondition
        End If
        'esegue la query e restituisce il risultato in un SqlDataReader
        ''MsgBox(m_Connesso)
        RS = RitornaValore(strSql)
        Try
            'inizia la lettura
            If RS.Read() Then
                'leggi il primo campo del primo record
                strResult = RS(0)
                'se ci sono altri record 
                If RS.Read() Then
                    'restituisci errore 
                    strResult = "?"
                End If
                ''End If
            End If
            RS.Close()
            ' in caso di errore restituisci -1
        Catch ex As Exception
            strResult = Nothing
            FrmTree.logger.Error("DBget (ERRORE) " & ex.Message & " SQL: " & strSql)
        Finally

        End Try
        ''  RS = Nothing
        Return strResult


    End Function
    ''' <summary>
    ''' esegui il comando e restituisci vero se ok insieme al numero di record interessati
    ''' </summary>
    ''' <param name="strExecuteString">stringa comando da eseguire</param>
    ''' <param name="lNrRecordAffect">numero di record interessati dal comando</param>
    ''' <returns>vero se correttamente eseguito</returns>
    ''' <remarks></remarks>
    Public Function Execute(ByVal strExecuteString As String, Optional ByRef lNrRecordAffect As Long = 0) As Boolean
        Dim NrRecordAffect As Long
        Dim bbool As Boolean = True
        Try
            'di default la query non ritorna nulla
            NrRecordAffect = 0

            'istanzio il comando
            m_Comando = New SqlCommand(strExecuteString, m_Connessione)

            NrRecordAffect = m_Comando.ExecuteNonQuery()

        Catch exsql As SqlException
            If exsql.Number = 547 Then
                NrRecordAffect = -547
            Else
                NrRecordAffect = -1
            End If

            FrmTree.logger.Error("(clssql.execute) ErroreSQL : " & exsql.Message & " per " & strExecuteString)

            bbool = False

        Catch ex As Exception

            NrRecordAffect = -1


            FrmTree.logger.Error("(clssql.execute) Errore : " & ex.Message & " per " & strExecuteString)

            bbool = False
        End Try
        m_Comando = Nothing
        lNrRecordAffect = NrRecordAffect
        Return bbool
    End Function
    ''' <summary>
    ''' cancella record dalla tabella in base alla clausola where
    ''' </summary>
    ''' <param name="strNameTable">tabella da cui cancellare</param>
    ''' <param name="strWhereCondition">condizioni di filtro per record da cancellare</param>
    ''' <returns>il numero di record cancellati</returns>
    ''' <remarks></remarks>
    Public Function DBdel(ByRef strNameTable As String, ByRef strWhereCondition As String) As Integer

        Dim strSql As String ''= ""

        Dim strResult As Integer = 0
        'inizializza le variabili 
        Try

            strResult = Nothing


            'prepara la stringa per la query in base ai parametri in input
            strSql = SQL_DELETE

            strSql &= SQL_FROM
            strSql &= strNameTable
            If strWhereCondition > "" Then
                strSql &= " WHERE "
                strSql &= strWhereCondition
            End If

            If Execute(strSql, strResult) = False Then
                strResult = Nothing
            End If
            ' in caso di errore restituisci -1
        Catch ex As Exception
            strResult = Nothing

            FrmTree.logger.Error("DBDel Errore per " & strNameTable & " " & strWhereCondition)
        End Try

        Return strResult


    End Function

    Public Function DBgetUOD(ByVal strFAMabbrev As String, ByVal strWhereCondition As String) As String
        Dim intFAMid
        Dim ris As String ''= "0"
        Try
            intFAMid = DBget("Family", "FamId", "FAMabbrev = '" & strFAMabbrev & "'" & SQL_AND & "FAMstato='A'" & SQL_AND & "ATYid=1")
            ris = DBget("UnitaOperativaDetail", "UODCodice", strWhereCondition)
        Catch ex As Exception
            FrmTree.logger.Error("dbGetUod() " & ex.Message & " per " & strFAMabbrev & " - " & strWhereCondition)
            ris = "0"
        End Try
        Return ris
    End Function


#End Region

#Region " Costruttori "
    Public Sub New(ByVal Server As String, ByVal DataBase As String, ByVal Utente As String, ByVal Password As String, ByVal Provider As String, ByVal Timeout As Int32)

        'inizializzazioni
        m_NomeServer = Server
        m_Utente = Utente
        m_Password = Password
        m_NomeDataBase = DataBase
        m_Provider = Provider
        m_Timeout = Timeout

        'setta i valori di default
        m_NumeroTransazioni = 0
        m_TransazioneInProgress = False
        m_TransazioneInProgressError = False
        m_StringaConnessione = String.Empty
        m_Connesso = False

    End Sub
#End Region

#Region " Distruttori "
    Protected Overrides Sub Finalize()

        'distrugge gli oggetti
        MyBase.Finalize()
        m_NomeServer = Nothing
        m_Utente = Nothing
        m_Password = Nothing
        m_NomeDataBase = Nothing

    End Sub
#End Region

End Class
