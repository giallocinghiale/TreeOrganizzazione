Imports System.ComponentModel
Imports System.Configuration
Imports System.IO
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports log4net.Repository.Hierarchy
Imports Oracle.ManagedDataAccess.Client

Imports System.Diagnostics
Imports ADODB


'Imports System.IO
'Imports Microsoft.Office.Interop.Excel 'Before you add this reference to your project,
' you need to install Microsoft Office  find last version of this file.
'Imports Microsoft.Office.Interop
<Assembly: log4net.Config.XmlConfigurator(ConfigFile:="./Resources/Log4NetAssembly1.exe.log4net", Watch:=True)>



Public Class MDIParent1

    'Inherits FormPersistente
#If DEBUG Then
    Public In_Debug As Boolean = True
#Else
    Public In_Debug As Boolean = False
#End If

    Public filePC As ClassFileXML
    Public fileSchedulazioni As ClassFileXML

    'Public lConnessioneDB As New List(Of ConnessioneDB)
    Public intDBScelto As Integer

    ' Form instances
    Public FrmTree As FrmTree
    Public FrmUnitaOperativa As FrmUnitaOperativa
    Public FrmDipendente As FrmDipendente
    'Public FrmDettDipendenti As frmCreateModify
    'Public FrmDettUOP As frmCreateModify
    'Public ScegliData As ScegliData
    'Public frmReportProcessing As frmProcesso
    'Public frmGestioneServer As frmCreateModify
    Public frmUtentiXML As frmUtentiXML
    Public frmFileInfo As frmFileInfo
    Public SplashScreen1 As SplashScreen1

    Public gstrDataRiferimentoC As String
    ''' <summary>
    ''' Giorno precedente
    ''' </summary>
    ''' <remarks></remarks>
    Public gstrDataRiferimentoGiornoPrima As String
    Public gstrDataRiferimentoA As String
    Public gCURRENTUSER, gCURRENTDOMAIN As String
    Public gCOMPUTERNAME As String
    Public gIP, gMAC As String
    Public gPathXMLoraPWD As String
    Public gPathXMLFileoraPWD As String
    Public gOracleDWHPWD As String




    Public Shared Sub LogMemoria(testo As String)

        'GC.Collect()
        'GC.WaitForPendingFinalizers()
        'GC.Collect()

        FrmTree.logger.Info($"{testo}")

        '    $"{testo} - WorkingSet={Process.GetCurrentProcess().WorkingSet64 / 1024 / 1024:N2} MB" &
        '    $" - PrivateMemory={Process.GetCurrentProcess().PrivateMemorySize64 / 1024 / 1024:N2} MB" &
        '    $" - Managed={GC.GetTotalMemory(False) / 1024 / 1024:N2} MB")
    End Sub






    ''' <summary>
    ''' Apri il form come figlio
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ShowNewForm(ByVal sender As Object, ByVal e As EventArgs)
        ' Create a new instance of the child form.
        ' Make it a child of this MDI form before showing it.
        Dim ChildForm As New System.Windows.Forms.Form With {
            .MdiParent = Me
        }

        m_ChildFormNumber += 1
        ChildForm.Text = "Window " & m_ChildFormNumber

        ChildForm.Show()
    End Sub
    ''' <summary>
    ''' apre un file di testo
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub OpenFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim OpenFileDialog As New OpenFileDialog With {
            .InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments,
            .Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
        }
        If (OpenFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            Dim FileName As String = OpenFileDialog.FileName
            ' TODO: Add code here to open the file.
        End If
    End Sub

    Private Sub SaveAsToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim SaveFileDialog As New SaveFileDialog With {
            .InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments,
            .Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
        }

        If (SaveFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            Dim FileName As String = SaveFileDialog.FileName
            ' TODO: Add code here to save the current contents of the form to a file.
        End If
    End Sub


    Private Sub ExitToolsStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.Close()
    End Sub

    Private Sub CutToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Use My.Computer.Clipboard to insert the selected text or images into the clipboard
    End Sub

    Private Sub CopyToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Use My.Computer.Clipboard to insert the selected text or images into the clipboard
    End Sub

    Private Sub PasteToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        'Use My.Computer.Clipboard.GetText() or My.Computer.Clipboard.GetData to retrieve information from the clipboard.
    End Sub

    Private Sub ToolBarToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        '  Me.ToolStrip.Visible = Me.ToolBarToolStripMenuItem.Checked
    End Sub

    Private Sub StatusBarToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        '   Me.StatusStrip.Visible = Me.StatusBarToolStripMenuItem.Checked
    End Sub

    Private Sub CascadeToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles CascadeToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.Cascade)
    End Sub

    Private Sub TileVerticalToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles TileVerticalToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.TileVertical)
    End Sub

    Private Sub TileHorizontalToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles TileHorizontalToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.TileHorizontal)
    End Sub

    Private Sub ArrangeIconsToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ArrangeIconsToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.ArrangeIcons)
    End Sub
    ''' <summary>
    ''' chiude tutti i form figli 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CloseAllToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles CloseAllToolStripMenuItem.Click
        ' Close all child forms of the parent.
        For Each ChildForm As Form In Me.MdiChildren
            ChildForm.Close()
        Next
    End Sub

    Private m_ChildFormNumber As Integer


    ''' <summary>
    ''' all'apertura assegna ai diversi form il parent
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>

    Private Sub MDIParent1_Shown(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Shown
        FrmTree.MdiParent = Me
        FrmUnitaOperativa.MdiParent = Me
        FrmDipendente.MdiParent = Me
        'FrmDettDipendenti.MdiParent = Me
        'FrmDettUOP.MdiParent = Me
        'ScegliData.MdiParent = Me
        'frmReportProcessing.MdiParent = Me
        'frmGestioneServer.MdiParent = Me
        frmUtentiXML.MdiParent = Me
        frmFileInfo.MdiParent = Me
        frmTeam.MdiParent = Me
        SplashScreen1.MdiParent = Me
        Me.ToolStripStatusLabel.Text = "Utilizza il menu ""Carica"" per caricare i file xml disponibili"

    End Sub

    ''' <summary>
    ''' ottiene gli indirizzi IP del computer e li restituisce come stringa
    ''' </summary>
    ''' <returns>ip del pc</returns>
    Private Function OttieniIndirizziIP() As String

        Dim host = Dns.GetHostEntry(Dns.GetHostName())
        Dim sIP As String = ""
        For Each ip In host.AddressList
            If ip.AddressFamily = Sockets.AddressFamily.InterNetwork Then
                sIP += "(" & ip.ToString() & ")"
            End If
        Next
        Return sIP
    End Function
    ''' <summary>
    ''' Ottiene gli indirizzi MAC del computer e li restituisce come stringa
    ''' </summary>
    ''' <returns>MAC address del pc</returns>
    Private Function OttieniMACaddress() As String
        ' === MAC ADDRESS ===
        Dim sMAC As String = ""
        Console.WriteLine(vbCrLf & "=== MAC Address ===")
        For Each nic In NetworkInterface.GetAllNetworkInterfaces()
            If nic.OperationalStatus = OperationalStatus.Up AndAlso
               nic.NetworkInterfaceType <> NetworkInterfaceType.Loopback Then

                Dim mac = BitConverter.ToString(nic.GetPhysicalAddress().GetAddressBytes())
                sMAC += "(" & mac & ")"
            End If
        Next
        Return sMAC
    End Function

    ''' <summary>
    ''' recupera le informazioni relative a utenza e le salva su variabili globali
    ''' </summary>
    Private Sub RecuperaInfoAmbiente()
        Try

            gstrDataRiferimentoC = Format(Now, "yyyyMMdd") + "000000"
            gstrDataRiferimentoGiornoPrima = Format(DateAdd(DateInterval.Day, -1, Now()), "yyyyMMdd")
            gstrDataRiferimentoA = Format(Now, "yyyyMMdd") + "999999"
            '20210128 modificato con toupper perché può succedere che il nome del utente sia con u minuscola
            gCURRENTUSER = System.Environment.UserName.ToUpper
            gCURRENTDOMAIN = System.Environment.UserDomainName.ToUpper
            gCOMPUTERNAME = System.Environment.MachineName.ToUpper

            gIP = OttieniIndirizziIP()
            gMAC = OttieniMACaddress()


            FrmTree.logger.Info("UTENTE:" & gCURRENTDOMAIN & "\" & gCURRENTUSER)
            FrmTree.logger.Info("PC:" & gCOMPUTERNAME)
            FrmTree.logger.Info("IP:" & gIP & " MACaddr:" & gMAC)

        Catch ex As Exception
            MsgBox("RecuperaInfoAmbiente() Errore durante recupero informazioni utente e pc " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' in fase di apertura legge dall'ini e crea menu
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MDIParent1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try
            ' Initialize form instances
            FrmTree = New FrmTree()
            FrmUnitaOperativa = New FrmUnitaOperativa()
            FrmDipendente = New FrmDipendente()
            frmUtentiXML = New frmUtentiXML()
            frmFileInfo = New frmFileInfo()

            SplashScreen1 = New SplashScreen1()

            FrmTree.logger = log4net.LogManager.GetLogger("Log4NetAssembly1")

            'FrmTree.logger.Info("Avvio TreeOrg")
            LogMemoria("Avvio TreeOrg")

            FrmTree.logger.Info("")
            FrmTree.logger.Info("##############################################################")
            FrmTree.logger.Info("#                                                            #")
            FrmTree.logger.Info("#                          TREEORG                           #")
            FrmTree.logger.Info("#        Organizational Structure & Process Explorer         #")
            FrmTree.logger.Info("#                                                            #")
            FrmTree.logger.Info("##############################################################")
            FrmTree.logger.Info("# Version : " & My.Application.Info.Version.ToString())
            FrmTree.logger.Info("# User    : " & Environment.UserName)
            FrmTree.logger.Info("# Machine : " & Environment.MachineName)
            FrmTree.logger.Info("# Start   : " & Now.ToString("yyyy-MM-dd HH:mm:ss"))
            FrmTree.logger.Info("##############################################################")
            FrmTree.logger.Info("")


            '-----------------------------------------------------------------------------------------------
            FrmTree.logger.Info("Recupero Info Ambiente")
            RecuperaInfoAmbiente()
            FrmTree.logger.Info("Fine Recupero Info Ambiente")
            ' === 2. Creazione o caricamento XML ===

            FrmTree.logger.Info("Apertura file XML da " & ConfigurationManager.AppSettings("FilePathPC"))

            filePC = New ClassFileXML("PC ufficio", ConfigurationManager.AppSettings("tempfolder"), ConfigurationManager.AppSettings("Remotefolder"), ConfigurationManager.AppSettings("FilePathPC"), "Errore durante Caricamento Utenti Procedura")

            fileSchedulazioni = New ClassFileXML("FileSchedulazione", ConfigurationManager.AppSettings("tempfolder"), ConfigurationManager.AppSettings("Remotefolder"), ConfigurationManager.AppSettings("FileSchedulazioni"), "Errore")


            Dim utente As New ClassUtente(
                Environment.UserName,
                Environment.UserDomainName,
                Environment.MachineName,
                gIP,
                gMAC,
                DateTime.Now)

            ''Dim fileXML As String = "C:\Temp\Utenti.xml"
            If filePC.FileExists Then
                FrmTree.logger.Info("Aggiornamento file XML con info ambiente")
                ' Inserisce o aggiorna
                GestioneUtentiXML.SalvaOAggiornaUtente(filePC.FileName, utente)
            Else
                MsgBox("File attributi pc/utente non raggiungibile")
                FrmTree.logger.Error("File xml per info utente/pc non raggiungibile." & filePC.FileName)
                LogUltimiAccessiToolStripMenuItem.Enabled = False
            End If

            ' Legge password oracle utente se presente e la salva

            gPathXMLoraPWD = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TreeOrganizzazione")
            gPathXMLFileoraPWD = Path.Combine(gPathXMLoraPWD, "pwdora.xml")
            If IO.Directory.Exists(gPathXMLoraPWD) Then
                If IO.File.Exists(gPathXMLFileoraPWD) Then
                    Dim xmlfile As New LocalXML
                    gOracleDWHPWD = xmlfile.LeggiPasswordDaXml(gPathXMLFileoraPWD)
                Else
                    gOracleDWHPWD = ""
                End If
            Else
                IO.Directory.CreateDirectory(gPathXMLoraPWD)
            End If

            ''se la password oracle non è presente disabilito il menu di forzatura scarico nuovo xml
            If gOracleDWHPWD = "" Then
                Me.ForzaScaricoNuovoXMLToolStripMenuItem.Enabled = False
            End If


            If Environment.GetCommandLineArgs()(0) = "/NOTIFY" Then
                Call RiduciANotify()
            End If

            NascondiMenuinutili()
            'richiama il caricamento delle immagini
            ' Call CaricaImmagini()


            Call ModCaricamento.LoadingDati(False)

            LogMemoria("Avvio TreeOrg Terminato")
        Catch ex As Exception
            MsgBox("Errore durante l'avvio dell'applicazione, l'applicazione verrà chiusa" & ex.Message, vbCritical)
            'Chiudo l'applicazione
            End
        End Try


    End Sub
    ''' <summary>
    ''' nasconde vecchi menu non più utlizzati
    ''' </summary>
    Private Sub NascondiMenuinutili()
        'nasconde i menu relativi alle funzioni collegate al vecchio sphera
        Me.UltimiReportGeneratiToolStripMenuItem.Visible = False
        Me.VisualizzazionePersonaleToolStripMenuItem.Visible = False
        Me.DataRiferimentoToolStripMenuItem.Visible = False
        Me.ConnessioneToolStripMenuItem.Visible = False
        Me.OpzioniToolStripMenuItem.Visible = False
        Me.intDBScelto = 9
    End Sub

    ''' <summary>
    ''' in base alla voce di menu (creata automaticamente ) scelta apro la relativa connessione al db
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TSMI_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim mnu As ToolStripMenuItem
        'Dim voce As ToolStripMenuItem

        'mnu = DirectCast(sender, ToolStripMenuItem)
        '' estraggo il numero del db al quale collegarsi
        'intDBScelto = Mid(mnu.Text, 1, 1)

        'For Each voce In ConnessioneToolStripMenuItem.DropDownItems
        '    If voce.Text = mnu.Text Then
        '        voce.Checked = True
        '    Else
        '        voce.Checked = False
        '    End If
        'Next
        'ProgressBar1.Visible = True
        'RefreshConnessione(ForceXML:=False)
        'ProgressBar1.Visible = False
        ''RefreshConnessione()
    End Sub
    ''' <summary>
    ''' da richiamare ogni volta che viene modificato qualche opzione o connessione
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshConnessione(ByVal ForceXML As Boolean)

        'chiudo le finestre aperte
        FrmTree.Close()
        If FrmUnitaOperativa.Visible = True Then
            FrmUnitaOperativa.Close()
        End If
        If FrmDipendente.Visible = True Then
            FrmDipendente.Close()
        End If



        'definisco a quale mdiparent fanno riferimento i form che compongono l'applicazione
        FrmTree.MdiParent = Me
        FrmUnitaOperativa.MdiParent = Me
        FrmDipendente.MdiParent = Me

        frmUtentiXML.MdiParent = Me
        frmFileInfo.MdiParent = Me
        SplashScreen1.MdiParent = Me

        'scrivo messaggio sulla barra di status
        Me.Refresh()
        If ForceXML Then
            'richiamo la connessione scelta 
            Me.ToolStripStatusLabel.Text = ("Avvio caricamento in corso")
            Call ModCaricamento.LoadingDati(ForceXML)
        End If

    End Sub





    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        SplashScreen1.MdiParent = Me
        SplashScreen1.Visible = True

    End Sub







    Private Sub MDIParent1_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
        If Me.WindowState = FormWindowState.Minimized Then
            Call RiduciANotify()
        End If
    End Sub

    Private Sub NotifyIcon1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles NotifyIcon1.DoubleClick
        Me.Show()
        Me.WindowState = FormWindowState.Maximized
        NotifyIcon1.Visible = False
    End Sub

    Private Sub RiduciANotify()
        NotifyIcon1.Visible = True
        Me.Hide()

    End Sub

    Private Sub DataRiferimentoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DataRiferimentoToolStripMenuItem.Click

        ScegliData.MdiParent = Me
        ScegliData.Show()
    End Sub
    ''' <summary>
    ''' al click del menu impostazioni mostra la versione e il percorso dell'ini
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ImpostazioniToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ImpostazioniToolStripMenuItem.Click
        Dim strMSG As String


        Dim assem As Reflection.Assembly = Reflection.Assembly.GetEntryAssembly()
        Dim assemName As Reflection.AssemblyName = assem.GetName()
        Dim ver As Version = assemName.Version

        strMSG = "Percorso INI:" & System.Windows.Forms.Application.StartupPath & "\IKSMultiImport.ini" & vbCrLf & "Versione:" & ver.ToString()

        InputBox("Versione:" & ver.ToString() & " Percorso INI:", "", System.Windows.Forms.Application.StartupPath & "\IKSMultiImport.ini")


    End Sub


    Private Sub UnitaoperativeEPersonaleDaWSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UnitaoperativeEPersonaleDaWSToolStripMenuItem.Click
        UnitaoperativeEPersonaleDaWSToolStripMenuItem.Checked = True
        ComeDaOrganigrammaToolStripMenuItem.Checked = False
        ComeDaSpheraToolStripMenuItem.Checked = False

    End Sub


    Private Sub ComeDaOrganigrammaToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComeDaOrganigrammaToolStripMenuItem.Click
        UnitaoperativeEPersonaleDaWSToolStripMenuItem.Checked = False
        ComeDaOrganigrammaToolStripMenuItem.Checked = True
        ComeDaSpheraToolStripMenuItem.Checked = False

    End Sub

    Private Sub ComeDaSpheraToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComeDaSpheraToolStripMenuItem.Click
        UnitaoperativeEPersonaleDaWSToolStripMenuItem.Checked = False
        ComeDaOrganigrammaToolStripMenuItem.Checked = False
        ComeDaSpheraToolStripMenuItem.Checked = True

    End Sub






    Private Sub LogUltimiAccessiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogUltimiAccessiToolStripMenuItem.Click
        frmUtentiXML.MdiParent = Me
        frmUtentiXML.Show()
    End Sub

    Private Sub PasswordOracleToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PasswordOracleToolStripMenuItem.Click
        frmPwdOracle.MdiParent = Me

        frmPwdOracle.Show()
    End Sub
    ''' <summary>
    ''' al click del menu forza scarico nuovo xml chiude tutte le form aperte e richiama il caricamento dei dati da oracle forzando la creazione di un nuovo file xml
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ForzaScaricoNuovoXMLToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ForzaScaricoNuovoXMLToolStripMenuItem.Click
        ProgressBar1.Visible = True
        FrmTree.Close()
        RefreshConnessione(ForceXML:=True)
        CaricaAlberi()
        ProgressBar1.Visible = False
    End Sub



    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        ProgressBar1.Visible = True
        FrmTree.Close()
        CaricaAlberi()
        Me.ToolStripStatusLabel.Text = ("Stai usando i dati recuperati dai files XML del " & fileUO.LastWriteTime) '& " In " & strtempocaricamentoXML & " sec.")
        ProgressBar1.Visible = False
    End Sub



    Private Sub TabellaFileXMLToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TabellaFileXMLToolStripMenuItem.Click
        frmFileInfo.MdiParent = Me
        '     If intDBScelto = 9 Then
        frmFileInfo.Show()
        '     Else
        '     MsgBox("informazioni disponibili solo per connessione a XML")
        '    End If
    End Sub



    Private Sub PianiSchedulatiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PianiSchedulatiToolStripMenuItem.Click
        ApriFrmScheduler()
    End Sub

    Private Sub ApriFrmScheduler()

        FrmScheduler.MdiParent = Me
        '     If intDBScelto = 9 Then
        FrmScheduler.Show()

    End Sub



    ''' <summary>
    ''' avvia la chiusura dell'applicazione richiamando il salvataggio delle impostazioni di ogni form aperta
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem.Click
        Try

            'per ogni form aperta richiamo il salvataggio delle impostazioni
            For Each frm As Form In Me.MdiChildren

                Dim frmPersistente =
                TryCast(frm, FormPersistente)



                ' se la form esiste allora salvaleimpostazioni
                frmPersistente?.SalvaImpostazioni()

            Next

            End

        Catch ex As Exception
            FrmTree.logger.Error("ExitToolStripMenuItem_Click: Errore durante ciclo del salvataggio delle impostazioni delle singole form")
        End Try
        '   End If
    End Sub



    Private Sub MDIParent1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Debug.Print("MDIParent1_FormClosing")
    End Sub

End Class
