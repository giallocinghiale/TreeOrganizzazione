'Imports log4net.Repository.Hierarchy
'''' <summary>
'''' modulo per la gestione dei report in excel.
'''' Fornisce metodi per esportare l'elenco delle unità operative e dei dipendenti in un file Excel, sia per una singola unità operativa che per tutte le unità operative sottostanti a una determinata unità operativa.
'''' </summary>
'Module ModReport
'    ''' <summary>
'    ''' Esporta l'elenco di tutte le unitaoperative sottostanti un unitaoperativa su excel
'    ''' </summary>
'    ''' <param name="pidced">unitaoperativa di partenza</param>
'    ''' <remarks></remarks>
'    Public Sub EstraiXLSuOPRamo(ByVal pidced As Integer)

'        'definisce le variabili per l'excel
'        Dim oExcel As Excel.Application
'        Dim oBook As Excel.Workbook
'        Dim oSheet As Excel.Worksheet
'        Dim iRowIndex As Integer
'        Try
'            FrmTree.logger.Info("EstraiXLSuopRamo() - Inizio")
'            'crea gli oggetti per excel
'            oExcel = CreateObject("Excel.Application")
'            oBook = oExcel.Workbooks.Add(Type.Missing)
'            oSheet = oBook.Worksheets(1)
'            'rende visibile il foglio
'            oExcel.Visible = False
'            'imposta formato testo su tutte le celle
'            oExcel.Cells.NumberFormat = "@"
'            'riga di partenza
'            iRowIndex = 1
'            'compila la testata dell'excel
'            Call TestataXLSUop(oSheet)
'            'richiama la procedura ricorsiva per la compilazione dell'excel 
'            Call DettagliXLSUopRicorsiva(oSheet, iRowIndex, pidced)
'            'formatta automaticamente le colonne per mostrare tutto il contenuto
'            oSheet.Cells.EntireColumn.AutoFit()
'            'rende visibile l'xls
'            oExcel.Visible = True
'            FrmTree.logger.Info("EstraiXLSuopRamo() - Fine")
'        Catch ex As Exception
'            MsgBox("Errore durante EstraiCLSsuOPRamo() - " & ex.Message)
'            FrmTree.logger.Error("frmtree.EstraiXLSuopRamo() - " & ex.Message)
'        End Try

'    End Sub

'    ''' <summary>
'    ''' estrae su excel i dettagli della uop
'    ''' </summary>
'    ''' <param name="osheet">nome del foglio</param>
'    ''' <param name="iRowIndex">riga su cui scrivere</param>
'    ''' <param name="pidced">idced della uop</param>
'    Private Sub DettagliXLSuop(ByRef osheet As Excel.Worksheet, ByRef iRowIndex As Integer, ByVal pidced As Integer)
'        Dim tUOPext As TreeOrganizzazione.ClassNodoUnitaOperativa
'        Try
'            'estrae il nodo di uop con idced
'            tUOPext = lNodoUnitaOperativa.Find(Function(p) p.IDced = pidced)
'            ''se non ci sono dipendente estrae solo i campi relativi alla uop

'            iRowIndex += 1
'            With tUOPext
'                osheet.Cells(iRowIndex, 1) = .Abi
'                osheet.Cells(iRowIndex, 2) = .UOPdescri
'                osheet.Cells(iRowIndex, 3) = .IDced
'                osheet.Cells(iRowIndex, 4) = .IDpadre
'                osheet.Cells(iRowIndex, 5) = .CED
'            End With

'        Catch ex As Exception
'            MsgBox("frmtree.DettagliXLSUop() - " & ex.Message)
'            FrmTree.logger.Error("frmtree.DettagliXLSUop() - " & ex.Message)
'        End Try

'    End Sub

'    ''' <summary>
'    ''' Estrae ricorsivamente il personale dalle uop gerarchicamente dipendenti
'    ''' </summary>
'    ''' <param name="osheet">foglio excel su cui scrivere</param>
'    ''' <param name="iRowIndex">posizione di partenza</param>
'    ''' <param name="pidced">idced della uop da cui estrarre</param>
'    ''' <remarks></remarks>
'    Private Sub DettagliXLSUopRicorsiva(ByRef osheet As Excel.Worksheet, ByRef iRowIndex As Integer, ByVal pidced As Integer)
'        'crea lista delle unitaoperative
'        Dim lUOPext As List(Of TreeOrganizzazione.ClassNodoUnitaOperativa)
'        Try
'            'cerca tutte le uop con idced padre uguale al nodo passato
'            lUOPext = lNodoUnitaOperativa.FindAll(Function(p) p.IDpadre = pidced)
'            'estrae su excel tutti i dipendenti del ced corrente
'            DettagliXLSuop(osheet, iRowIndex, pidced)
'            'per ogni uop nella lista delle uop dipendenti
'            For Each NodUOP In lUOPext
'                'richiama la uop per estrarre i dipendenti
'                DettagliXLSUopRicorsiva(osheet, iRowIndex, NodUOP.IDced)
'            Next
'        Catch ex As Exception
'            MsgBox("frmtree.DettagliXLSDipendentiRicorsiva() - " & ex.Message)
'            FrmTree.logger.Error("frmtree.DettagliXLSDipendentiRicorsiva() - " & ex.Message)
'        End Try

