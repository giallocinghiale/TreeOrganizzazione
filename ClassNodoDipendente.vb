''' <summary>
''' ClassNodoDipendente rappresenta un nodo che contiene informazioni su un dipendente, 
''' inclusi dettagli come matricola, ID, descrizione, responsabile, codice organizzativo, 
''' vicariato, descrizione del team, posizione nel team e descrizione dell'unità operativa.
''' </summary>
Public Class ClassNodoDipendente

    ''' <summary>
    ''' Costruttore della classe ClassNodoDipendente, inizializza le proprietà del dipendente con i valori forniti.
    ''' </summary>
    ''' <param name="Matricola"></param>
    ''' <param name="IDced"></param>
    ''' <param name="Descrizione"></param>
    ''' <param name="Resp"></param>
    ''' <param name="OrgCode"></param>
    ''' <param name="Vicariato"></param>
    ''' <param name="DescrTeam"></param>
    ''' <param name="PosTeam"></param>
    ''' <param name="DescrUOP"></param>
    Public Sub New(ByVal Matricola As String, ByVal IDced As Integer, ByVal Descrizione As String, ByVal Resp As String, ByVal OrgCode As String, ByVal Vicariato As String, ByVal DescrTeam As String, ByVal PosTeam As String, ByVal DescrUOP As String)
        _Matricola = Matricola
        _IDced = IDced
        _Descrizione = Descrizione
        _Resp = Resp
        _OrgCode = OrgCode
        _Vicariato = Vicariato
        _DescrTeam = DescrTeam
        _PosTeam = PosTeam
        _DescrUOP = DescrUOP
    End Sub





    'Private _DIPid As String
    'Public Property DIPid() As Integer
    '    Get
    '        Return _DIPid
    '    End Get
    '    Set(ByVal value As Integer)
    '        _DIPid = value
    '    End Set

    'End Property

    Private _Matricola As String
    Public Property Matricola() As String
        Get
            Return _Matricola
        End Get
        Set(ByVal value As String)
            _Matricola = value
        End Set


    End Property




    Private _Descrizione As String
    Public Property Descrizione() As String
        Get
            Return _Descrizione
        End Get
        Set(ByVal value As String)
            _Descrizione = value
        End Set


    End Property


    Private _Resp As String
    Public Property Resp() As String
        Get
            Return _Resp
        End Get
        Set(ByVal value As String)
            _Resp = value
        End Set
    End Property
    'Public Function GetResp() As String
    '    Return _Resp
    'End Function

    'Public Sub SetResp(value As String)
    '    _Resp = value
    'End Sub
    '-----
    Private _OrgCode As String
    Public Property OrgCode() As String
        Get
            Return _OrgCode
        End Get
        Set(ByVal value As String)
            _OrgCode = value
        End Set
    End Property

    Private _IDced As Integer
    Public Property IDced() As Integer
        Get
            Return _IDced
        End Get
        Set(ByVal value As Integer)
            _IDced = value
        End Set


    End Property

    Private _Vicariato As String
    Public Property Vicariato() As String
        Get
            Return _Vicariato
        End Get
        Set(ByVal value As String)
            _Vicariato = value
        End Set


    End Property
    ''20211116 aggiunta informazioni team in coda
    Private _DescrTeam As String
    Public Property DescrTeam() As String
        Get
            Return _DescrTeam
        End Get
        Set(ByVal value As String)
            _DescrTeam = value
        End Set
    End Property


    Private _PosTeam As String
    Public Property PosTeam() As String
        Get
            Return _PosTeam
        End Get
        Set(ByVal value As String)
            _PosTeam = value
        End Set
    End Property
    Private _DescrUOP As String

    Public Property DescrUOP() As String
        Get
            Return _DescrUOP
        End Get
        Set(ByVal value As String)
            _DescrUOP = value
        End Set
    End Property
End Class
