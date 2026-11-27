Imports System.Security.Cryptography
Imports System.Text
''' <summary>
''' classe helper per la crittografia e decrittografia di stringhe 
''' utilizzando l'API di protezione dei dati di Windows (DPAPI). 
''' Fornisce metodi per crittografare e decrittografare stringhe in modo sicuro, 
''' restituendo i dati crittografati come stringhe codificate in Base64.
''' </summary>
Public Class CryptoHelper
    ''' <summary>
    ''' Encrypts a string using the Windows Data Protection API (DPAPI) and returns the encrypted data as a Base64-encoded string.
    ''' </summary>
    ''' <param name="clearText">testo in chiaro</param>
    ''' <returns>testo criptato </returns>
    Public Shared Function EncryptString(clearText As String) As String

        Dim data As Byte() = Encoding.UTF8.GetBytes(clearText)

        Dim encryptedData As Byte() =
            ProtectedData.Protect(
                data,
                Nothing,
                DataProtectionScope.CurrentUser)

        Return Convert.ToBase64String(encryptedData)

    End Function
    ''' <summary>
    ''' decrypts a Base64-encoded string that was encrypted using the Windows Data Protection API (DPAPI) and returns the original clear text string.
    ''' </summary>
    ''' <param name="cipherText">testo criptato</param>
    ''' <returns>testo decriptata</returns>
    Public Shared Function DecryptString(cipherText As String) As String

        Dim encryptedData As Byte() =
            Convert.FromBase64String(cipherText)

        Dim clearData As Byte() =
            ProtectedData.Unprotect(
                encryptedData,
                Nothing,
                DataProtectionScope.CurrentUser)

        Return Encoding.UTF8.GetString(clearData)

    End Function

End Class