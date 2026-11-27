Public Class ConnessioneDB
    Private _strServer As String
    Private _strDatabase As String
    Private _strUtente As String
    Private _strPassword As String
    Private _strProvider As String
    Private _int32Timeout As Int32
    Private _intIntervalloPollingSec As Int32
    Public Property intIntervalloPollingSec() As Int32
        Get
            Return _intIntervalloPollingSec
        End Get
        Set(ByVal value As Int32)
            _intIntervalloPollingSec = value
        End Set

    End Property


    Public Property int32Timeout() As Int32
        Get
            Return _int32Timeout
        End Get
        Set(ByVal value As Int32)
            _int32Timeout = value
        End Set

    End Property

    Public Property strProvider() As String
        Get
            Return _strProvider
        End Get
        Set(ByVal value As String)
            _strProvider = value
        End Set

    End Property

    Public Property strServer() As String
        Get
            Return _strServer
        End Get
        Set(ByVal value As String)
            _strServer = value
        End Set

    End Property

    Public Property strPassword() As String
        Get
            Return _strPassword
        End Get
        Set(ByVal value As String)
            _strPassword = value
        End Set

    End Property

    Public Property strUtente() As String
        Get
            Return _strUtente
        End Get
        Set(ByVal value As String)
            _strUtente = value
        End Set

    End Property


    Public Property strDatabase() As String
        Get
            Return _strDatabase
        End Get
        Set(ByVal value As String)
            _strDatabase = value
        End Set

    End Property
End Class
