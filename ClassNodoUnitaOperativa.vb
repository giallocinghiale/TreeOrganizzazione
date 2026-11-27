''' <summary>
''' ClassNodoUnitaOperativa rappresenta un nodo dell'albero delle unità operative. 
''' Contiene informazioni sull'unità operativa, come l'ID, la descrizione, la tipologia, l'ABI e il CED. 
''' Viene utilizzata per costruire una struttura gerarchica di unità operative.
''' </summary>
Public Class ClassNodoUnitaOperativa
    'idFiglio As Integer
    'idPadre As Integer
    'UopCodice As String
    'Uopdescri As String
    'Tipologia As String

    ''' <summary>
    ''' nuovo oggetto di unità operativa
    ''' </summary>
    ''' <param name="idced"></param>
    ''' <param name="idPadre"></param>
    ''' <param name="UOPdescri"></param>
    ''' <param name="Tipologia"></param>
    ''' <param name="ABI"></param>
    ''' <param name="CED"></param>

    Public Sub New(ByVal idced As Integer, ByVal idPadre As Integer, ByVal UOPdescri As String, ByVal Tipologia As String, ByVal ABI As String, ByVal CED As String)
        _IDCed = idced
        _UOPdescri = IIf(Tipologia = "Banca", UOPdescri & " (" & ABI & ") ", UOPdescri)
        _Tipologia = Tipologia
        _Abi = ABI
        _IDpadre = idPadre
        _CED = CED
    End Sub
    Private _CED As String
    Public Property CED() As String
        Get
            Return _CED
        End Get
        Set(ByVal value As String)
            _CED = value
        End Set

    End Property



    Private _IDCed As String
    Public Property IDced() As Integer
        Get
            Return _IDCed
        End Get
        Set(ByVal value As Integer)
            _IDCed = value
        End Set

    End Property
    Private _Abi As String
    Public Property Abi() As String
        Get
            Return _Abi
        End Get
        Set(ByVal value As String)
            _Abi = value
        End Set

    End Property



    Private _UOPdescri As String
    Public Property UOPdescri() As String
        Get
            Return _UOPdescri
        End Get
        Set(ByVal value As String)
            _UOPdescri = value
        End Set


    End Property





    Private _Tipologia As String
    Public Property Tipologia() As String
        Get
            Return _Tipologia
        End Get
        Set(ByVal value As String)
            _Tipologia = value
        End Set


    End Property
    Private _IDpadre As String
    Public Property IDpadre() As Integer
        Get
            Return _IDpadre
        End Get
        Set(ByVal value As Integer)
            _IDpadre = value
        End Set

    End Property


    Public ReadOnly Property DescrizioneCompleta As String
        Get
            Return String.Format(
                "({0}) {1} - {2}",
                IDced,
                CED,
                UOPdescri)
        End Get
    End Property

    Public ReadOnly Property KeyNodo As String
        Get
            Return IDced.ToString()
        End Get
    End Property

    'Public Shared Widening Operator CType(v As ClassNodoUnitaOperativa) As ClassNodoUnitaOperativa
    '    Throw New NotImplementedException()
    'End Operator
End Class
