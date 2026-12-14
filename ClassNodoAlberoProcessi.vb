''' <summary>
''' Classe che rappresenta un nodo dell'albero dei processi, 
''' contenente informazioni sui processi, macroprocessi, sottoprocessi e fasi.
''' </summary>
Public Class ClassNodoAlberoProcessi

    Private _Ambito_Cd As String
    Private _Amm_Contabile_Fl As String
    Private _Area_Ds As String
    Private _Fase_Ds As String
    Private _Finalita_Processo_Dl As String
    Private _Id_Albero_Processi_Cd As String
    Private _Id_Area_Cd As String
    Private _Id_Fase_Cd As String
    Private _Id_Macroprocesso_Cd As String
    Private _Id_Macro_Process_Owner_Cd As String
    Private _Id_Padre_Albero_Proc_Cd As String
    Private _Id_Process_Expert_Cd As String
    Private _Id_Processo_Cd As String
    Private _Id_Process_Owner_Cd As String
    Private _Id_Service_Type_I_Cd As String
    Private _Id_Sottoprocesso_Cd As String
    Private _Inizio_Validita_Dt As DateTime
    Private _Istituto_Cd As String
    Private _Macroprocesso_Ds As String
    Private _Processo_Ds As String
    Private _Rilevanza_231_01_Fl As String
    Private _Sottoprocesso_Ds As String
    ''' <summary>
    ''' Definisce il tipo di nodo dell'albero dei processi, basato sulla struttura del codice dell'albero dei processi.
    ''' </summary>
    Public Enum TipoNodoProcesso
        Area = 1
        Macroprocesso = 2
        Processo = 3
        Sottoprocesso = 4
        Fase = 5
        Sconosciuto = 99
    End Enum
    ''' <summary>
    ''' Restituisce il tipo di nodo dell'albero dei processi 
    ''' in base alla struttura del codice dell'albero dei processi. 
    ''' Se il codice è vuoto o non valido, restituisce "Sconosciuto".
    ''' </summary>
    ''' <returns></returns>
    Public ReadOnly Property TipoNodo As TipoNodoProcesso
        Get
            'se il codice dell'albero dei processi è vuoto o contiene solo spazi bianchi, restituisce Sconosciuto
            If String.IsNullOrWhiteSpace(_Id_Albero_Processi_Cd) Then
                Return TipoNodoProcesso.Sconosciuto
            End If

            'altrimenti in base al numero di parti separate da underscore nel codice dell'albero dei processi,
            'determina il tipo di nodo
            Select Case _Id_Albero_Processi_Cd.Split("_"c).Length

                Case 1
                    Return TipoNodoProcesso.Area

                Case 2
                    Return TipoNodoProcesso.Macroprocesso

                Case 3
                    Return TipoNodoProcesso.Processo

                Case 4
                    Return TipoNodoProcesso.Sottoprocesso

                Case 5
                    Return TipoNodoProcesso.Fase

                Case Else
                    Return TipoNodoProcesso.Sconosciuto

            End Select

        End Get
    End Property

    ''' <summary>
    ''' ritorna la descrizione del nodo dell'albero dei processi in base al tipo di nodo. 
    ''' Se il tipo di nodo non è riconosciuto, restituisce il codice dell'albero dei processi.
    ''' </summary>
    ''' <returns></returns>
    Public ReadOnly Property DescrizioneNodo As String
        Get
            'in base al tipo di nodo, restituisce la descrizione corrispondente
            Select Case TipoNodo

                Case TipoNodoProcesso.Area
                    Return Area_Ds

                Case TipoNodoProcesso.Macroprocesso
                    Return Macroprocesso_Ds

                Case TipoNodoProcesso.Processo
                    Return Processo_Ds

                Case TipoNodoProcesso.Sottoprocesso
                    Return Sottoprocesso_Ds

                Case TipoNodoProcesso.Fase
                    Return Fase_Ds

                Case Else
                    Return Id_Albero_Processi_Cd

            End Select

        End Get
    End Property
    ''' <summary>
    ''' ritorna la descrizione del tipo di nodo dell'albero dei processi come stringa.
    ''' </summary>
    ''' <returns></returns>
    Public ReadOnly Property TipoNodoDescrizione As String
        Get
            Return TipoNodo.ToString()
        End Get
    End Property
    ''' <summary>
    ''' Crea una nuova istanza della classe ClassNodoAlberoProcessi con i valori specificati per ciascun campo.
    ''' </summary>
    ''' <param name="Ambito_Cd"></param>
    ''' <param name="Amm_Contabile_Fl"></param>
    ''' <param name="Area_Ds"></param>
    ''' <param name="Fase_Ds"></param>
    ''' <param name="Finalita_Processo_Dl"></param>
    ''' <param name="Id_Albero_Processi_Cd"></param>
    ''' <param name="Id_Area_Cd"></param>
    ''' <param name="Id_Fase_Cd"></param>
    ''' <param name="Id_Macroprocesso_Cd"></param>
    ''' <param name="Id_Macro_Process_Owner_Cd"></param>
    ''' <param name="Id_Padre_Albero_Proc_Cd"></param>
    ''' <param name="Id_Process_Expert_Cd"></param>
    ''' <param name="Id_Processo_Cd"></param>
    ''' <param name="Id_Process_Owner_Cd"></param>
    ''' <param name="Id_Service_Type_I_Cd"></param>
    ''' <param name="Id_Sottoprocesso_Cd"></param>
    ''' <param name="Inizio_Validita_Dt"></param>
    ''' <param name="Istituto_Cd"></param>
    ''' <param name="Macroprocesso_Ds"></param>
    ''' <param name="Processo_Ds"></param>
    ''' <param name="Rilevanza_231_01_Fl"></param>
    ''' <param name="Sottoprocesso_Ds"></param>
    Public Sub New(ByVal Ambito_Cd As String,
                   ByVal Amm_Contabile_Fl As String,
                   ByVal Area_Ds As String,
                   ByVal Fase_Ds As String,
                   ByVal Finalita_Processo_Dl As String,
                   ByVal Id_Albero_Processi_Cd As String,
                   ByVal Id_Area_Cd As String,
                   ByVal Id_Fase_Cd As String,
                   ByVal Id_Macroprocesso_Cd As String,
                   ByVal Id_Macro_Process_Owner_Cd As String,
                   ByVal Id_Padre_Albero_Proc_Cd As String,
                   ByVal Id_Process_Expert_Cd As String,
                   ByVal Id_Processo_Cd As String,
                   ByVal Id_Process_Owner_Cd As String,
                   ByVal Id_Service_Type_I_Cd As String,
                   ByVal Id_Sottoprocesso_Cd As String,
                   ByVal Inizio_Validita_Dt As DateTime,
                   ByVal Istituto_Cd As String,
                   ByVal Macroprocesso_Ds As String,
                   ByVal Processo_Ds As String,
                   ByVal Rilevanza_231_01_Fl As String,
                   ByVal Sottoprocesso_Ds As String)

        _Ambito_Cd = Ambito_Cd
        _Amm_Contabile_Fl = Amm_Contabile_Fl
        _Area_Ds = Area_Ds
        _Fase_Ds = Fase_Ds
        _Finalita_Processo_Dl = Finalita_Processo_Dl
        _Id_Albero_Processi_Cd = Id_Albero_Processi_Cd
        _Id_Area_Cd = Id_Area_Cd
        _Id_Fase_Cd = Id_Fase_Cd
        _Id_Macroprocesso_Cd = Id_Macroprocesso_Cd
        _Id_Macro_Process_Owner_Cd = Id_Macro_Process_Owner_Cd
        _Id_Padre_Albero_Proc_Cd = Id_Padre_Albero_Proc_Cd
        _Id_Process_Expert_Cd = Id_Process_Expert_Cd
        _Id_Processo_Cd = Id_Processo_Cd
        _Id_Process_Owner_Cd = Id_Process_Owner_Cd
        _Id_Service_Type_I_Cd = Id_Service_Type_I_Cd
        _Id_Sottoprocesso_Cd = Id_Sottoprocesso_Cd
        _Inizio_Validita_Dt = Inizio_Validita_Dt
        _Istituto_Cd = Istituto_Cd
        _Macroprocesso_Ds = Macroprocesso_Ds
        _Processo_Ds = Processo_Ds
        _Rilevanza_231_01_Fl = Rilevanza_231_01_Fl
        _Sottoprocesso_Ds = Sottoprocesso_Ds

    End Sub
    ''' <summary>
    ''' ambito di appartenenza del nodo dell'albero dei processi, rappresentato da un codice stringa.
    ''' </summary>
    ''' <returns></returns>
    Public Property Ambito_Cd As String
        Get
            Return _Ambito_Cd
        End Get
        Set(value As String)
            _Ambito_Cd = value
        End Set
    End Property

    Public Property Amm_Contabile_Fl As String
        Get
            Return _Amm_Contabile_Fl
        End Get
        Set(value As String)
            _Amm_Contabile_Fl = value
        End Set
    End Property

    Public Property Area_Ds As String
        Get
            Return _Area_Ds
        End Get
        Set(value As String)
            _Area_Ds = value
        End Set
    End Property

    Public Property Fase_Ds As String
        Get
            Return _Fase_Ds
        End Get
        Set(value As String)
            _Fase_Ds = value
        End Set
    End Property

    Public Property Finalita_Processo_Dl As String
        Get
            Return _Finalita_Processo_Dl
        End Get
        Set(value As String)
            _Finalita_Processo_Dl = value
        End Set
    End Property

    Public Property Id_Albero_Processi_Cd As String
        Get
            Return _Id_Albero_Processi_Cd
        End Get
        Set(value As String)
            _Id_Albero_Processi_Cd = value
        End Set
    End Property

    Public Property Id_Area_Cd As String
        Get
            Return _Id_Area_Cd
        End Get
        Set(value As String)
            _Id_Area_Cd = value
        End Set
    End Property

    Public Property Id_Fase_Cd As String
        Get
            Return _Id_Fase_Cd
        End Get
        Set(value As String)
            _Id_Fase_Cd = value
        End Set
    End Property

    Public Property Id_Macroprocesso_Cd As String
        Get
            Return _Id_Macroprocesso_Cd
        End Get
        Set(value As String)
            _Id_Macroprocesso_Cd = value
        End Set
    End Property

    Public Property Id_Macro_Process_Owner_Cd As String
        Get
            Return _Id_Macro_Process_Owner_Cd
        End Get
        Set(value As String)
            _Id_Macro_Process_Owner_Cd = value
        End Set
    End Property

    Public Property Id_Padre_Albero_Proc_Cd As String
        Get
            Return _Id_Padre_Albero_Proc_Cd
        End Get
        Set(value As String)
            _Id_Padre_Albero_Proc_Cd = value
        End Set
    End Property

    Public Property Id_Process_Expert_Cd As String
        Get
            Return _Id_Process_Expert_Cd
        End Get
        Set(value As String)
            _Id_Process_Expert_Cd = value
        End Set
    End Property

    Public Property Id_Processo_Cd As String
        Get
            Return _Id_Processo_Cd
        End Get
        Set(value As String)
            _Id_Processo_Cd = value
        End Set
    End Property

    Public Property Id_Process_Owner_Cd As String
        Get
            Return _Id_Process_Owner_Cd
        End Get
        Set(value As String)
            _Id_Process_Owner_Cd = value
        End Set
    End Property

    Public Property Id_Service_Type_I_Cd As String
        Get
            Return _Id_Service_Type_I_Cd
        End Get
        Set(value As String)
            _Id_Service_Type_I_Cd = value
        End Set
    End Property

    Public Property Id_Sottoprocesso_Cd As String
        Get
            Return _Id_Sottoprocesso_Cd
        End Get
        Set(value As String)
            _Id_Sottoprocesso_Cd = value
        End Set
    End Property

    Public Property Inizio_Validita_Dt As DateTime
        Get
            Return _Inizio_Validita_Dt
        End Get
        Set(value As DateTime)
            _Inizio_Validita_Dt = value
        End Set
    End Property

    Public Property Istituto_Cd As String
        Get
            Return _Istituto_Cd
        End Get
        Set(value As String)
            _Istituto_Cd = value
        End Set
    End Property

    '====================================================
    ' CHIAVE UNIVOCA DEL NODO
    '====================================================
    ''' <summary>
    ''' Chiave univoca del nodo dell'albero dei processi, 
    ''' composta dalla concatenazione del codice dell'istituto e del codice dell'albero dei processi, 
    ''' separati da un underscore.
    ''' </summary>
    ''' <returns></returns>
    Public ReadOnly Property KeyNodo As String
        Get
            Return _Istituto_Cd.Trim() & "_" &
                   _Id_Albero_Processi_Cd.Trim()
        End Get
    End Property

    Public Property Macroprocesso_Ds As String
        Get
            Return _Macroprocesso_Ds
        End Get
        Set(value As String)
            _Macroprocesso_Ds = value
        End Set
    End Property

    Public Property Processo_Ds As String
        Get
            Return _Processo_Ds
        End Get
        Set(value As String)
            _Processo_Ds = value
        End Set
    End Property

    Public Property Rilevanza_231_01_Fl As String
        Get
            Return _Rilevanza_231_01_Fl
        End Get
        Set(value As String)
            _Rilevanza_231_01_Fl = value
        End Set
    End Property

    Public Property Sottoprocesso_Ds As String
        Get
            Return _Sottoprocesso_Ds
        End Get
        Set(value As String)
            _Sottoprocesso_Ds = value
        End Set
    End Property











End Class
