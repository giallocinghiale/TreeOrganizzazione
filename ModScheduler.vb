Option Strict On
Option Explicit On

Imports System.IO
Imports System.Xml.Serialization

Public Module ModScheduler

#Region "Variabili"

    Private ReadOnly _fileXml As String = MDIParent1.fileSchedulazioni.PercorsoCompletoRemoteFileName
    'Path.Combine(
    '    Application.StartupPath,
    '    "Scheduler.xml")

    Public Property Scheduler As ClassScheduler

#End Region

#Region "Inizializzazione"

    Public Sub Inizializza()

        Scheduler = Carica()

    End Sub

#End Region

#Region "File XML"

    Public Function Carica() As ClassScheduler

        Try

            If Not File.Exists(_fileXml) Then

                Return New ClassScheduler()

            End If

            Dim serializer As New XmlSerializer(
                GetType(ClassScheduler))

            Using fs As New FileStream(
                _fileXml,
                FileMode.Open)

                Return DirectCast(
                    serializer.Deserialize(fs),
                    ClassScheduler)

            End Using

        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Errore caricamento Scheduler.xml",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            Return New ClassScheduler()

        End Try

    End Function

    Public Sub Salva()

        Try

            Dim serializer As New XmlSerializer(
                GetType(ClassScheduler))

            Using fs As New FileStream(
                _fileXml,
                FileMode.Create)

                serializer.Serialize(
                    fs,
                    Scheduler)

            End Using

        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Errore salvataggio Scheduler.xml",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

#End Region

#Region "PIANI"

    Public Function TrovaPiano(
        codicePiano As String) As ClassPiano
        Dim tmppiano As ClassPiano
        tmppiano = Scheduler.Piani.Find(
                Function(p) p.CodicePiano.Trim.ToUpper = codicePiano.Trim.ToUpper)
        Return tmppiano
    End Function

    Public Function NuovoPiano(
        codicePiano As String,
        referente As String,
        descrizionePiano As String,
        schedule As String,
        orario As String,
        progetto As String,
        note As String) As ClassPiano

        If TrovaPiano(codicePiano) IsNot Nothing Then

            Throw New Exception(
                "Piano già presente.")

        End If

        Dim piano As New ClassPiano With {
            .CodicePiano = codicePiano,
            .Referente = referente,
            .DescrizionePiano = descrizionePiano,
            .Schedule = schedule,
            .Orario = orario,
            .Progetto = progetto,
            .Note = note,
        .CreatoDa = Environment.UserName,
            .DataCreazione = Now,
            .DataUltimaModifica = Now,
            .Stato = Enumerazioni.ATTIVO
        }

        Scheduler.Piani.Add(
            piano)

        Salva()

        Return piano

    End Function

    Public Sub ModificaPiano(
        piano As ClassPiano)

        piano.ModificatoDa =
            Environment.UserName

        piano.DataUltimaModifica =
            Now

        Salva()

    End Sub

    Public Sub CancellaPiano(
        codicePiano As String)

        Dim piano =
            TrovaPiano(
                codicePiano)

        If piano Is Nothing Then Exit Sub

        piano.Cancella(
            Environment.UserName)

        Salva()

    End Sub

    Public Sub RipristinaPiano(
        codicePiano As String)

        Dim piano =
            TrovaPiano(
                codicePiano)

        If piano Is Nothing Then Exit Sub

        piano.Ripristina(
            Environment.UserName)

        Salva()

    End Sub

#End Region

#Region "FASI"

    Public Function TrovaFase(
        codicePiano As String,
        codiceFase As String) As ClassFase
        Dim tempFase As ClassFase
        Dim piano =
            TrovaPiano(
                codicePiano)

        If piano Is Nothing Then Return Nothing

        tempFase = piano.Fasi.
            FirstOrDefault(Function(f) f.CodiceFase.Trim.ToUpper = codiceFase.Trim.ToUpper)


        Return tempFase

    End Function

    Public Function NuovaFase(
        codicePiano As String,
        codiceFase As String,
        fasePrec As String,
        descrizione As String) As ClassFase

        Dim piano As ClassPiano =
            TrovaPiano(
                codicePiano)

        If piano Is Nothing Then

            Throw New Exception(
                "Piano non trovato.")

        End If

        If TrovaFase(
            codicePiano,
            codiceFase) IsNot Nothing Then

            Throw New Exception(
                "Fase già presente.")

        End If

        Dim fase As New ClassFase With {
            .CodicePiano = codicePiano,
            .CodiceFase = codiceFase,
            .FasePrec = fasePrec,
            .Descrizione = descrizione,
            .CreatoDa = Environment.UserName,
            .DataCreazione = Now,
            .DataUltimaModifica = Now,
            .Stato = Enumerazioni.ATTIVO
        }

        piano.Fasi.Add(
            fase)

        Salva()

        Return fase

    End Function

    Public Sub ModificaFase(
        fase As ClassFase)

        fase.ModificatoDa =
            Environment.UserName

        fase.DataUltimaModifica =
            Now

        Salva()

    End Sub

    Public Sub CancellaFase(
        codicePiano As String,
        codiceFase As String)

        Dim fase =
            TrovaFase(
                codicePiano,
                codiceFase)

        If fase Is Nothing Then Exit Sub

        fase.Cancella(
            Environment.UserName)

        Salva()

    End Sub

    Public Sub RipristinaFase(
        codicePiano As String,
        codiceFase As String)

        Dim fase =
            TrovaFase(
                codicePiano,
                codiceFase)

        If fase Is Nothing Then Exit Sub

        fase.Ripristina(
            Environment.UserName)

        Salva()

    End Sub

#End Region

#Region "Utility"

    Public Function GetPianiAttivi() As List(Of ClassPiano)

        Return Scheduler.Piani.Where(
                Function(p) p.Stato = Enumerazioni.ATTIVO).
            ToList()

    End Function

    Public Function GetPianiCancellati() As List(Of ClassPiano)

        Return Scheduler.Piani.Where(
                Function(p) p.Stato = Enumerazioni.CANCELLATO).
            ToList()

    End Function

#End Region

End Module