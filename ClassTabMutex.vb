Public Class ClassTabMutex


    Private m_IdMutex As String
    Private m_TipologiaMutex As String
    Private m_TipologiaValore As String
    Private m_IdValoreMaster As String
    Private m_IdValoreSlave As String



#Region " Proprietà "

    Public Property IdMutex() As String
        Get
            'ritorna la matricola
            Return m_IdMutex
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_IdMutex = value
        End Set
    End Property


    Public Property TipologiaMutex() As String
        Get

            Return m_TipologiaMutex
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_TipologiaMutex = value
        End Set
    End Property


    Public Property TipologiaValore() As String
        Get
            'ritorna la matricola
            Return m_TipologiaMutex
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_TipologiaMutex = value
        End Set
    End Property


    Public Property IdValoreMaster() As String
        Get
            'ritorna la matricola
            Return m_IdValoreMaster
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_IdValoreMaster = value
        End Set
    End Property



    Public Property IdValoreSlave() As String
        Get
            'ritorna la matricola
            Return m_IdValoreSlave
        End Get
        Set(ByVal value As String)
            'setto il valore
            m_IdValoreSlave = value
        End Set
    End Property


#End Region

#Region " Costruttore "
    Public Sub New(ByVal IdMutex As String, ByVal TipologiaMutex As String, ByVal TipologiaValore As String, ByVal IdValoreMaster As String, ByVal IdValoreSlave As String)



        m_IdMutex = IdMutex
        m_TipologiaMutex = TipologiaMutex
        m_TipologiaValore = TipologiaValore
        m_IdValoreMaster = IdValoreMaster
        m_IdValoreSlave = IdValoreSlave





    End Sub
#End Region

#Region " Distruttori "
    Protected Overrides Sub Finalize()

        'distrugge gli oggetti
        MyBase.Finalize()

        m_IdMutex = Nothing
        m_TipologiaMutex = Nothing
        m_TipologiaValore = Nothing
        m_IdValoreMaster = Nothing
        m_IdValoreSlave = Nothing

    End Sub
#End Region

End Class
