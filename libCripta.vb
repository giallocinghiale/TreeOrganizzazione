Option Strict Off
Option Explicit On
''' <summary>
''' modulo per la criptazione e decriptazione di stringhe
''' </summary>
Module libCripta

    Public Function Cripta(ByRef strOriginale As Object) As String
        Dim StringaCriptata As String
        Dim IndiceCaratteri As Integer
        Dim LunghezzaStringaDaCriptare As Integer
        Dim ChrPrimo As Integer
        Dim ChrSecondo As Integer
        Dim ChrTerzo As Integer

        'di default la stringa di ritorno e vuota
        StringaCriptata = String.Empty

RicaricaCaratteri:

        'assegno valori Random
        ChrPrimo = CInt(Rnd() * 255)
        ChrSecondo = CInt(Rnd() * 255)
        'ricavo anche il terzo il carattere
        ChrTerzo = CInt((ChrPrimo / 2)) + ChrSecondo

        ' se il carattere ricavato non ha valore
        If (ChrTerzo / 4) = 0 Then
            'ricalcolo i valori
            GoTo RicaricaCaratteri
            ' se il carattere ricavato e minore di 50
        ElseIf (ChrTerzo / 4) < 50 Then
            'ricalcolo i valori
            GoTo RicaricaCaratteri
        End If

        'ricavo la lunghezza della stringa
        LunghezzaStringaDaCriptare = Len(strOriginale)

        ' cicla per i caratteri della stringa da criptare
        For IndiceCaratteri = 1 To LunghezzaStringaDaCriptare
            'se il carattere ha un valore
            If Asc(Mid(strOriginale, IndiceCaratteri, 1)) <> 0 Then
                ' aggiungo il carattere criptato
                StringaCriptata &= Chr(Asc(Mid(strOriginale, IndiceCaratteri, 1)) + Int((ChrTerzo / 4)))
            Else
                'aggiungo il carattere
                StringaCriptata &= Chr(Asc(Mid(strOriginale, IndiceCaratteri, 1)))
            End If
        Next

        ' aggiungo i caratteri caricati prima
        StringaCriptata = Chr(ChrPrimo) & StringaCriptata & Chr(ChrSecondo)

        ' ritorna la stringa criptata
        Return StringaCriptata

    End Function


    Public Function DeCripta(ByRef strCriptata As Object) As String

        Dim StringaDaDecriptare As String
        Dim StringaDecriptata As String
        Dim LunghezzaStringaDaDecriptare As Integer
        Dim IndiceCaratteri As Integer

        Dim ChrPrimo As Integer
        Dim ChrSecondo As Integer
        Dim ChrTerzo As Integer

        'di default la stringa di ritorno e vuota
        StringaDecriptata = String.Empty

        If strCriptata = "" Then
            'log
            'LoggaInformazione("Nessun valore criptato inserito nel file INI", True)
            Return StringaDecriptata
            Exit Function
        End If

        ' elimino il primo e l'ultimo carattere dalla stringa da decriptare
        StringaDaDecriptare = Mid(strCriptata, 2, Len(strCriptata) - 2)
        ' ricavo i caratteri
        ChrPrimo = Asc(Left(strCriptata, 1))
        ChrSecondo = Asc(Right(strCriptata, 1))
        ChrTerzo = (ChrPrimo / 2) + ChrSecondo

        'ricavo la lunghezza della stringa da convertire
        LunghezzaStringaDaDecriptare = Len(StringaDaDecriptare)

        'ciclo su i caratteri della stringa da decriptare
        For IndiceCaratteri = 1 To LunghezzaStringaDaDecriptare
            'se il carattere non è nullo
            If Asc(Mid(StringaDaDecriptare, IndiceCaratteri, 1)) <> 0 Then
                'assegno il carattere alla stringa, decriptando il carattere secondo la differenza sul codice asci
                StringaDecriptata &= Chr(Asc(Mid(StringaDaDecriptare, IndiceCaratteri, 1)) - Int((ChrTerzo / 4)))
            Else
                'assegno il caratere alla stringa senza effettuando il decript
                StringaDecriptata &= Chr(Asc(Mid(StringaDaDecriptare, IndiceCaratteri, 1)))
            End If
        Next

        'ritorna la stringa decriptata
        Return StringaDecriptata

        Exit Function
ERRDeCripta:
        MsgBox("Si é generato un errore durante la decriptazione della stringa, ricontrollare e riprovare" & vbCr & Err.Number & ":" & Err.Description & "libcripta.decripta")
    End Function

End Module