Imports System.Xml.Serialization

<Serializable>
Public Class ClassPiano

    <XmlAttribute>
    Public Property CodicePiano As String = ""

    <XmlElement>
    Public Property Referente As String = ""

    <XmlElement>
    Public Property DescrizionePiano As String = ""

    <XmlElement>
    Public Property Schedule As String = ""

    <XmlElement>
    Public Property Orario As String = ""

    <XmlElement>
    Public Property Progetto As String = ""

    <XmlElement>
    Public Property Note As String = ""

    <XmlElement>
    Public Property Stato As Enumerazioni =
        Enumerazioni.ATTIVO

    <XmlElement>
    Public Property CreatoDa As String = ""

    <XmlElement>
    Public Property DataCreazione As Date = Now

    <XmlElement>
    Public Property ModificatoDa As String = ""

    <XmlElement>
    Public Property DataUltimaModifica As Date = Now

    <XmlArray("Fasi")>
    <XmlArrayItem("Fase")>
    Public Property Fasi As New List(Of ClassFase)

    Public Sub Cancella(
        utente As String)

        Stato = Enumerazioni.CANCELLATO

        ModificatoDa = utente

        DataUltimaModifica = Now

    End Sub

    Public Sub Ripristina(
        utente As String)

        Stato = Enumerazioni.ATTIVO

        ModificatoDa = utente

        DataUltimaModifica = Now

    End Sub

End Class