
Class ClassReportprocessing_Stato

    Private _Stato As String
    Private _Items As Integer ''List(Of ClassNodoReportProcessing)

    Property Stato As String
        Get
            Return _Stato
        End Get
        Set(value As String)
            _Stato = value
        End Set
    End Property

    Property Items As Integer '' List(Of ClassNodoReportProcessing)
        Get
            Return _Items
        End Get
        Set(value As Integer) '' List(Of ClassNodoReportProcessing))
            _Items = value
        End Set
    End Property

End Class
