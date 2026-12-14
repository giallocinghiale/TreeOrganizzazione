Option Strict On
Option Explicit On

Imports System.Xml.Serialization

''' <summary>
''' contiene l'elenco dei piani di lavoro e delle fasi di ciascun piano
''' </summary>
<Serializable>
<XmlRoot("Scheduler")>
Public Class ClassScheduler

    ''' <summary>
    ''' nuovo costruttore, inizializza la lista dei piani di lavoro
    ''' </summary>
    Public Sub New()

        Piani = New List(Of ClassPiano)

    End Sub

    ''' <summary>
    ''' descrive l'elenco dei piani di lavoro e delle fasi di ciascun piano
    ''' </summary>
    ''' <returns></returns>
    <XmlArray("Piani")>
    <XmlArrayItem("Piano")>
    Public Property Piani As List(Of ClassPiano)

#Region "Ricerca"
    ''' <summary>
    ''' trova un piano di lavoro in base al codice del piano, restituisce Nothing se non trovato
    ''' </summary>
    ''' <param name="codicePiano"></param>
    ''' <returns></returns>
    Public Function TrovaPiano(
        codicePiano As String) As ClassPiano

        Return Piani.
            FirstOrDefault(
                Function(p)
                    p.CodicePiano.Equals(
                        codicePiano,
                        StringComparison.OrdinalIgnoreCase)
                End Function)

    End Function
    ''' <summary>
    ''' trova una fase di un piano di lavoro in base al codice del piano e al codice della fase, restituisce Nothing se non trovato
    ''' </summary>
    ''' <param name="codicePiano"></param>
    ''' <param name="codiceFase"></param>
    ''' <returns></returns>
    Public Function TrovaFase(
        codicePiano As String,
        codiceFase As String) As ClassFase

        Dim piano =
            TrovaPiano(
                codicePiano)

        If piano Is Nothing Then

            Return Nothing

        End If

        Return piano.Fasi.
            FirstOrDefault(
                Function(f)
                    f.CodiceFase.Equals(
                        codiceFase,
                        StringComparison.OrdinalIgnoreCase)
                End Function)

    End Function

#End Region

#Region "Filtri"
    ''' <summary>
    ''' restituisce l'elenco dei piani di lavoro attivi
    ''' </summary>
    ''' <returns></returns>
    Public Function GetPianiAttivi() As List(Of ClassPiano)

        Return Piani.Where(
            Function(p) p.Stato = Enumerazioni.ATTIVO
            ).ToList()
    End Function
    ''' <summary>
    ''' restituisce l'elenco dei piani di lavoro cancellati
    ''' </summary>
    ''' <returns></returns>
    Public Function GetPianiCancellati() As List(Of ClassPiano)

        Return Piani.Where(
            Function(p) p.Stato = Enumerazioni.CANCELLATO
            ).ToList()
    End Function

#End Region

#Region "Statistiche"
    ''' <summary>
    ''' conta il numero di piani di lavoro presenti nell'elenco dei piani
    ''' </summary>
    ''' <returns></returns>
    <XmlIgnore>
    Public ReadOnly Property NumeroPiani As Integer

        Get

            Return Piani.Count

        End Get

    End Property

    ''' <summary>
    ''' conta il numero di piani di lavoro attivi presenti nell'elenco dei piani
    ''' </summary>
    ''' <returns></returns>
    <XmlIgnore>
    Public ReadOnly Property NumeroPianiAttivi As Integer

        Get

            Return Piani.
            Where(Function(p) p.Stato = Enumerazioni.ATTIVO).
            Count()

        End Get

    End Property
    ''' <summary>
    ''' conta il numero di fasi presenti nell'elenco dei piani di lavoro
    ''' </summary>
    ''' <returns></returns>
    <XmlIgnore>
    Public ReadOnly Property NumeroFasi As Integer

        Get

            Return Piani.Sum(Function(p) p.Fasi.Count)

        End Get

    End Property

#End Region

End Class
