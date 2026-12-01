Imports System.Xml.Serialization

<Serializable>
Public Class ClassFase

    <XmlAttribute>
    Public Property CodicePiano As String = ""


    <XmlAttribute>
    Public Property CodiceFase As String = ""

    <XmlElement>
    Public Property FasePrec As String = ""


    <XmlElement>
    Public Property Descrizione As String = ""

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