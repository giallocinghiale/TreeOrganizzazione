Imports System.ComponentModel
Imports System.IO
Imports System.Text.Json

<Serializable>
Public Class FormSettings

    Public Property Left As Integer
    Public Property Top As Integer
    Public Property Width As Integer
    Public Property Height As Integer
    Public Property WindowState As FormWindowState

End Class
''' <summary>
''' classe base per form persistenti, che salvano e ripristinano automaticamente le impostazioni di posizione e dimensione in un file JSON nella cartella di configurazione dell'applicazione
''' </summary>
Public Class FormPersistente
    Inherits Form

    Private Shared ReadOnly _forms As New List(Of FormPersistente)
    Private Shared _handlerRegistrato As Boolean

    Private _impostazioniCaricate As Boolean
    ''' <summary>
    ''' è in esecuzione in modalità design-time (Visual Studio) o runtime (applicazione compilata)
    ''' </summary>
    ''' <returns></returns>
    Private Shared Function IsDesignTime() As Boolean

        Return LicenseManager.UsageMode = LicenseUsageMode.Designtime

    End Function
    ''' <summary>
    ''' nuovo costruttore che registra il form nella lista dei form persistenti 
    ''' e aggiunge l'handler per l'evento ApplicationExit se non già registrato
    ''' </summary>
    Public Sub New()

        MyBase.New()

        If IsDesignTime() Then Exit Sub

        SyncLock _forms

            _forms.Add(Me)

            If Not _handlerRegistrato Then

                AddHandler Application.ApplicationExit,
                    AddressOf OnApplicationExit

                _handlerRegistrato = True

            End If

        End SyncLock

    End Sub
    ''' <summary>
    ''' configurazione della cartella di salvataggio dei file di configurazione, che si trova in %AppData%\TreeOrg
    ''' </summary>
    ''' <returns></returns>
    Private Shared ReadOnly Property ConfigFolder As String

        Get

            Return Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                "TreeOrg")

        End Get

    End Property
    ''' <summary>
    ''' recupera il percorso completo del file di configurazione per il form corrente,
    ''' che si trova in %AppData%\TreeOrg\NomeForm.json
    ''' </summary>
    ''' <returns></returns>
    Private ReadOnly Property ConfigFile As String

        Get

            Return Path.Combine(
                ConfigFolder,
                $"{Me.Name}.json")

        End Get

    End Property
    ''' <summary>
    ''' in onload del form, ripristina le impostazioni salvate in precedenza
    ''' </summary>
    ''' <param name="e"></param>
    Protected Overrides Sub OnLoad(e As EventArgs)

        MyBase.OnLoad(e)

        If IsDesignTime() Then Exit Sub

        RipristinaImpostazioni()

        _impostazioniCaricate = True

    End Sub

    ''' <summary>
    ''' sulla chiusura del form, salva le impostazioni correnti
    ''' </summary>
    ''' <param name="e"></param>
    Protected Overrides Sub OnFormClosing(
        e As FormClosingEventArgs)

        If Not IsDesignTime() Then

            SalvaImpostazioni()

        End If

        MyBase.OnFormClosing(e)

    End Sub

    ''' <summary>
    ''' in dispose, rimuove il form dalla lista dei form persistenti
    ''' </summary>
    ''' <param name="disposing"></param>
    Protected Overrides Sub Dispose(
        disposing As Boolean)

        If disposing AndAlso Not IsDesignTime() Then

            SyncLock _forms

                _forms.Remove(Me)

            End SyncLock

        End If

        MyBase.Dispose(disposing)

    End Sub

    ''' <summary>
    ''' in uscita dell'applicazione, salva le impostazioni di tutti i form persistenti ancora aperti
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Shared Sub OnApplicationExit(
        sender As Object,
        e As EventArgs)

        SyncLock _forms

            For Each frm In _forms.ToList()

                Try

                    frm.SalvaImpostazioni()

                Catch
                End Try

            Next

        End SyncLock

    End Sub
    ''' <summary>
    ''' salva le impostazioni correnti del form in un file JSON nella cartella di configurazione
    ''' </summary>
    Protected Friend Sub SalvaImpostazioni()

        If IsDesignTime() Then Exit Sub

        If Not _impostazioniCaricate Then Exit Sub

        Try

            If Not Directory.Exists(ConfigFolder) Then

                Directory.CreateDirectory(ConfigFolder)

            End If

            Dim bounds As Rectangle

            If Me.WindowState = FormWindowState.Normal Then

                bounds = Me.Bounds

            Else

                bounds = Me.RestoreBounds

            End If

            Dim dati As New FormSettings With {
                .Left = bounds.Left,
                .Top = bounds.Top,
                .Width = bounds.Width,
                .Height = bounds.Height,
                .WindowState = Me.WindowState
            }

            Dim json =
                JsonSerializer.Serialize(
                    dati,
                    New JsonSerializerOptions With {
                        .WriteIndented = True
                    })

            File.WriteAllText(
                ConfigFile,
                json)

        Catch
        End Try

    End Sub

    ''' <summary>
    ''' ripristina le impostazioni salvate del form da un file JSON nella cartella di configurazione,
    ''' se il file esiste e le impostazioni sono valide
    ''' </summary>
    Private Sub RipristinaImpostazioni()

        If IsDesignTime() Then Exit Sub

        Try

            If Not File.Exists(ConfigFile) Then Exit Sub

            Dim json =
                File.ReadAllText(ConfigFile)

            Dim dati =
                JsonSerializer.Deserialize(Of FormSettings)(
                    json)

            If dati Is Nothing Then Exit Sub

            Dim rect As New Rectangle(
                dati.Left,
                dati.Top,
                dati.Width,
                dati.Height)

            Dim visibile =
                Screen.AllScreens.Any(
                    Function(s)
                        s.WorkingArea.IntersectsWith(rect)
                    End Function)

            If visibile Then

                Me.StartPosition =
                    FormStartPosition.Manual

                Me.SetBounds(
                    dati.Left,
                    dati.Top,
                    dati.Width,
                    dati.Height)

                Me.WindowState =
                    dati.WindowState

            End If

        Catch
        End Try

    End Sub

End Class



'Imports System.IO
'Imports System.Text.Json

'<Serializable>
'Public Class FormSettings

'    Public Property Left As Integer
'    Public Property Top As Integer
'    Public Property Width As Integer
'    Public Property Height As Integer
'    Public Property WindowState As FormWindowState

'End Class

'Public Class FormPersistente
'    Inherits Form

'    Private Shared ReadOnly _forms As New List(Of FormPersistente)
'    Private Shared _handlerRegistrato As Boolean = False
'    Private _impostazioniCaricate As Boolean = False

'    ''' <summary>
'    ''' nuovo costruttore che registra il form nella lista dei form persistenti e 
'    ''' aggiunge l'handler per l'evento ApplicationExit se non già registrato
'    ''' </summary>
'    Public Sub New()