'    End Sub
'    ''' <summary>
'    ''' Estrae ricorsivamente il personale dalle uop gerarchicamente dipendenti
'    ''' </summary>
'    ''' <param name="osheet">foglio excel su cui scrivere</param>
'    ''' <param name="iRowIndex">posizione di partenza</param>
'    ''' <param name="pidced">idced della uop da cui estrarre</param>
'    ''' <remarks></remarks>
'    Private Sub DettagliXLSDipendentiRicorsiva(ByRef osheet As Excel.Worksheet, ByRef iRowIndex As Integer, ByVal pidced As Integer)
'        'crea lista delle unitaoperative
'        Dim lUOPext As List(Of TreeOrganizzazione.ClassNodoUnitaOperativa)
'        Try
'            'cerca tutte le uop con idced padre uguale al nodo passato
'            lUOPext = lNodoUnitaOperativa.FindAll(Function(p) p.IDpadre = pidced)
'            'estrae su excel tutti i dipendenti del ced corrente
'            DettagliXLSDipendenti(osheet, iRowIndex, pidced)
'            'per ogni uop nella lista delle uop dipendenti
'            For Each NodUOP In lUOPext
'                'richiama la uop per estrarre i dipendenti
'                DettagliXLSDipendentiRicorsiva(osheet, iRowIndex, NodUOP.IDced)
'            Next
'        Catch ex As Exception
'            MsgBox("frmtree.DettagliXLSDipendentiRicorsiva() - " & ex.Message)
'            FrmTree.logger.Error("frmtree.DettagliXLSDipendentiRicorsiva() - " & ex.Message)
'        End Try

'    End Sub

'    ''' <summary>
'    ''' Compila le colonne del foglio excel con la descrizione dei campi che verranno estratti
'    ''' </summary>
'    ''' <param name="osheet">foglio excel da compilare</param>
'    ''' <remarks></remarks>
'    Private Sub TestataXLSUop(ByRef osheet As Excel.Worksheet)
'        Try
'            'scrive nel foglio passato come parametro la descrizione dei campi
'            osheet.Cells(1, 1) = "ABI"
'            osheet.Cells(1, 2) = "UOPdescri"
'            ' osheet.Cells(1, 3) = "UOPcodice"
'            osheet.Cells(1, 3) = "IDced"
'            osheet.Cells(1, 4) = "IDcedPadre"
'            osheet.Cells(1, 5) = "UOPid"
'        Catch ex As Exception
'            FrmTree.logger.Error("frmtree.TestataXLSUop() - " & ex.Message)
'        End Try

'    End Sub


'    ''' <summary>
'    ''' Esporta l'elenco dei dipendenti della singola unitaoperativa su excel
'    ''' </summary>
'    ''' <param name="pIDced">IdCed dell'unità operativa</param>
'    ''' <remarks></remarks>
'    Public Sub EstraiXLSDipendentiSingolaUnita(ByVal pIDced As Integer)
'        'creazione del file excel

'        Dim oExcel As Excel.Application
'        Dim oBook As Excel.Workbook
'        Dim oSheet As Excel.Worksheet
'        Dim iRowIndex As Integer
'        Try
'            'crea gli oggetti per excel
'            oExcel = CreateObject("Excel.Application")
'            oBook = oExcel.Workbooks.Add(Type.Missing)
'            oSheet = oBook.Worksheets(1)
'            'rendo visibile
'            oExcel.Visible = False
'            'imposto tutte le celle come testo
'            oExcel.Cells.NumberFormat = "@"
'            'imposta la riga di partenza
'            iRowIndex = 1
'            'compila la testata dell'excel
'            Call TestataXLSDipendenti(oSheet)
'            'compila le righe con il personale della uop passata
'            Call DettagliXLSDipendenti(oSheet, iRowIndex, pIDced)
'            'formatta automaticamente le colonne per mostrare tutto il contenuto
'            oSheet.Cells.EntireColumn.AutoFit()
'            'rende visibile l'excel
'            oExcel.Visible = True
'        Catch ex As Exception
'            MsgBox("frmtree.EstraiXLSDipendentiSingolaUnita() - " & ex.Message)
'            FrmTree.logger.Error("frmtree.EstraiXLSDipendentiSingolaUnita() - " & ex.Message)
'        End Try

