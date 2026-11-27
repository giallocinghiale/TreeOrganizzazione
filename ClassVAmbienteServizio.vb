Public Class ClassVAmbienteServizio

    '  CREATE TABLE [dbo].[ARK_J_AmbienteServizio](
    '[AMSid] [int] IDENTITY(1,1) NOT NULL,
    '[SERid] [int] NULL,
    '[AMBid] [int] NULL,
    '[AMSaggior] [date] NULL,
    '[AMSuser] [int] NULL,

    Public Sub New(ByVal AMSId As Integer, ByVal SERDescri As String, ByVal AMBDescri As String, ByVal AMSAggior As Date, ByVal AMSUser As Integer)


        _AMSId = AMSId
        _AMBDescri = AMBDescri
        _SERDescri = SERDescri
        _AMSAggior = AMSAggior
        _AMSUser = AMSUser
        _Tabella = "V_ARK_AmbienteServizio"

    End Sub

    Private _AMSId As Integer

    Public Property AMSId() As Integer
        Get
            Return _AMSId
        End Get
        Set(ByVal value As Integer)
            _AMSId = value
        End Set

    End Property

    Private _AMBDescri As String

    Public Property AMBDescri() As String
        Get
            Return _AMBDescri
        End Get
        Set(ByVal value As String)
            _AMBDescri = value
        End Set

    End Property


    Private _SERDescri As String

    Public Property SERDescri() As String
        Get
            Return _SERDescri
        End Get
        Set(ByVal value As String)
            _SERDescri = value
        End Set

    End Property

    Private _AMSUser As Integer

    Public Property AMSUser() As Integer
        Get
            Return _AMSUser
        End Get
        Set(ByVal value As Integer)
            _AMSUser = value
        End Set

    End Property




    Private _AMSAggior As Date

    Public Property AMSaggior() As Date
        Get
            Return _AMSAggior
        End Get
        Set(ByVal value As Date)
            _AMSAggior = value
        End Set
    End Property

    Private _Tabella As String
    Public Property Tabella() As String
        Get
            Return _Tabella
        End Get
        Set(ByVal value As String)
            _Tabella = value
        End Set


    End Property

End Class
