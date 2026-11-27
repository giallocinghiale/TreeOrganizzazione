Public Class ClassNodoPersonnelDomain




    'select personneldomain.*,PDTdescri,TISdescri  from PersonnelDomain  
    'inner join PersonnelDomainType on PersonnelDomain .PDTid = PersonnelDomainType.PDTid 
    'inner join TipoIspezione on PersonnelDomain.TISid = TipoIspezione.TISid 
    'inner join Personale on PersonnelDomain.PERid=personale.PERid 
    'inner join Dipendente on personale.PERmatric = Dipendente.DIPcodice 
    'where dipid=5427

    Public Sub New(ByVal PERid As Integer, ByVal PDTid As Integer, ByVal TISid As Integer, ByVal PDTdescri As String, ByVal TISdescri As String, ByVal PDOutente As String, ByVal PDOaggior As String)
        _PERid = PERid
        _PDTid = PDTid
        _TISid = TISid
        _PDTdescri = PDTdescri
        _TISdescri = TISdescri
        _PDOutente = PDOutente
        _PDOaggior = PDOaggior

    End Sub
    Private _PERid As Integer
    Private _PDTid As Integer
    Private _TISid As Integer
    Private _PDTdescri As String
    Private _TISdescri As String
    Private _PDOutente As String
    Private _PDOaggior As String

    Public Property PERid() As Integer
        Get
            Return _PERid
        End Get
        Set(ByVal value As Integer)
            _PERid = value
        End Set

    End Property


    Public Property PDTid() As Integer
        Get
            Return _PDTid
        End Get
        Set(ByVal value As Integer)
            _PDTid = value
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

    Public Property PDTdescri() As String
        Get
            Return _PDTdescri
        End Get
        Set(ByVal value As String)
            _PDTdescri = value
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

    Public Property PDOutente() As String
        Get
            Return _PDOutente
        End Get
        Set(ByVal value As String)
            _PDOutente = value
        End Set

    End Property

    Public Property PDOaggior() As String
        Get
            Return _PDOaggior
        End Get
        Set(ByVal value As String)
            _PDOaggior = value
        End Set

    End Property


End Class