'        SyncLock _forms

'            _forms.Add(Me)

'            If Not _handlerRegistrato Then

'                AddHandler Application.ApplicationExit,
'                    AddressOf OnApplicationExit

'                _handlerRegistrato = True

'            End If

'        End SyncLock

'    End Sub

'    ''' <summary>
'    ''' configurazione della cartella di salvataggio dei file di configurazione, che si trova in %AppData%\NomeApplicazione
'    ''' </summary>

'    Private Shared ReadOnly ConfigFolder As String =
'        Path.Combine(
'            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
'            Application.ProductName)

'    ''' <summary>
'    ''' definisce il percorso completo del file di configurazione per il form corrente, che si trova in %AppData%\NomeApplicazione\NomeForm.json
'    ''' </summary>
'    ''' <returns></returns>
'    Private ReadOnly Property ConfigFile As String
'        Get
'            Return Path.Combine(ConfigFolder, $"{Me.Name}.json")
'        End Get
'    End Property

'    ''' <summary>
'    ''' al caricamento del form, ripristina le impostazioni salvate in precedenza
'    ''' </summary>
'    ''' <param name="e"></param>
'    Protected Overrides Sub OnLoad(e As EventArgs)

'        MyBase.OnLoad(e)

'        RipristinaImpostazioni()

