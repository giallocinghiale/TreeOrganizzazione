Imports System.Xml.Serialization
''' <summary>
''' definisce una fase di un piano di lavoro e le informazioni associate alla fase
''' </summary>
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
    ''' <summary>
    ''' cancella la fase impostando lo stato a CANCELLATO e aggiornando i campi ModificatoDa e DataUltimaModifica
    ''' </summary>
    ''' <param name="utente"></param>
    Public Sub Cancella(
        utente As String)

        Stato = Enumerazioni.CANCELLATO

        ModificatoDa = utente

        DataUltimaModifica = Now

    End Sub
    ''' <summary>
    ''' cancella la fase impostando lo stato a ATTIVO e aggiornando i campi ModificatoDa e DataUltimaModifica
    ''' </summary>
    ''' <param name="utente"></param>
    Public Sub Ripristina(
        utente As String)

        Stato = Enumerazioni.ATTIVO

        ModificatoDa = utente

        DataUltimaModifica = Now

    End Sub

End Class