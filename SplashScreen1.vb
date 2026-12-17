Public NotInheritable Class SplashScreen1
    Declare Function SendMessage Lib "user32.dll" Alias "SendMessageA" (ByVal hWnd As IntPtr, ByVal msg As Integer, ByVal wParam As Integer, ByRef lParam As POINT) As Integer

    Const EM_GETSCROLLPOS As Integer = 1245
    Const EM_SETSCROLLPOS As Integer = 1246

    Structure POINT
        Dim x As Integer
        Dim y As Integer
    End Structure
    'TODO: This form can easily be set as the splash screen for the application by going to the "Application" tab
    '  of the Project Designer ("Properties" under the "Project" menu).


    Private Sub SplashScreen1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Set up the dialog text at runtime according to the application's assembly information.  

        'TODO: Customize the application's assembly information in the "Application" pane of the project 
        '  properties dialog (under the "Project" menu).

        'Application title
        If My.Application.Info.Title <> "" Then
            ApplicationTitle.Text = My.Application.Info.Title
        Else
            'If the application title is missing, use the application name, without the extension
            ApplicationTitle.Text = System.IO.Path.GetFileNameWithoutExtension(My.Application.Info.AssemblyName)
        End If

        'Format the version information using the text set into the Version control at design time as the
        '  formatting string.  This allows for effective localization if desired.
        '  Build and revision information could be included by using the following code and changing the 
        '  Version control's designtime text to "Version {0}.{1:00}.{2}.{3}" or something similar.  See
        '  String.Format() in Help for more information.
        '
        '    Version.Text = System.String.Format(Version.Text, My.Application.Info.Version.Major, My.Application.Info.Version.Minor, My.Application.Info.Version.Build, My.Application.Info.Version.Revision)

        Version.Text = System.String.Format(Version.Text, My.Application.Info.Version.Major, My.Application.Info.Version.Minor, My.Application.Info.Version.Build, My.Application.Info.Version.Revision)

        'Copyright info
        Copyright.Text = My.Application.Info.Copyright





        Dim strInfodiUpdate As String = "" & vbCrLf & vbCrLf

        strInfodiUpdate &= "20200519 ottimizzazione della finestra dei dettagli dei dipendenti e rimozione di colonne non utili  " & vbCrLf
        strInfodiUpdate &= "20201101 rilascio modulo gestione server" & vbCrLf
        strInfodiUpdate &= "20201215 ottimizzazione delle form in gestione server" & vbCrLf
        strInfodiUpdate &= "20210127 creazione log  con scroll per le modifiche nel form splashscreen" & vbCrLf
        strInfodiUpdate &= "20210127 implementato recupero ip da nome dns" & vbCrLf
        strInfodiUpdate &= "20210128 correezione per recupero nome utenza" & vbCrLf
        strInfodiUpdate &= "20210128 gestione nuovo campo univoco su tabell caratteristiche. In caratteristiche server si possono aggiungere adesso più record di caratteristiche dello stesso tipo (es disco) a seconda del valore del nuovo campo " & vbCrLf
        strInfodiUpdate &= "20210128 aggiunta modifica campi tabelle di join" & vbCrLf
        strInfodiUpdate &= "20210503 aggiunto messaggio di errore su estrazione excel" & vbCrLf
        strInfodiUpdate &= "20211116 integrazione informazioni sui team" & vbCrLf
        strInfodiUpdate &= "20220916 modifica file ini per aggiornamento db a cui ci si può collegare" & vbCrLf
        strInfodiUpdate &= "20230929 modifica in lostfocus per la ricerca degli utenti e delle uop" & vbCrLf
        strInfodiUpdate &= "20231201 visualizzazione dei dati delle tabelle pulite provenienti dai webservice" & vbCrLf
        strInfodiUpdate &= "20250116 recupero dei dati di struttura e personale attraverso file XML" & vbCrLf
        strInfodiUpdate &= "20250122 Varie ottimizzazioni lato XML" & vbCrLf
        strInfodiUpdate &= "20250123 Correzioni grafiche" & vbCrLf
        strInfodiUpdate &= "20250127 Gestione errori da file XML" & vbCrLf
        strInfodiUpdate &= "20250128 Parametrizzazione nomi file XML da file app.config" & vbCrLf
        strInfodiUpdate &= "20250130 Aggiunta form con definizioni dei file XML Creazione Classe File XML Velocizzazione lettura XML" & vbCrLf
        strInfodiUpdate &= "20250226 Aggiunta a classe XML il numero di record" & vbCrLf
        strInfodiUpdate &= "20250307 Aggiunta ricerca per teams (solo da origine xml)" & vbCrLf
        strInfodiUpdate &= "20250328 Aggiunta rimozione riferimenti a db di sphera" & vbCrLf
        strInfodiUpdate &= "20250702 Imnplementata copia in locale su percorso recuperato da config. In alcuni casi di errori nei file sorgente mantiene gli ultimi disponibili in locale" & vbCrLf
        strInfodiUpdate &= "20260710 Salvataggio ultimo accesso su file xml e aggiunta finestra con esposizione xml" & vbCrLf
        strInfodiUpdate &= "20260901 gestione ridimensionamento in split della finestra dell'albero e degli utenti " & vbCrLf
        strInfodiUpdate &= "20261002 recupero dati da dwh, aggiunta form per password oracle" & vbCrLf
        strInfodiUpdate &= "20261009 migliorata costruzione liste per velocizzare il caricamento" & vbCrLf
        strInfodiUpdate &= "20261012 rimozione riferimenti a uopid e aggiunta del CED alle filiali" & vbCrLf
        strInfodiUpdate &= "20261014 modifica menu di caricamento con la possibilità di forzare il caricamento di una nuova versione di XML sul server" & vbCrLf
        strInfodiUpdate &= "20261020 ottimizzazione codice e correzione piccole anomalie" & vbCrLf
        strInfodiUpdate &= "20261028 pulizia del codice da vecchie sub e function" & vbCrLf
        strInfodiUpdate &= "20261110 Aggiunta dell'albero dei processi, riorganizzazione dell'aggiornamento dei dati" & vbCrLf
        strInfodiUpdate &= "20261112 Corretto bug su caricamento dizionari che causava duplicazione dipendenti e aggiornamento su label menù e su impostazioni form secondarie"
        strInfodiUpdate &= "20261117 Separazioni procedure Excel in modulo separato, ottimizzata estrazione, corrette intestazioni estrazioni Excel, puliza del codice e ottimizzazioni varie " & vbCrLf
        strInfodiUpdate &= "20261118 Aggiunta salvataggio delle posizioni e dimensioni delle finestre secondarie, aggiunta log su test configurazioni oracle" & vbCrLf
        strInfodiUpdate &= "20261120 aggiunta log per gestione memoria e correzioi sui caricamenti" & vbCrLf
        strInfodiUpdate &= "20261121 ottimizzazione report dei processi, correzioni di label varie, ripristino ordinamento su descrizione colonne dipendenti" & vbCrLf
        strInfodiUpdate &= "20261127 aggiunta codice a github" & vbCrLf
        strInfodiUpdate &= "20261201 creazione prima bozza per schedulazione" & vbCrLf
        strInfodiUpdate &= "20261202 ricerca su schedulazione e correzione bug" & vbCrLf
        strInfodiUpdate &= "20261204 aggiunta campo note a definizione della classe piano e toupper per tutti i codici Fase e Piano"
        strInfodiUpdate &= "20261217 aggiunta separazione piani per progetti"

        Me.TextBoxDescription.AppendText(strInfodiUpdate) ''My.Application.Info.Description
        Timer1.Enabled = True
    End Sub


    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        'Me.Close()

        Dim p As New Point
        SendMessage(TextBoxDescription.Handle, EM_GETSCROLLPOS, 0, p)
        p.y += 1
        SendMessage(TextBoxDescription.Handle, EM_SETSCROLLPOS, 0, p)

    End Sub





    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Visible = False
    End Sub


End Class