'        _impostazioniCaricate = True

'    End Sub

'    ''' <summary>
'    ''' al momento della chiusura del form, salva le impostazioni correnti
'    ''' </summary>
'    ''' <param name="e"></param>
'    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
'        Debug.Print("FormPersistente.OnFormClosing: " & Me.Name)
'        SalvaImpostazioni()

'        MyBase.OnFormClosing(e)

'    End Sub

'    ''' <summary>
'    ''' in Dispose, rimuove il form dalla lista dei form persistenti
'    ''' </summary>
'    ''' <param name="disposing"></param>
'    Protected Overrides Sub Dispose(disposing As Boolean)

'        If disposing Then

'            SyncLock _forms
'                _forms.Remove(Me)
'            End SyncLock

'        End If

'        MyBase.Dispose(disposing)

'    End Sub

'    ''' <summary>
'    ''' alla chiusura dell'applicazione, salva le impostazioni di tutti i form persistenti ancora aperti
'    ''' </summary>
'    ''' <param name="sender"></param>
'    ''' <param name="e"></param>
'    Private Shared Sub OnApplicationExit(
'        sender As Object,
'        e As EventArgs)

'        SyncLock _forms

'            For Each frm In _forms.ToList()

'                Try
'                    frm.SalvaImpostazioni()
'                Catch
'                    ' eventuale logging
'                End Try

'            Next

'        End SyncLock

'    End Sub
'    ''' <summary>
'    ''' salva le impostazioni correnti del form in un file JSON nella cartella di configurazione
'    ''' </summary>
'    Protected Friend Sub SalvaImpostazioni()

'        If Not _impostazioniCaricate Then

'            Exit Sub

'        End If

'        Try

'            If Not Directory.Exists(ConfigFolder) Then
'                Directory.CreateDirectory(ConfigFolder)
'            End If

'            Dim bounds As Rectangle

'            If Me.WindowState = FormWindowState.Normal Then
'                bounds = Me.Bounds
'            Else
'                bounds = Me.RestoreBounds
'            End If

'            Dim dati As New FormSettings With {
'                .Left = bounds.Left,
'                .Top = bounds.Top,
'                .Width = bounds.Width,
'                .Height = bounds.Height,
'                .WindowState = Me.WindowState
'            }

'            Dim json = JsonSerializer.Serialize(
'                dati,
'                New JsonSerializerOptions With {
'                    .WriteIndented = True
'                })

'            File.WriteAllText(ConfigFile, json)

'        Catch ex As Exception

'            ' logger.Error(ex)

'        End Try

'    End Sub

'    ''' <summary>
'    ''' ripristina le impostazioni salvate del form da un file JSON nella cartella di configurazione, se il file esiste e le impostazioni sono valide
'    ''' </summary>
'    Private Sub RipristinaImpostazioni()

'        Try

'            If Not File.Exists(ConfigFile) Then Exit Sub

'            Dim json = File.ReadAllText(ConfigFile)

'            Dim dati =
'                JsonSerializer.Deserialize(Of FormSettings)(json)

'            If dati Is Nothing Then Exit Sub

'            Dim rect As New Rectangle(
'                dati.Left,
'                dati.Top,
'                dati.Width,
'                dati.Height)

'            Dim visibile =
'                Screen.AllScreens.Any(
'                    Function(s) s.WorkingArea.IntersectsWith(rect))

'            If visibile Then

'                Me.StartPosition = FormStartPosition.Manual

'                Me.SetBounds(
'                    dati.Left,
'                    dati.Top,
'                    dati.Width,
'                    dati.Height)

'                Me.WindowState = dati.WindowState

'            End If

'        Catch ex As Exception

'            ' logger.Error(ex)

'        End Try

'    End Sub

'End Class