'    End Sub

'    ''' <summary>
'    ''' Esporta l'elenco dei dipendenti di tutte le unitaoperative sottostanti un unitaoperativa su excel
'    ''' </summary>
'    ''' <param name="pidced">unitaoperativa di partenza</param>
'    ''' <remarks></remarks>
'    Public Sub EstraiXLSDipendentiRamo(ByVal pidced As Integer)

'        'definisce le variabili per l'excel
'        Dim oExcel As Excel.Application
'        Dim oBook As Excel.Workbook
'        Dim oSheet As Excel.Worksheet
'        Dim iRowIndex As Integer
'        Try
'            'crea gli oggetti per excel
'            oExcel = CreateObject("Excel.Application")
'            oBook = oExcel.Workbooks.Add(Type.Missing)
'            oSheet = oBook.Worksheets(1)
'            'rende visibile il foglio
'            oExcel.Visible = False
'            'imposta formato testo su tutte le celle
'            oExcel.Cells.NumberFormat = "@"
'            'riga di partenza
'            iRowIndex = 1
'            'compila la testata dell'excel
'            Call TestataXLSDipendenti(oSheet)
'            'richiama la procedura ricorsiva per la compilazione dell'excel 
'            Call DettagliXLSDipendentiRicorsiva(oSheet, iRowIndex, pidced)
'            'formatta automaticamente le colonne per mostrare tutto il contenuto
'            oSheet.Cells.EntireColumn.AutoFit()
'            'rende visibile l'xls
'            oExcel.Visible = True
'        Catch ex As Exception
'            MsgBox("frmtree.EstraiXLSDipendentiRamo() - " & ex.Message)
'            FrmTree.logger.Error("frmtree.EstraiXLSDipendentiRamo() - " & ex.Message)
'        End Try

'    End Sub

'    ''' <summary>
'    ''' Esporta i dipendenti della uop a partire dalla riga dichiarata sul foglio di excel
'    ''' </summary>
'    ''' <param name="osheet">foglio di excel sul quale scrivere</param>
'    ''' <param name="iRowIndex">riga di partenza</param>
'    ''' <param name="pidced"></param>
'    ''' <remarks></remarks>
'    Private Sub DettagliXLSDipendenti(ByRef osheet As Excel.Worksheet, ByRef iRowIndex As Integer, ByVal pidced As Integer)

'        Dim lDipExt As List(Of TreeOrganizzazione.ClassNodoDipendente)
'        Dim tUOPext As TreeOrganizzazione.ClassNodoUnitaOperativa
'        ''Dim iColumnIndex As Integer
'        Try
'            FrmTree.logger.Info("frmtree.DettagliXLSDipendenti() - Inizio")
'            'estrae tutti i nodi dipendente con idced 
'            lDipExt = lNodoDipendente.FindAll(Function(p) p.IDced = pidced)
'            'estrae il nodo di uop con idced
'            tUOPext = lNodoUnitaOperativa.Find(Function(p) p.IDced = pidced)
'            ''se non ci sono dipendente estrae solo i campi relativi alla uop
'            If lDipExt.Count = 0 Then
'                iRowIndex += 1
'                osheet.Cells(iRowIndex, 1) = tUOPext.Abi
'                osheet.Cells(iRowIndex, 2) = tUOPext.UOPdescri
'                osheet.Cells(iRowIndex, 3) = tUOPext.IDced
'                osheet.Cells(iRowIndex, 4) = tUOPext.IDpadre
'            Else
'                'altrimenti
'                'scorre tutti i dipendenti
'                For Each NodDipe In lDipExt
'                    'per ogni dipendente 
'                    'incrementa il contatore di riga
'                    iRowIndex += 1
'                    'scrive in ogni cella il contenuto relativo
'                    osheet.Cells(iRowIndex, 1) = tUOPext.Abi
'                    osheet.Cells(iRowIndex, 2) = tUOPext.UOPdescri
'                    osheet.Cells(iRowIndex, 3) = tUOPext.IDced
'                    osheet.Cells(iRowIndex, 4) = tUOPext.IDpadre
'                    osheet.Cells(iRowIndex, 5) = NodDipe.Matricola
'                    osheet.Cells(iRowIndex, 6) = NodDipe.Descrizione
'                    osheet.Cells(iRowIndex, 7) = NodDipe.Resp()
'                    ''20211116 aggiunta informazioni team
'                    osheet.Cells(iRowIndex, 8) = NodDipe.DescrTeam
'                    osheet.Cells(iRowIndex, 9) = NodDipe.PosTeam
'                Next
'            End If
'            FrmTree.logger.Info("frmtree.DettagliXLSDipendenti() - Fine")
'        Catch ex As Exception
'            MsgBox("frmtree.DettagliXLSDipendenti() - " & ex.Message)
'            FrmTree.logger.Error("frmtree.DettagliXLSDipendenti() - " & ex.Message)
'        End Try


