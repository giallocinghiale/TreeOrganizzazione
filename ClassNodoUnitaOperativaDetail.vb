Public Class ClassNodoUnitaOperativaDetail


    Private _UOPid As Integer
    Private _Descri As String
    Private _FAMdescri As String
    Private _UODutente As String
    Private _UODaggior As String

    Public Sub New(ByVal UOPid As Integer, ByVal Descri As String, ByVal FAMdescri As String, ByVal UODutente As String, ByVal UODaggior As String)
        _UOPid = UOPid
        _Descri = Descri
        _FAMdescri = FAMdescri
        _UODutente = UODutente
        _UODaggior = UODaggior

    End Sub


    Public Property UOPid() As Integer
        Get
            Return _UOPid
        End Get
        Set(ByVal value As Integer)
            _UOPid = value
        End Set

    End Property




    Public Property FAMdescri() As String
        Get
            Return _FAMdescri
        End Get
        Set(ByVal value As String)
            _FAMdescri = value
        End Set

    End Property


    Public Property descri() As String
        Get
            Return _Descri
        End Get
        Set(ByVal value As String)
            _Descri = value
        End Set

    End Property



    Public Property UODutente() As String
        Get
            Return _UODutente
        End Get
        Set(ByVal value As String)
            _UODutente = value
        End Set

    End Property

    Public Property UODaggior() As String
        Get
            Return _UODaggior
        End Get
        Set(ByVal value As String)
            _UODaggior = value
        End Set

    End Property
End Class
