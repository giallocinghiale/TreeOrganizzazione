''' <summary>
''' modulo contenente le costanti di sistema e le dichiarazioni delle API di sistema
''' </summary>
Module Costanti

    'Settagi Regionali
    'API
    Public Declare Function GetSystemDefaultLCID Lib "kernel32" () As Integer
    Public Declare Function SetLocaleInfo Lib "kernel32" Alias "SetLocaleInfoA" (ByVal Locale As Integer, ByVal LCType As Integer, ByVal lpLCData As String) As Boolean
    Public Declare Function GetLocaleInfo Lib "kernel32" Alias "GetLocaleInfoA" (ByVal Locale As Integer, ByVal LCType As Integer, ByVal lpLCData As String, ByVal cchData As Integer) As Integer

    'Costanti impostazioni lingua e valuta
    Public Const LOCALE_USER_DEFAULT As Integer = &H400                                         'utente di default
    Public Const LOCALE_IDATE As Integer = &H21                                                 'ordinamento data corto
    Public Const LOCALE_SLANGUAGE As Integer = &H2                                              'nome della lingua
    Public Const LOCALE_SCOUNTRY As Integer = &H6                                               'nome del Paese
    Public Const LOCALE_SCURRENCY As Integer = &H14                                             'simbolo della moneta
    Public Const LOCALE_ILDATE As Integer = &H22                                                'ordinamento data lungo
    Public Const LOCALE_SSHORTDATE As Integer = &H1F                                            'ordinamento data corto
    Public Const LOCALE_SDECIMAL As Integer = &HE                                               'separatore decimale
    Public Const LOCALE_STHOUSAND As Integer = &HF                                              'separatore migliaia
    Public Const LOCALE_SMONDECIMALSEP As Integer = &H16                                        'separatore decimale monetario
    Public Const LOCALE_SMONTHOUSANDSEP As Integer = &H17                                       'separatore migliaia monetario
    Public Const LOCALE_SMONGROBACNG As Integer = &H18                                          'raggruppamento

    Public Const LinguaFormatoData As String = "I"                                              'default lingua della Data I=Italiano

    'nome file INI
    Public Const NOME_FILE_INI As String = "SPHERA.ini"                                         'nome del file ini

    'Comandi SQL per QUERY
    Public Const SQL_ADD = " ADD "
    Public Const SQL_ALTER_COLUMN = " ALTER COLUMN "
    Public Const SQL_ALTER_TABLE = "ALTER TABLE "
    Public Const SQL_AND = " AND "
    Public Const SQL_BETWEEN = " BETWEEN "
    Public Const SQL_CONSTRAINT = " CONSTRAINT "
    Public Const SQL_COUNT = " COUNT "
    Public Const SQL_COUNT_STAR = " COUNT(*) "
    Public Const SQL_CREATE_INDEX = "CREATE INDEX "
    Public Const SQL_CREATE_TABLE = "CREATE TABLE "
    Public Const SQL_DEFAULT = "DEFAULT "
    Public Const SQL_DELETE = "DELETE "
    Public Const SQL_DESC = " DESC"
    Public Const SQL_DROP_COLUMN = " DROP COLUMN "
    Public Const SQL_DROP_INDEX = " DROP INDEX "
    Public Const SQL_DROP_TABLE = " DROP TABLE "
    Public Const SQL_EXEC = "EXEC "
    Public Const SQL_FOR = " FOR "
    Public Const SQL_FOR_UPDATE = " FOR UPDATE"
    Public Const SQL_FROM = " FROM "
    Public Const SQL_GROUP_BY = " GROUP BY "
    Public Const SQL_HAVING_SUM = " HAVING SUM "
    Public Const SQL_IN = " IN "
    Public Const SQL_INNER_JOIN = " INNER JOIN "
    Public Const SQL_INSERT_INTO = "INSERT INTO "
    Public Const SQL_IS_NOTNULL = " IS NOT NULL"
    Public Const SQL_ISNULL = " IS NULL"
    Public Const SQL_LEFT_JOIN = " LEFT JOIN "
    Public Const SQL_LEFT_OSUSR_JOIN = " LEFT OSUSR JOIN "
    Public Const SQL_LIKE = " LIKE "
    Public Const SQL_NOT = " NOT "
    Public Const SQL_NOT_IN = " NOT IN "
    Public Const SQL_NOT_NULL = " NOT NULL "
    Public Const SQL_NOWAIT = " NOWAIT"
    Public Const SQL_NULL = " NULL "
    Public Const SQL_ON = " ON "
    Public Const SQL_OR = " OR "
    Public Const SQL_ORDER_BY = " ORDER BY "
    Public Const SQL_PRIMARY_KEY_CLUSTERED = " PRIMARY KEY CLUSTERED "
    Public Const SQL_RIGHT_JOIN = " RIGHT JOIN "
    Public Const SQL_SELECT = "SELECT "
    Public Const SQL_SELECT_DISTINCT = "SELECT DISTINCT "
    Public Const SQL_CASE_WHEN = " CASE WHEN "
    Public Const SQL_THEN = " THEN "
    Public Const SQL_ELSE = " ELSE "
    Public Const SQL_END = " END "
    Public Const SQL_SELECT_MAX = "SELECT MAX"
    Public Const SQL_SELECT_MIN = "SELECT MIN"
    Public Const SQL_SET = " SET "
    Public Const SQL_SUM = " SUM "
    Public Const SQL_UNION = " UNION "
    Public Const SQL_UNION_ALL = " UNION ALL "
    Public Const SQL_UPDATE = "UPDATE "
    Public Const SQL_VALUES = " VALUES "
    Public Const SQL_WHERE = " WHERE "
    Public Const SQL_WILDCHAR = "%"

    'nome file Report
    Public Const PrefissoNomeFileReport = "REP"

    'Costanti INI
    'Percorsi
    Public PercorsoGeneral As String
    Public PercorsoArchive As String
    Public PercorsoAttachment As String
    Public PercorsoClient As String
    Public PercorsoDocument As String
    Public PercorsoDownload As String
    Public PercorsoDTM As String
    Public PercorsoEvent As String
    Public PercorsoGenReport As String
    Public PercorsoInOut As String
    Public PercorsoLog As String
    Public PercorsoMOC As String
    Public PercorsoPosBackUp As String
    Public PercorsoProcessing As String
    Public PercorsoReport As String
    Public PercorsoResource As String
    Public PercorsoServer As String
    Public PercorsoTemplates As String
    Public PercorsoVerbali As String
    Public PercorsoMail As String
    Public PercorsoXml As String
    Public UserFtp As String
    Public PasswordFtp As String
    Public Server As String
    Public Databse As String
    Public User As String
    Public Password As String

    'Costanti Excel
    Public Const TipoCarattereArial As String = "Arial"
    Public Const GrandezzaCarattereCella As Integer = 10
    Public Const CellaDiPartenza As String = "A2"

    'Costanti Caratteri
    Public Const CarattereRitornoACapo As String = vbCrLf

    'Costanti di Debug o settaggi per importazioni Dati
    Public Const UtilizzaImportazioneADODB = True


End Module