'    End Sub
'    ''' <summary>
'    ''' Compila le colonne del foglio excel con la descrizione dei campi che verranno estratti
'    ''' </summary>
'    ''' <param name="osheet">foglio excel da compilare</param>
'    ''' <remarks></remarks>
'    Private Sub TestataXLSDipendenti(ByRef osheet As Excel.Worksheet)
'        Try
'            'scrive nel foglio passato come parametro la descrizione dei campi
'            osheet.Cells(1, 1) = "ABI"
'            osheet.Cells(1, 2) = "UOPdescri"
'            '  osheet.Cells(1, 3) = "UOPcodice"
'            osheet.Cells(1, 3) = "IDced"
'            osheet.Cells(1, 4) = "IDcedPadre"
'            osheet.Cells(1, 5) = "Matricola"
'            osheet.Cells(1, 6) = "Cognome e Nome"
'            osheet.Cells(1, 7) = "Responsabile"
'            ''20211116 aggiunta informazioni team
'            osheet.Cells(1, 8) = "Team"
'            osheet.Cells(1, 9) = "Posizione nel Team"
'        Catch ex As Exception
'            FrmTree.logger.Error("frmtree.TestataXLSDipendenti() - " & ex.Message)
'        End Try

'    End Sub
'End Module

Imports System.Runtime.InteropServices
Imports log4net.Repository.Hierarchy
Imports Microsoft.Office.Interop
''' <summary>
''' modulo per la gestione dei report in excel.
''' Fornisce metodi per esportare l'elenco delle unità operative e dei dipendenti in un file Excel,
''' sia per una singola unità operativa che per tutte le unità operative sottostanti a una determinata unità operativa.
''' </summary>
Module ModReport

#Region "Supporto Excel"
    ''' <summary>
    ''' rilascio gli oggetti COM di Excel per evitare memory leak
    ''' </summary>
    ''' <param name="oSheet"></param>
    ''' <param name="oBook"></param>
    ''' <param name="oExcel"></param>
    Private Sub ReleaseExcelObjects(ByRef oSheet As Excel.Worksheet,
                                    ByRef oBook As Excel.Workbook,
                                    ByRef oExcel As Excel.Application)

        Try
            If oSheet IsNot Nothing Then Marshal.ReleaseComObject(oSheet)
            If oBook IsNot Nothing Then Marshal.ReleaseComObject(oBook)
            If oExcel IsNot Nothing Then Marshal.ReleaseComObject(oExcel)
        Catch
        Finally
            oSheet = Nothing
            oBook = Nothing
            oExcel = Nothing
        End Try

    End Sub

#End Region

#Region "UOP"
    ''' <summary>
    ''' estrae su excel l'elenco di tutte le unitaoperative sottostanti un unitaoperativa
    ''' </summary>
    ''' <param name="pidced">unita operativa principale</param>
    Public Sub EstraiXLSuOPRamo(ByVal pidced As Integer)

        Dim oExcel As Excel.Application = Nothing
        Dim oBook As Excel.Workbook = Nothing
        Dim oSheet As Excel.Worksheet = Nothing
        Dim iRowIndex As Integer = 1

        Try

            FrmTree.logger.Info("EstraiXLSuOPRamo() - Inizio")

            oExcel = New Excel.Application
            oBook = oExcel.Workbooks.Add()
            oSheet = CType(oBook.Worksheets(1), Excel.Worksheet)

            oExcel.Visible = False
            oExcel.Cells.NumberFormat = "@"

            TestataXLSUop(oSheet)

            Dim visitati As New HashSet(Of Integer)
            DettagliXLSUopRicorsiva(oSheet, iRowIndex, pidced, visitati)

            oSheet.Cells.EntireColumn.AutoFit()

            oExcel.Visible = True

            FrmTree.logger.Info("EstraiXLSuOPRamo() - Fine")

        Catch ex As Exception

            FrmTree.logger.Error("EstraiXLSuOPRamo() - " & ex.ToString())
            MsgBox(ex.Message)

        Finally

            If oExcel IsNot Nothing Then
                Marshal.ReleaseComObject(oSheet)
                Marshal.ReleaseComObject(oBook)
            End If

        End Try

    End Sub
    ''' <summary>
    ''' DettagliXLSUop() - estrae su excel i dettagli della uop
    ''' </summary>
    ''' <param name="osheet">foglio di destinazione</param>
    ''' <param name="iRowIndex">riga di riferimento</param>
    ''' <param name="pidced">idced della uop da estrarre</param>
    Private Sub DettagliXLSUop(ByRef osheet As Excel.Worksheet,
                               ByRef iRowIndex As Integer,
                               ByVal pidced As Integer)

        Try

            Dim tUOPext As TreeOrganizzazione.ClassNodoUnitaOperativa =
                lNodoUnitaOperativa.Find(Function(p) p.IDced = pidced)

            If tUOPext Is Nothing Then
                FrmTree.logger.Warn("UOP non trovata. IDCED=" & pidced)
                Exit Sub
            End If

            iRowIndex += 1

            With tUOPext
                osheet.Cells(iRowIndex, 1) = .Abi
                osheet.Cells(iRowIndex, 2) = .UOPdescri
                osheet.Cells(iRowIndex, 3) = .IDced
                osheet.Cells(iRowIndex, 4) = .IDpadre
                osheet.Cells(iRowIndex, 5) = .CED
            End With

        Catch ex As Exception

            FrmTree.logger.Error("DettagliXLSUop() - " & ex.ToString())

        End Try

    End Sub
    ''' <summary>
    ''' estrae ricorsivamente il personale dalle uop gerarchicamente dipendenti
    ''' </summary>
    ''' <param name="osheet">foglio di destinazione</param>
    ''' <param name="iRowIndex">riga di destinazione</param>
    ''' <param name="pidced">idced della uop</param>
    ''' <param name="visitati">numero di livelli visitati</param>
    Private Sub DettagliXLSUopRicorsiva(ByRef osheet As Excel.Worksheet,
                                        ByRef iRowIndex As Integer,
                                        ByVal pidced As Integer,
                                        ByVal visitati As HashSet(Of Integer))

        Try

            If visitati.Contains(pidced) Then
                FrmTree.logger.Warn("Rilevato ciclo gerarchico UOP. IDCED=" & pidced)
                Exit Sub
            End If

            visitati.Add(pidced)

            DettagliXLSUop(osheet, iRowIndex, pidced)

            Dim lUOPext As List(Of TreeOrganizzazione.ClassNodoUnitaOperativa) =
                lNodoUnitaOperativa.FindAll(Function(p) p.IDpadre = pidced)

            For Each nodUOP As TreeOrganizzazione.ClassNodoUnitaOperativa In lUOPext

                DettagliXLSUopRicorsiva(osheet,
                                        iRowIndex,
                                        nodUOP.IDced,
                                        visitati)

            Next

        Catch ex As Exception

            FrmTree.logger.Error("DettagliXLSUopRicorsiva() - " & ex.ToString())

        End Try

    End Sub
    ''' <summary>
    ''' Scrive la testata del foglio excel con le intestazioni delle colonne
    ''' </summary>
    ''' <param name="osheet"></param>
    Private Sub TestataXLSUop(ByRef osheet As Excel.Worksheet)

        osheet.Cells(1, 1) = "ABI"
        osheet.Cells(1, 2) = "UOPdescri"
        osheet.Cells(1, 3) = "IDced"
        osheet.Cells(1, 4) = "IDcedPadre"
        osheet.Cells(1, 5) = "UOPid"

    End Sub

