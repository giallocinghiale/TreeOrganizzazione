Imports System.IO
Imports System.Net.WebRequestMethods
Imports System.Xml
Imports Oracle.ManagedDataAccess.Client

Module OracleToXML
    'definisce la struttura per le query da esportare
    Public Class ExportDefinition
        Public Property Name As String

        Public Property Sql As String
        Public Property XmlFile As String

        Public Property RootElement As String

        Public Property RowElement As String
    End Class
    'definisce la struttura per la connessione a Oracle
    Public Class OracleConn
        Public Property UserId As String
        Public Property Password As String
        Public Property DataSource As String

    End Class
    'definisce la lista delle query da esportare
    ReadOnly Queries As New List(Of ExportDefinition)

    ''' <summary>
    ''' avvia il processo di esportazione da Oracle a XML
    ''' </summary>
    Public Sub AvviaOracleToXML()
        Try


            'definisce le query da esportare
            Call DefinisciQuery()
            'connetti a Oracle e scarica i dati
            Call ConnettiEScaricaDati()
        Catch ex As Exception

            FrmTree.logger.Error("oracletoXML.AvviaOracleToXML() errore " & ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' definisce la stringa di connessione a Oracle
    ''' </summary>
    ''' <returns>stringa con i parametri di connessione</returns>

    Public Function DefinisciOracleConnectString() As String
        'definisce i parametri di connessione a Oracle recuperandoli dalle variabili globali di MDIParent1
        Try


            Dim conn As New OracleConn With {
            .UserId = MDIParent1.gCURRENTUSER,
            .Password = MDIParent1.gOracleDWHPWD,
            .DataSource = "(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=tns-edw.gbbper.priv)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=edw_client)))"
        }
            'costruisce la stringa di connessione a Oracle
            Return $"User Id={conn.UserId};Password={conn.Password};Data Source={conn.DataSource};"
        Catch ex As Exception

            Return "null"
            FrmTree.logger.Error("oracletoXML.DefinisciOracleConnectString() errore " & ex.Message)

        End Try
    End Function
    ''' <summary>
    ''' testa la connessione a Oracle restituendo True se la connessione è riuscita, False altrimenti
    ''' </summary>
    ''' <returns>risultato connessione</returns>
    Public Function TestaConnection() As Boolean
        'definisce la stringa di connessione a Oracle
        Dim ret As Boolean = True
        Try
            Dim connString As String = OracleToXML.DefinisciOracleConnectString()
            If connString <> "null" Then
                Dim conn As New OracleConnection(connString)

                'testa la connessione a Oracle
                conn.Open()
                'chiude la connessione a Oracle
                conn.Close()

            Else
                FrmTree.logger.Error("oracletoXML.TestaConnection() intercettato errore di connstring='null'")
                ret = False
            End If
            Return ret
        Catch ex As Exception
            Return False
            FrmTree.logger.Error("oracletoXML.TestaConnection() errore " & ex.Message)
        End Try

    End Function
    ''' <summary>
    ''' connette a Oracle e scarica i dati proveniente in XML    ''' 
    ''' </summary>
    Private Sub ConnettiEScaricaDati()


        Try
            'definisce la stringa di connessione a Oracle
            Dim connString = DefinisciOracleConnectString()

            FrmTree.Inizializza_ProgressBar(0, Queries.Count, "Scarica dati da oracle a XML ", Color.Red)


            Using conn As New OracleConnection(connString)
                'si collega a Oracle
                conn.Open()
                'per ogni query definita nella lista Queries, esegue la query e salva i risultati in un file XML
                For Each export In Queries



                    Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Elaborazione {export.Name}")

                    FrmTree.Incrementa_progressbar(export.XmlFile & " in corso")

                    ExportQueryToXml(conn, export.Sql, export.XmlFile, export.RootElement, export.RowElement)



                Next

                'al termine del ciclo chiude la connessione a Oracle
                conn.Close()
            End Using
            ' MessageBox.Show("scaricato XML da Oracle")


        Catch ex As Exception

            MessageBox.Show(ex.Message, "Errore")

            FrmTree.logger.Error("oracletoXML.ConnettieScaricaDati() errore " & ex.Message)
        End Try

    End Sub
    ''' <summary>
    ''' esegue la query SQL su Oracle e salva i risultati in un file XML con la struttura definita dai parametri rootElement e rowElement
    ''' </summary>
    ''' <param name="conn">string si connessione</param>
    ''' <param name="sql"> stringa della query di estrazione</param>
    ''' <param name="xmlFile">percorso e file xml di destinazione</param>
    ''' <param name="rootElement">il nome della root</param>
    ''' <param name="rowElement">il nome delle singole righe</param>
    Private Sub ExportQueryToXml(
            conn As OracleConnection,
            sql As String,
            xmlFile As String,
            rootElement As String,
            rowElement As String)
        Try
            'oggetto per la scrittura del file XML con indentazione e codifica UTF-8
            Dim settings As New XmlWriterSettings With {
                .Indent = True,
                .Encoding = System.Text.Encoding.UTF8
            }

            Using writer As XmlWriter = XmlWriter.Create(xmlFile, settings)
                'inizializza il documento XML e scrive l'elemento radice
                writer.WriteStartDocument()
                writer.WriteStartElement(rootElement)
                'esegue la query SQL su Oracle e legge i risultati
                Using cmd As New OracleCommand(sql, conn)

                    cmd.CommandTimeout = 0

                    Using rd As OracleDataReader = cmd.ExecuteReader()
                        'fino a quando ci sono righe da leggere, scrive ogni riga nel file XML
                        While rd.Read()
                            'scrive l'elemento riga e i campi della riga corrente sul file XML
                            writer.WriteStartElement(rowElement)

                            For i As Integer = 0 To rd.FieldCount - 1

                                Dim nomeCampo As String = rd.GetName(i)

                                writer.WriteStartElement(nomeCampo)

                                If Not rd.IsDBNull(i) Then
                                    writer.WriteString(rd(i).ToString())
                                End If

                                writer.WriteEndElement()

                            Next

                            writer.WriteEndElement()

                        End While

                    End Using

                End Using

                writer.WriteEndElement()
                writer.WriteEndDocument()

            End Using
        Catch ex As Exception

            MessageBox.Show(ex.Message, "Errore")

            FrmTree.logger.Error("oracletoXML.ExportQueryToXml() errore " & ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' definisce le query da esportare in XML
    ''' </summary>
    Private Sub DefinisciQuery()


        Queries.Add(New ExportDefinition With {
                         .Name = "Dipendenti",
                        .Sql = "SELECT
abi as ""c_abi_Di_Appartenenza"",
'' as ""s_azienda_Di_Appartenenza"",
cod_posizione as ""c_cod_Posizione"",
cognome_cd as ""s_cognome"",
null as ""d_data_Inizio_Posizione"",
null as ""d_data_Inizio_Responsabilita"",
null as ""d_data_Inizio_Stato"",
des_posizione as ""s_descr_Posizione"",
descstato as ""s_descr_Stato"",
null as ""s_email"",
id_ced as ""c_id_Unita_Organizzativa"",
incarico_principale as ""f_is_Incarico_Principale"",
matricola as ""c_matricola"",
nome_cd as ""s_nome"",
stato as ""c_stato""
FROM
    dwil_leo.ws_leo_dipendente where descstato not in ('CESSATO','NON IN FORZA')",
                         .XmlFile = "C:\temp\DipendentiGruppoORA.xml",
                         .RootElement = "Dipendenti",
                         .RowElement = "Dipendente"
                         })





        Queries.Add(New ExportDefinition With {
                         .Name = "strutturabanca",
                        .Sql = "
    Select 
    istituto_cd as ""c_institute"",
    id_cd as ""c_id"",
    id_padre_cd as ""c_parent"",
    stato_cd as ""stato_cd"",
    descrizione_dl as ""s_description"",
    descrizione_breve_ds as ""s_description_Short"",
    codice_categoria_cd as ""c_category"",
    categoria_ds as ""s_category_Name"",
    codice_livello_cd as ""c_level"",
    livello_ds as ""s_level_Name"",
    data_apertura_dt as ""d_open_Date"",
    data_chiusura_dt as ""d_close_Date"",
    stato_cd as ""c_status""
FROM
    dwil_uog.uog12_uo_gruppo where stato_cd not in ('D','W') and x_current_fl='Y'",
                         .XmlFile = "C:\temp\strutturabancaORA.xml",
                         .RootElement = "UnitaOrganizzative",
                         .RowElement = "UnitaOrganizzativa"
                         })

        Queries.Add(New ExportDefinition With {
                         .Name = "AttributiUOG",
                        .Sql = "SELECT
    attr.id_cd as ""organizationalUnitId"",
    attr.codice_attributo_cd as ""attributeId"",
    --attr.attributo_ds as ""attributo_ds"",
    attr.valore_ds as ""valueText""
    --attr.note_ds as ""note_ds""
FROM
    dwil_uog.uog12_attr_gruppo attr
                    join dwil_uog.uog12_uo_gruppo uog on uog.id_cd=attr.id_cd
                    where   attr.codice_attributo_cd IN  ('DESCRIZIONE_TEAM','CONTR_ACC') and uog.stato_cd not in ('D','W') and uog.x_current_fl='Y' and attr.x_current_fl='Y'",
                        .XmlFile = "c:\temp\AttrStrutturaBancaORA.xml",
                         .RootElement = "Attributi",
                         .RowElement = "Attributo"
                         })

        Queries.Add(New ExportDefinition With {
        .Name = "IncDip",
              .Sql = "WITH dip AS (
    SELECT *
    FROM dwil_leo.ws_leo_dipendente
    WHERE descstato NOT IN ('CESSATO', 'NON IN FORZA')
    
)
SELECT
    NULL AS ""aData"",
    'GEST_RIS' AS ""categoria"",
    'RUOLO' AS ""codice"",
    cod_posizione AS ""codValore"",
    NULL AS ""daData"",
    cod_posizione AS ""codPosizione"",
    des_posizione AS ""desValore"",
    id_ced AS ""idUnitaOrganizzativa"",
    matricola AS ""matricola""
FROM dip
where cod_posizione is not null

UNION ALL

SELECT
    NULL,
    'GEST_RIS',
    'TEAM',
    cod_team,
    NULL,
    cod_posizione,
    des_team,
    id_ced,
    matricola
FROM dip
where cod_team is not null

UNION ALL

SELECT
    NULL,
    'GEST_RIS',
    'VICARIATO',
    cod_qualifica,
    NULL,
    cod_posizione,
    descr_qualifica,
    id_ced,
    matricola
FROM dip where descr_qualifica is not null
order by 4  desc                         ",
                          .XmlFile = "c:\temp\IncaricoDipORA.xml",
                         .RootElement = "Incarichi",
                         .RowElement = "Incarico"
        })

        Queries.Add(New ExportDefinition With {
                                 .Name = "AlberoProcessi",
                                .Sql = "SELECT
    ambito_cd                 ,
    amm_contabile_fl          ,
    area_ds                   ,
    fase_ds                   ,
    finalita_processo_dl      ,
    id_albero_processi_cd     ,
    id_area_cd                ,
    id_fase_cd                ,
    id_macroprocesso_cd       ,
    id_macro_process_owner_cd ,
    id_padre_albero_proc_cd   ,
    id_process_expert_cd      ,
    id_processo_cd            ,
    id_process_owner_cd       ,
    id_service_type_i_cd      ,
    id_sottoprocesso_cd       ,
    inizio_validita_dt        ,
    istituto_cd               ,
    macroprocesso_ds          ,
    processo_ds               ,
    rilevanza_231_01_fl       ,
    sottoprocesso_ds              
FROM
    dwoil_grc.grc1_albero_processi where stato_cd ='Ufficiale' ",
                                .XmlFile = "c:\temp\AlbProc.xml",
                                 .RootElement = "Processi",
                                 .RowElement = "Processo"
                                 })

    End Sub



End Module
