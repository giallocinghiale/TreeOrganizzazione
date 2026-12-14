Imports System.Xml.Serialization
''' <summary>
''' descrive un piano di lavoro e le fasi associate al piano
''' </summary>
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
    ''' <summary>
    ''' Cancella il piano di lavoro impostando lo stato a CANCELLATO e aggiornando i campi ModificatoDa e DataUltimaModifica
    ''' </summary>
    ''' <param name="utente"></param>
    Public Sub Cancella(
        utente As String)

        Stato = Enumerazioni.CANCELLATO

        ModificatoDa = utente

        DataUltimaModifica = Now

    End Sub
    ''' <summary>
    ''' Ripristina il piano di lavoro impostando lo stato a ATTIVO e aggiornando i campi ModificatoDa e DataUltimaModifica
    ''' </summary>
    ''' <param name="utente"></param>
    Public Sub Ripristina(
        utente As String)

        Stato = Enumerazioni.ATTIVO

        ModificatoDa = utente

        DataUltimaModifica = Now

    End Sub

End Class