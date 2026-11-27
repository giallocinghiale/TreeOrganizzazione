Public Class ClassNodoIspezionePersonale
    'select IspezionePersonale .*,tipoispezione.TISdescri  from IspezionePersonale 
    'inner join TipoIspezione on IspezionePersonale .TISid=tipoispezione.TISid 
    'inner join Personale on IspezionePersonale.PERid=Personale.PERid 
    'inner join Dipendente on personale.PERmatric = dipendente.DIPcodice 
    'where DIPid=5427
    Private _PERid As Integer
    Private _TISid As Integer
    Private _TISdescri As String
    Private _TISabbrev As String
    Private _IPEutente As String
    Private _IPEaggior As String

    Public Sub New(ByVal PERid As Integer, ByVal TISid As Integer, ByVal TISdescri As String, ByVal TISabbrev As String, ByVal IPEutente As String, ByVal IPEaggior As String)
        _PERid = PERid
        _TISid = TISid
        _TISdescri = TISdescri
        _TISabbrev = TISabbrev
        _IPEutente = IPEutente
        _IPEaggior = IPEaggior

    End Sub


    Public Property PERid() As Integer
        Get
            Return _PERid
        End Get
        Set(ByVal value As Integer)
            _PERid = value
        End Set

    End Property



    Public Property TISid() As Integer
        Get
            Return _TISid
        End Get
        Set(ByVal value As Integer)
            _TISid = value
        End Set

    End Property



    Public Property TISdescri() As String
        Get
            Return _TISdescri
        End Get
        Set(ByVal value As String)
            _TISdescri = value
        End Set

    End Property

    Public Property TISabbrev() As String
        Get
            Return _TISabbrev
        End Get
        Set(ByVal value As String)
            _TISabbrev = value
        End Set

    End Property


    Public Property IPEutente() As String
        Get
            Return _IPEutente
        End Get
        Set(ByVal value As String)
            _IPEutente = value
        End Set

    End Property

    Public Property IPEaggior() As String
        Get
            Return _IPEaggior
        End Get
        Set(ByVal value As String)
            _IPEaggior = value
        End Set

    End Property






End Class
