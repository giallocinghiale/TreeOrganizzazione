''' <summary>
''' classe per la gestione dei nodi di team
''' </summary>
Public Class ClassNodoTeam

    ''' <summary>
    ''' Nuovo oggeto di team
    ''' </summary>
    ''' <param name="key">chiave (corrisponde a idced)</param>
    ''' <param name="organizationalUnitId">idced</param>
    ''' <param name="valueText">codice e descrizione team</param>
    ''' <param name="UOPdescri">descrizione dell'unità operativa</param>
    Public Sub New(ByVal key As String, ByVal organizationalUnitId As String, ByVal valueText As String, ByVal UOPdescri As String)
        _key = key
        _organizationalUnitId = organizationalUnitId
        Dim values() As String = valueText.Split("="c)
        'split del valuetext in codice e descrizione
        _CodiceTeam = values(0).Trim
        _DescrizioneTeam = values(1).Trim
        _uopdescri = UOPdescri
    End Sub

    Private _key As String
    Private _organizationalUnitId As String
    Private _CodiceTeam As String
    Private _DescrizioneTeam As String
    Private _uopdescri As String


    Public Property Key() As String
        Get
            Return _key
        End Get
        Set(ByVal value As String)
            _key = value
        End Set
    End Property

    'Public Property attributeId() As String
    '    Get
    '        Return _attributeId
    '    End Get
    '    Set(ByVal value As String)
    '        _attributeId = value
    '    End Set
    'End Property





    Public Property organizationalUnitId() As String
        Get
            Return _organizationalUnitId
        End Get
        Set(ByVal value As String)
            _organizationalUnitId = value
        End Set
    End Property

    Public Property CodiceTeam() As String
        Get
            Return _CodiceTeam
        End Get
        Set(ByVal value As String)
            _CodiceTeam = value
        End Set
    End Property

    Public Property DescrizioneTeam() As String
        Get
            Return _DescrizioneTeam
        End Get
        Set(ByVal value As String)
            _DescrizioneTeam = value
        End Set
    End Property


    Public Property uopdescri() As String
        Get
            Return _uopdescri
        End Get
        Set(ByVal value As String)
            _uopdescri = value
        End Set
    End Property
End Class