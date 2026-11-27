Imports Oracle.ManagedDataAccess.Client
Imports System.Xml
Imports System.IO
Public Class ExportDefinition
    Public Property Name As String

    Public Property Sql As String
    Public Property XmlFile As String

    Public Property RootElement As String

    Public Property RowElement As String
End Class

Public Class Form1
    Dim Queries As New List(Of ExportDefinition)

    ''' <summary>
    ''' al click del pulsante viene stabilita la connessione al database Oracle e vengono eseguite le query definite nella lista Queries, esportando i risultati in file XML con struttura personalizzata
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim connString As String =
            "User Id=u5427;" &
            "Password=RTE$r$$2222%;" &
            "Data Source=(DESCRIPTION=" &
            "(ADDRESS=(PROTOCOL=TCP)(HOST=tns-edw.gbbper.priv)(PORT=1521))" &
            "(CONNECT_DATA=(SERVICE_NAME=edw_client)));"

        Try

            Using conn As New OracleConnection(connString)

                conn.Open()

                MessageBox.Show("Connessione Oracle riuscita")

                Dim sql As String = "SELECT SYSDATE FROM DUAL"

                Using cmd As New OracleCommand(sql, conn)

                    Dim dataOra As Object = cmd.ExecuteScalar()

                    MessageBox.Show(dataOra.ToString())


                    For Each export In Queries



                        Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - Elaborazione {export.Name}")



                        ExportQueryToXml(conn, export.Sql, export.XmlFile, export.RootElement, export.RowElement)



                    Next

                End Using

            End Using


        Catch ex As Exception

            MessageBox.Show(ex.Message, "Errore")

        End Try

    End Sub
    ''' <summary>
    ''' Espoprta il risultato di una query SQL in un file XML con struttura personalizzata
    ''' </summary>
    ''' <param name="conn"></param>
    ''' <param name="sql"></param>
    ''' <param name="xmlFile"></param>
    ''' <param name="rootElement"></param>
    ''' <param name="rowElement"></param>
    Public Shared Sub ExportQueryToXml(
        conn As OracleConnection,
        sql As String,
        xmlFile As String,
        rootElement As String,
        rowElement As String)

        Dim settings As New XmlWriterSettings With {
            .Indent = True,
            .Encoding = System.Text.Encoding.UTF8
        }

        Using writer As XmlWriter = XmlWriter.Create(xmlFile, settings)

            writer.WriteStartDocument()
            writer.WriteStartElement(rootElement)

            Using cmd As New OracleCommand(sql, conn)

                cmd.CommandTimeout = 0

                Using rd As OracleDataReader = cmd.ExecuteReader()

                    While rd.Read()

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

    End Sub
    ''' <summary>
    ''' All'avvio del form vengono inizializzate le query da eseguire e i relativi parametri per l'esportazione in XML
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load


        Queries.Add(New ExportDefinition With {
                     .Name = "Dipendenti",
                    .Sql = "SELECT * FROM dwil_leo.ws_leo_dipendente where descstato not in ('CESSATO','NON IN FORZA')",
                     .XmlFile = "C:\temp\dipedenti.xml",
                     .RootElement = "Dipendenti",
                     .RowElement = "Dipendente"
                     })





        Queries.Add(New ExportDefinition With {
                     .Name = "strutturabanca",
                    .Sql = "
    Select 
    istituto_cd,
    id_cd,
    id_padre_cd,
    stato_cd,
    descrizione_dl,
    descrizione_breve_ds,
    codice_categoria_cd,
    categoria_ds,
    codice_livello_cd,
    livello_ds,
    data_apertura_dt,
    data_chiusura_dt,
    cab_cd,
    data_patrono_dt,
    patrono_ds,
    codice_nazione_cd,
    nazione_ds,
    codice_regione_cd,
    regione_ds,
    codice_provincia_cd,
    provincia_ds,
    codice_citta_cd,
    citta_ds,
    frazione_ds,
    cap_cd

FROM
    dwil_uog.uog12_uo_gruppo where stato_cd not in ('D','W')",
                     .XmlFile = "C:\temp\strutturabancaN.xml",
                     .RootElement = "UnitaOrganizzative",
                     .RowElement = "UnitaOrganizzativa"
                     })

        Queries.Add(New ExportDefinition With {
                     .Name = "AttributiUOG",
                    .Sql = "SELECT
    attr.id_cd,
    attr.codice_attributo_cd,
    attr.attributo_ds,
    attr.valore_ds,
    attr.note_ds
FROM
    dwil_uog.uog12_attr_gruppo attr
                    join dwil_uog.uog12_uo_gruppo uog on uog.id_cd=attr.id_cd
                    where attr.codice_attributo_cd='DESCRIZIONE_TEAM' and uog.stato_cd not in ('D','W')",
                    .XmlFile = "c:\temp\AttrStrutturaBancaN.xml",
                     .RootElement = "Attributi",
                     .RowElement = "Attributo"
                     })





    End Sub
End Class