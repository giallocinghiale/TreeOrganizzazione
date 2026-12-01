Option Strict On
Option Explicit On

Imports System.Xml.Serialization

<Serializable>
<XmlRoot("Scheduler")>
Public Class ClassScheduler

    Public Sub New()

        Piani = New List(Of ClassPiano)

    End Sub

    <XmlArray("Piani")>
    <XmlArrayItem("Piano")>
    Public Property Piani As List(Of ClassPiano)

#Region "Ricerca"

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

    Public Function GetPianiAttivi() As List(Of ClassPiano)

        Return Piani.Where(
            Function(p) p.Stato = Enumerazioni.ATTIVO
            ).ToList()
    End Function

Public Function GetPianiCancellati() As List(Of ClassPiano)

        Return Piani.Where(
            Function(p) p.Stato = Enumerazioni.CANCELLATO
            ).ToList()
    End Function

#End Region

#Region "Statistiche"

    <XmlIgnore>
    Public ReadOnly Property NumeroPiani As Integer

        Get

            Return Piani.Count

        End Get

    End Property

    <XmlIgnore>
    Public ReadOnly Property NumeroPianiAttivi As Integer

        Get

            Return Piani.
            Where(Function(p) p.Stato = Enumerazioni.ATTIVO).
            Count()

        End Get

    End Property

    <XmlIgnore>
    Public ReadOnly Property NumeroFasi As Integer

        Get

            Return Piani.Sum(Function(p) p.Fasi.Count)

        End Get

    End Property

#End Region

End Class