#End Region

#Region "Dipendenti"
    ''' <summary>
    ''' Esporta l'elenco dei dipendenti della singola unitaoperativa su excel
    ''' </summary>
    ''' <param name="pIDced">idced della uop di riferimento</param>
    Public Sub EstraiXLSDipendentiSingolaUnita(ByVal pIDced As Integer)

        Dim oExcel As Excel.Application = Nothing
        Dim oBook As Excel.Workbook = Nothing
        Dim oSheet As Excel.Worksheet = Nothing
        Dim iRowIndex As Integer = 1

        Try

            oExcel = New Excel.Application
            oBook = oExcel.Workbooks.Add()
            oSheet = CType(oBook.Worksheets(1), Excel.Worksheet)

            oExcel.Visible = False
            oExcel.Cells.NumberFormat = "@"

            TestataXLSDipendenti(oSheet)

            DettagliXLSDipendenti(oSheet, iRowIndex, pIDced)

            oSheet.Cells.EntireColumn.AutoFit()

            oExcel.Visible = True

        Catch ex As Exception

            FrmTree.logger.Error("EstraiXLSDipendentiSingolaUnita() - " & ex.ToString())
            MsgBox(ex.Message)

        Finally

            If oExcel IsNot Nothing Then
                Marshal.ReleaseComObject(oSheet)
                Marshal.ReleaseComObject(oBook)
            End If

        End Try

    End Sub
    ''' <summary>
    ''' Esporta l'elenco dei dipendenti di tutte le unitaoperative sottostanti un unitaoperativa su excel
    ''' </summary>
    ''' <param name="pidced">idced di partenza</param>
    Public Sub EstraiXLSDipendentiRamo(ByVal pidced As Integer)

        Dim oExcel As Excel.Application = Nothing
        Dim oBook As Excel.Workbook = Nothing
        Dim oSheet As Excel.Worksheet = Nothing
        Dim iRowIndex As Integer = 1

        Try

            oExcel = New Excel.Application
            oBook = oExcel.Workbooks.Add()
            oSheet = CType(oBook.Worksheets(1), Excel.Worksheet)

            oExcel.Visible = False
            oExcel.Cells.NumberFormat = "@"

            TestataXLSDipendenti(oSheet)

            Dim visitati As New HashSet(Of Integer)

            DettagliXLSDipendentiRicorsiva(oSheet,
                                           iRowIndex,
                                           pidced,
                                           visitati)

            oSheet.Cells.EntireColumn.AutoFit()

            oExcel.Visible = True

        Catch ex As Exception

            FrmTree.logger.Error("EstraiXLSDipendentiRamo() - " & ex.ToString())
            MsgBox(ex.Message)

        Finally

            If oExcel IsNot Nothing Then
                Marshal.ReleaseComObject(oSheet)
                Marshal.ReleaseComObject(oBook)
            End If

        End Try

    End Sub
    ''' <summary>
    ''' estrae ricorsivamente il personale dalle uop gerarchicamente dipendenti
    ''' </summary>
    ''' <param name="osheet">foglio di destinazione</param>
    ''' <param name="iRowIndex">riga di destinazione</param>
    ''' <param name="pidced">idced della uop da estrarre</param>
    ''' <param name="visitati">livelli visitati</param>
    Private Sub DettagliXLSDipendentiRicorsiva(ByRef osheet As Excel.Worksheet,
                                               ByRef iRowIndex As Integer,
                                               ByVal pidced As Integer,
                                               ByVal visitati As HashSet(Of Integer))

        Try

            If visitati.Contains(pidced) Then
                FrmTree.logger.Warn("Rilevato ciclo gerarchico UOP. IDCED=" & pidced)
                Exit Sub
            End If

            visitati.Add(pidced)

            DettagliXLSDipendenti(osheet, iRowIndex, pidced)

            Dim lUOPext As List(Of TreeOrganizzazione.ClassNodoUnitaOperativa) =
                lNodoUnitaOperativa.FindAll(Function(p) p.IDpadre = pidced)

            For Each nodUOP As TreeOrganizzazione.ClassNodoUnitaOperativa In lUOPext

                DettagliXLSDipendentiRicorsiva(osheet,
                                               iRowIndex,
                                               nodUOP.IDced,
                                               visitati)

            Next

        Catch ex As Exception

            FrmTree.logger.Error("DettagliXLSDipendentiRicorsiva() - " & ex.ToString())

        End Try

    End Sub
    ''' <summary>
    ''' dettagli dei dipendenti della uop a partire dalla riga dichiarata sul foglio di excel
    ''' </summary>
    ''' <param name="osheet">foglio di destinazione</param>
    ''' <param name="iRowIndex">riga di destinazione</param>
    ''' <param name="pidced">idced di riferimento</param>
    Private Sub DettagliXLSDipendenti(ByRef osheet As Excel.Worksheet,
                                      ByRef iRowIndex As Integer,
                                      ByVal pidced As Integer)

        Try

            FrmTree.logger.Info("DettagliXLSDipendenti() - Inizio")

            Dim lDipExt As List(Of TreeOrganizzazione.ClassNodoDipendente) =
                lNodoDipendente.FindAll(Function(p) p.IDced = pidced)

            Dim tUOPext As TreeOrganizzazione.ClassNodoUnitaOperativa =
                lNodoUnitaOperativa.Find(Function(p) p.IDced = pidced)

            If tUOPext Is Nothing Then Exit Sub

            If lDipExt.Count = 0 Then

                iRowIndex += 1

                osheet.Cells(iRowIndex, 1) = tUOPext.Abi
                osheet.Cells(iRowIndex, 2) = tUOPext.UOPdescri
                osheet.Cells(iRowIndex, 3) = tUOPext.IDced
                osheet.Cells(iRowIndex, 4) = tUOPext.IDpadre

            Else

                For Each nodDipe As TreeOrganizzazione.ClassNodoDipendente In lDipExt

                    iRowIndex += 1

                    osheet.Cells(iRowIndex, 1) = tUOPext.Abi
                    osheet.Cells(iRowIndex, 2) = tUOPext.UOPdescri
                    osheet.Cells(iRowIndex, 3) = tUOPext.IDced
                    osheet.Cells(iRowIndex, 4) = tUOPext.IDpadre
                    osheet.Cells(iRowIndex, 5) = nodDipe.Matricola
                    osheet.Cells(iRowIndex, 6) = nodDipe.Descrizione
                    osheet.Cells(iRowIndex, 7) = nodDipe.Resp()
                    osheet.Cells(iRowIndex, 8) = nodDipe.DescrTeam
                    osheet.Cells(iRowIndex, 9) = nodDipe.PosTeam

                Next

            End If

            FrmTree.logger.Info("DettagliXLSDipendenti() - Fine")

        Catch ex As Exception

            FrmTree.logger.Error("DettagliXLSDipendenti() - " & ex.ToString())

        End Try

    End Sub
    ''' <summary>
    ''' Compila le colonne del foglio excel con la descrizione dei campi che verranno estratti
    ''' </summary>
    ''' <param name="osheet">foglio di destinazione</param>
    Private Sub TestataXLSDipendenti(ByRef osheet As Excel.Worksheet)

        osheet.Cells(1, 1) = "ABI"
        osheet.Cells(1, 2) = "UOPdescri"
        osheet.Cells(1, 3) = "IDced"
        osheet.Cells(1, 4) = "IDcedPadre"
        osheet.Cells(1, 5) = "Matricola"
        osheet.Cells(1, 6) = "Cognome e Nome"
        osheet.Cells(1, 7) = "Responsabile"
        osheet.Cells(1, 8) = "Team"
        osheet.Cells(1, 9) = "Posizione nel Team"

    End Sub
#End Region

#Region "Processi"
    ''' <summary>
    ''' esporta il percorso per il processo selezionato e tutti i suoi figli in un file Excel, includendo il livello, la descrizione e l'owner del processo.
    ''' </summary>
    ''' <param name="nodoselezionato">nodo di partenza da cui estrarre</param>
    Public Sub EstraiProcesso_to_xlsx(ByVal nodoselezionato As TreeNode)
        Try


            Dim oExcel As Object = Nothing
            Dim oBook As Object = Nothing
            Dim oSheet As Object = Nothing
            ' Crea gli oggetti per Excel
            oExcel = CreateObject("Excel.Application")
            oBook = oExcel.Workbooks.Add(Type.Missing)
            oSheet = oBook.Worksheets(1)

            ' Rende visibile il foglio
            oExcel.Visible = False

            ' Imposta formato testo su tutte le celle
            oExcel.Cells.NumberFormat = "@"

            ' Intestazione
            oSheet.Cells(1, 1).Value = "Livello"
            oSheet.Cells(1, 2).Value = "Descrizione"
            oSheet.Cells(1, 3).Value = "Owner"


            ' Esporta dal root al nodo selezionato e tutti i suoi figli
            Dim iRowIndex As Integer = 2


            ' Estrae il percorso dalla root al nodo selezionato
            Dim percorsoNodi As New List(Of TreeNode)
            Dim nodoCorrente As TreeNode = nodoselezionato
            Dim processOwner As String

            While nodoCorrente IsNot Nothing
                percorsoNodi.Insert(0, nodoCorrente)
                nodoCorrente = nodoCorrente.Parent
            End While

            ' Esporta il percorso dalla root al nodo selezionato
            For Each nodo In percorsoNodi
                Dim livello As Integer = CalcolaLivelloAlbero(nodo)
                Dim indentazione As New String(" "c, livello * 2)
                oSheet.Cells(iRowIndex, 1).Value = livello
                oSheet.Cells(iRowIndex, 2).Value = indentazione & nodo.Text

                processOwner = Print_DescrizionesOwner(nodo)
                oSheet.Cells(iRowIndex, 3).Value = processOwner

                iRowIndex += 1
            Next





            ' Esporta ricorsivamente tutti i figli del nodo selezionato
            EsportaNodoRicorsivo(oSheet, nodoselezionato, CalcolaLivelloAlbero(nodoselezionato), iRowIndex)

            ' Formatta automaticamente le colonne
            oSheet.Cells.EntireColumn.AutoFit()

            ' Rende visibile l'Excel
            oExcel.Visible = True

        Catch ex As Exception
            FrmTree.logger.Error("EstraiProcesso_to_xlsx() - " & ex.Message, ex)
        End Try


    End Sub
    ''' <summary>
    ''' dato un nodo dell'albero dei processi, 
    ''' restituisce la descrizione dell'owner del processo o del macroprocesso recuperando le informazioni dal dizionario delle UO.
    ''' </summary>
    ''' <param name="nodoProcesso">nodo del processo interessato</param>
    ''' <returns></returns>
    Private Function Print_DescrizionesOwner(
    nodoProcesso As TreeNode) As String

        Try
            'cerca il nodo del processo associato al nodo dell'albero dei processi
            Dim nodoProc As ClassNodoAlberoProcessi =
            TryCast(nodoProcesso.Tag, ClassNodoAlberoProcessi)
            'se il nodo del processo non è stato trovato, restituisce una stringa vuota
            If nodoProc Is Nothing Then
                Return ""
            Else
                'altrimenti, recupera la descrizione dell'owner del processo e del macroprocesso dal dizionario delle UO
                Dim descrProcOwner As String = FrmTree.GetDescrizioneUO(nodoProc.Id_Process_Owner_Cd).ToString()
                Dim descrMacroProcOwner As String = FrmTree.GetDescrizioneUO(nodoProc.Id_Macro_Process_Owner_Cd).ToString()
                'se la descrizione dell'owner del processo è presente, la restituisce; altrimenti, se la descrizione dell'owner del macroprocesso è presente, la restituisce; altrimenti, restituisce una stringa vuota
                If descrProcOwner > "" Then
                    Return descrProcOwner
                Else
                    If descrMacroProcOwner > "" Then
                        Return descrMacroProcOwner
                    Else
                        Return ""
                    End If
                End If

            End If



        Catch ex As Exception

            FrmTree.logger.Error(
        "PrintDesscrizioneOwner() - " & ex.Message,
        ex)

            Return ""

        End Try

    End Function





    ''' <summary>
    ''' Procedura ricorsiva per esportare i figli del nodo selezionato in Excel
    ''' </summary>
    ''' <param name="oSheet">Foglio Excel</param>
    ''' <param name="nodo">Nodo padre i cui figli devono essere esportati</param>
    ''' <param name="livelloBase">Livello base del nodo padre</param>
    ''' <param name="iRowIndex">Indice della riga corrente in Excel</param>
    Private Sub EsportaNodoRicorsivo(ByVal oSheet As Object, ByVal nodo As TreeNode, ByVal livelloBase As Integer, ByRef iRowIndex As Integer)
        Try
            ' Ricorsivamente esporta tutti i nodi figli
            For Each nodoFiglio As TreeNode In nodo.Nodes
                Dim livello As Integer = livelloBase + 1
                Dim indentazione As New String(" "c, livello * 2)
                Dim processOwner As String
                ' Colonna 1: Livello
                oSheet.Cells(iRowIndex, 1).Value = livello
                ' Colonna 2: Descrizione con indentazione
                oSheet.Cells(iRowIndex, 2).Value = indentazione & nodoFiglio.Text
                processOwner = Print_DescrizionesOwner(nodoFiglio)
                oSheet.Cells(iRowIndex, 3).Value = processOwner

                ' Incrementa l'indice della riga
                iRowIndex += 1

                ' Ricorsivamente esporta i figli di questo nodo
                EsportaNodoRicorsivo(oSheet, nodoFiglio, livello, iRowIndex)
            Next

        Catch ex As Exception
            FrmTree.logger.Error("EsportaNodoRicorsivo() - " & ex.Message, ex)
            Throw
        End Try
    End Sub
    ''' <summary>
    ''' Calcola il livello (profondità) di un nodo nell'albero
    ''' </summary>
    ''' <param name="nodo">Il nodo di cui calcolare il livello</param>
    ''' <returns>Il livello del nodo (0 per la root)</returns>
    Private Function CalcolaLivelloAlbero(ByVal nodo As TreeNode) As Integer
        Dim livello As Integer = 0
        Dim nodoCorrente As TreeNode = nodo.Parent

        While nodoCorrente IsNot Nothing
            livello += 1
            nodoCorrente = nodoCorrente.Parent
        End While

        Return livello
    End Function
#End Region

End Module
