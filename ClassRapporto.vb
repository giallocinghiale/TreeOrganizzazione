Public Class ClassNodoRapporto


    Public Sub New(ByVal RAPid As Integer, ByVal DOTid As Integer, ByVal ORGid As Integer, _
                   ByVal TISid As Integer, ByVal DSTid As Integer, ByVal RAPtype As String, _
                   ByVal RAPabbrev As String, ByVal RAPdescri As String, ByVal RAPfile As String, _
                   ByVal RAPtempla As String, ByVal RAPnote As String, ByVal RAPextens As String, _
                   ByVal RAPvisibl As String, ByVal RAPminimi As String, ByVal RAPtimeou As Integer, ByVal RAPstato As String)

        _RAPid = RAPid
        _DOTid = DOTid
        _ORGid = ORGid
        _TISid = TISid
        _DSTid = DSTid
        _RAPtype = RAPtype
        _RAPabbrev = RAPabbrev
        _RAPdescri = RAPdescri
        _RAPfile = RAPfile
        _RAPtempla = RAPtempla
        _RAPnote = RAPnote
        _RAPextens = RAPextens
        _RAPvisibl = RAPvisibl
        _RAPminimi = RAPminimi
        _RAPtimeou = RAPtimeou

        _RAPstato = RAPstato


    End Sub

    Private _RAPid As Integer

    Public Property RAPid() As Integer
        Get
            Return _RAPid
        End Get
        Set(ByVal value As Integer)
            _RAPid = value
        End Set

    End Property

    Private _DOTid As Integer
    Public Property DOTid() As Integer
        Get
            Return _DOTid
        End Get
        Set(ByVal value As Integer)
            _DOTid = value
        End Set

    End Property
    Private _ORGid As Integer
    Public Property ORGid() As Integer
        Get
            Return _ORGid
        End Get
        Set(ByVal value As Integer)
            _ORGid = value
        End Set

    End Property
    Private _TISid As Integer
    Public Property TISid() As Integer
        Get
            Return _TISid
        End Get
        Set(ByVal value As Integer)
            _TISid = value
        End Set

    End Property
    Private _DSTid As Integer
    Public Property DSTid() As Integer
        Get
            Return _DSTid
        End Get
        Set(ByVal value As Integer)
            _DSTid = value
        End Set

    End Property
    Private _RAPtype As String
    Public Property RAPtype() As String
        Get
            Return _RAPtype
        End Get
        Set(ByVal value As String)
            _RAPtype = value
        End Set


    End Property
    Private _RAPabbrev As String
    Public Property RAPabbrev() As Integer
        Get
            Return _RAPabbrev
        End Get
        Set(ByVal value As Integer)
            _RAPabbrev = value
        End Set

    End Property
    Private _RAPdescri As String
    Public Property RAPdescru() As Integer
        Get
            Return _RAPdescri
        End Get
        Set(ByVal value As Integer)
            _RAPdescri = value
        End Set

    End Property
    Private _RAPfile As String
    Public Property RAPfile() As Integer
        Get
            Return _RAPfile
        End Get
        Set(ByVal value As Integer)
            _RAPfile = value
        End Set

    End Property
    Private _RAPtempla As String
    Public Property RAPtempla() As Integer
        Get
            Return _RAPtempla
        End Get
        Set(ByVal value As Integer)
            _RAPtempla = value
        End Set

    End Property
    Private _RAPnote As String
    Public Property RAPnote() As Integer
        Get
            Return _RAPnote
        End Get
        Set(ByVal value As Integer)
            _RAPnote = value
        End Set

    End Property



    Private _RAPextens As String
    Public Property RAPextens() As Integer
        Get
            Return _RAPextens
        End Get
        Set(ByVal value As Integer)
            _RAPextens = value
        End Set

    End Property
    Private _RAPvisibl As String
    Public Property RAPvisibl() As Integer
        Get
            Return _RAPvisibl
        End Get
        Set(ByVal value As Integer)
            _RAPvisibl = value
        End Set

    End Property
    Private _RAPminimi As String
    Public Property RAPminimi() As Integer
        Get
            Return _RAPminimi
        End Get
        Set(ByVal value As Integer)
            _RAPminimi = value
        End Set

    End Property
    Private _RAPtimeou As Integer
    Public Property RAPtimeou() As Integer
        Get
            Return _RAPtimeou
        End Get
        Set(ByVal value As Integer)
            _RAPtimeou = value
        End Set

    End Property
    Private _RAPstato As String
    Public Property RAPstato() As Integer
        Get
            Return _RAPstato
        End Get
        Set(ByVal value As Integer)
            _RAPstato = value
        End Set

    End Property

End Class
