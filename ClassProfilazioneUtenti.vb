Public Class ClassProfilazioneUtenti

    'dati
    Private m_ORGcode As String
    Private m_UOPcodice As String
    Private m_PERMatric As String
    Private m_Responsabile As String
    Private m_ProfiloId As String
    Private m_IdTipologia As String
    Private m_Note As String
    Private m_Stato As String
    Private m_Utente As String
    Private m_Aggiornamento As String




#Region " Proprietà "

    Public Property Aggiornamento() As String
        Get
            'ritorna la matricola
            Return m_Aggiornamento
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_Aggiornamento = value
        End Set
    End Property


    Public Property Utente() As String
        Get
            'ritorna la matricola
            Return m_Utente
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_Utente = value
        End Set
    End Property


    Public Property Stato() As String
        Get
            'ritorna la matricola
            Return m_Stato
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_Stato = value
        End Set
    End Property


    Public Property Note() As String
        Get
            'ritorna la matricola
            Return m_Note
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_Note = value
        End Set
    End Property



    Public Property IdTipologia() As String
        Get
            'ritorna la matricola
            Return m_IdTipologia
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_IdTipologia = value
        End Set
    End Property

    Public Property ProfiloId() As String
        Get
            'ritorna la matricola
            Return m_ProfiloId
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_ProfiloId = value
        End Set
    End Property


    Public Property PerMatric() As String
        Get
            'ritorna la matricola
            Return m_PERMatric
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_PERMatric = value
        End Set
    End Property

    Public Property ORGcode() As String
        Get
            'ritorna il valore
            Return m_ORGcode
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_ORGcode = value
        End Set
    End Property

    Public Property UOPcodice() As String
        Get
            'ritorna il valore
            Return m_UOPcodice
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_UOPcodice = value
        End Set
    End Property


    Public Property Responsabile() As String
        Get
            'ritorna il valore
            Return m_Responsabile
        End Get
        Set(ByVal value As String)
            If value = String.Empty Then
                m_Responsabile = "0"
            Else
                m_Responsabile = value
            End If
        End Set
    End Property

    'Public ReadOnly Property Profili() As clsProfilo()
    '    Get
    '        'ritorna l'elenco dei profili
    '        Return m_Profili
    '    End Get

    'End Property
#End Region

#Region " Costruttore "
    Public Sub New(ByVal OrgCode As String, ByVal Uopcodice As String, ByVal PerMatric As String, ByVal Responsabile As String, ByVal ProfiloId As String, ByVal IdTipologia As String, ByVal Note As String, ByVal Stato As String, ByVal Utente As String, ByVal Aggiornamento As String)

        'inizializzazioni
        m_ORGcode = OrgCode
        m_UOPcodice = Uopcodice

        m_PERMatric = PerMatric
        If Responsabile = String.Empty Then
            m_Responsabile = "0"
        Else
            m_Responsabile = Responsabile
        End If

        m_ProfiloId = ProfiloId
        m_IdTipologia = IdTipologia
        m_Note = Note
        m_Stato = Stato
        m_Utente = Utente
        m_Aggiornamento = Aggiornamento



    End Sub
#End Region

#Region " Distruttori "
    Protected Overrides Sub Finalize()

        'distrugge gli oggetti
        MyBase.Finalize()
        m_ORGcode = Nothing
        m_UOPcodice = Nothing
        m_PERMatric = Nothing
        m_Responsabile = Nothing
        m_ProfiloId = Nothing
        m_IdTipologia = Nothing
        m_Note = Nothing
        m_Stato = Nothing
        m_Utente = Nothing
        m_Aggiornamento = Nothing

    End Sub
#End Region

End Class
