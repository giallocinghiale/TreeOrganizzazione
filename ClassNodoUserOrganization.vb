Public Class ClassNodoUserOrganization



    Private _SUSid As Integer
    Private _ORGcode As String
    Private _ORGdescri As String
    Private _UORstato As String
    Private _UORutente As String
    Private _UORaggior As String

    Public Sub New(ByVal SUSid As Integer, ByVal UORaggior As String, ByVal ORGcode As String, ByVal ORGdescri As String, ByVal UORutente As String, ByVal UORstato As String)

        _SUSid = SUSid
        _ORGcode = ORGcode
        _ORGdescri = ORGdescri
        _UORstato = UORstato
        _UORutente = UORutente
        _UORaggior = UORaggior

    End Sub



    Public Property SUSid() As Integer
        Get
            Return _SUSid
        End Get
        Set(ByVal value As Integer)
            _SUSid = value
        End Set

    End Property



    Public Property ORGcode() As String
        Get
            Return _ORGcode
        End Get
        Set(ByVal value As String)
            _ORGcode = value
        End Set

    End Property


    Public Property ORGdescri() As String
        Get
            Return _ORGdescri
        End Get
        Set(ByVal value As String)
            _ORGdescri = value
        End Set

    End Property

    Public Property UORstato() As String
        Get
            Return _UORstato
        End Get
        Set(ByVal value As String)
            _UORstato = value
        End Set

    End Property
    Public Property IPEutente() As String
        Get
            Return _UORutente
        End Get
        Set(ByVal value As String)
            _UORutente = value
        End Set

    End Property

    Public Property UORaggior() As String
        Get
            Return _UORaggior
        End Get
        Set(ByVal value As String)
            _UORaggior = value
        End Set

    End Property


End Class
