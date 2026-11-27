Module modProfilazione
    ''' <summary>
    ''' Ritorna la query per estrarre la profilazione
    ''' </summary>
    ''' <param name="sCodProfilazione"></param>
    ''' <param name="sORGcode"></param>
    ''' <param name="sPERmatric"></param>
    ''' <param name="bResponsabile"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function DB_GetProfiliAbilitazioniUtentiSQL(ByVal sCodProfilazione As String, ByVal sORGcode As String, ByVal sPERmatric As String, ByVal bResponsabile As String, ByVal brespuop As String) As String

        Dim strSQL As String

        ' valore di ritorno di default
        'DB_GetProfiliAbilitazioniUtentiSQL = ""

        '-------------------------------------------------------

        strSQL = SQL_SELECT & "*" & SQL_FROM & "[sphera_bper].[dbo].[fn_GetProfilazioni] ("
        strSQL &= "'" & sCodProfilazione & "',"
        strSQL &= "'" & sORGcode & "' ,"
        strSQL &= "'" & sPERmatric & "' ,"
        strSQL &= "'" & bResponsabile & "' ,"
        strSQL &= "'" & 0 & "' ,"
        strSQL &= "'" & brespuop & "'"
        strSQL &= ")"






        'strSQL = " with proute as "
        'strSQL = strSQL & "("
        'strSQL = strSQL & SQL_SELECT & "*" & SQL_FROM & "sphera_bper.dbo.Profilazione_Utenti PROute"
        'strSQL = strSQL & SQL_WHERE
        'strSQL = strSQL & "'" & sCodProfilazione & "'" & SQL_LIKE & "proute.UOPcodice" & SQL_AND
        'strSQL = strSQL & "'" & sORGcode & "'" & SQL_LIKE & "proute.ORGCode" & SQL_AND
        'strSQL = strSQL & "'" & sPERmatric & "'" & SQL_LIKE & "proute.PERmatric" & SQL_AND
        'strSQL = strSQL & "'" & sSezione & "'" & SQL_LIKE & "proute.Sezione" & SQL_AND
        'strSQL = strSQL & "'" & bResponsabile & "'" & SQL_LIKE & "proute.Responsabile" & SQL_AND
        'strSQL = strSQL & "PROute .idTipologia = 0"
        'strSQL = strSQL & SQL_AND & "PROute .Stato = 'A'				"
        'strSQL = strSQL & ")"

        'strSQL = strSQL & SQL_SELECT & "PROFILOid = DesAbil.PROFILOid"
        'strSQL = strSQL & ",Descrizione = DesAbil.Descrizione"
        'strSQL = strSQL & "	,Note = CASE "
        'strSQL = strSQL & " when ProUte.Note > '' "
        'strSQL = strSQL & "	THEN ProUte.Note "
        'strSQL = strSQL & " ELSE '' "
        'strSQL = strSQL & "End"
        'strSQL = strSQL & "	,Utente = ProUte.Utente"
        'strSQL = strSQL & "	,Aggiornamento = ProUte.Aggiornamento"

        'strSQL = strSQL & SQL_FROM & "sphera_bper.dbo.Descrizione_Abilitazioni DesAbil"

        'strSQL = strSQL & SQL_INNER_JOIN & "proute" & SQL_ON
        'strSQL = strSQL & "	DesAbil.PROFILOid = convert(VARCHAR(20), PRoute.PROFILOid)"

        'strSQL = strSQL & SQL_LEFT_JOIN & "sphera_bper.dbo.tabmutex tMutex" & SQL_ON
        'strSQL = strSQL & "	proute.PROFILOid = tmutex.IdValoreSlave" & SQL_AND
        'strSQL = strSQL & "	tmutex.tipologiamutex = 'PROFILO' "
        'strSQL = strSQL & SQL_AND & "exists (" & SQL_SELECT & "*" & SQL_FROM & "proute" & SQL_WHERE & "proute.profiloid=tMutex.IdValoreMaster) "
        'strSQL = strSQL & SQL_WHERE & "tMutex.IdMutex is null"

        '-------------------------------------------------------

        ' ritorno il valore
        DB_GetProfiliAbilitazioniUtentiSQL = strSQL
    End Function


End Module