Imports System.Security.Cryptography
Imports System.Text

Namespace BLL

    ''' <summary>
    ''' 密碼雜湊：單一欄位儲存格式 "Base64(Salt):Base64(SHA256(Salt||UTF8(Password)))"，
    ''' 對應 user_accounts.password_hash 單欄位設計(比照 bcrypt/argon2 自帶鹽值字串的慣例)。
    ''' </summary>
    Public Class PasswordHelper

        Public Shared Function HashPassword(password As String) As String
            Dim salt(15) As Byte
            Using rng As New RNGCryptoServiceProvider()
                rng.GetBytes(salt)
            End Using
            Return HashPassword(password, salt)
        End Function

        Private Shared Function HashPassword(password As String, salt As Byte()) As String
            Dim pwBytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim combined(salt.Length + pwBytes.Length - 1) As Byte
            Array.Copy(salt, 0, combined, 0, salt.Length)
            Array.Copy(pwBytes, 0, combined, salt.Length, pwBytes.Length)

            Dim hash As Byte()
            Using sha As SHA256 = SHA256.Create()
                hash = sha.ComputeHash(combined)
            End Using

            Return Convert.ToBase64String(salt) & ":" & Convert.ToBase64String(hash)
        End Function

        Public Shared Function VerifyPassword(password As String, storedHash As String) As Boolean
            If String.IsNullOrEmpty(storedHash) Then Return False
            Dim parts As String() = storedHash.Split(":"c)
            If parts.Length <> 2 Then Return False

            Dim salt As Byte()
            Dim expectedHash As Byte()
            Try
                salt = Convert.FromBase64String(parts(0))
                expectedHash = Convert.FromBase64String(parts(1))
            Catch
                Return False
            End Try

            Dim computed As String = HashPassword(password, salt)
            Dim computedHash As Byte() = Convert.FromBase64String(computed.Split(":"c)(1))

            If computedHash.Length <> expectedHash.Length Then Return False
            Dim diff As Integer = 0
            For i As Integer = 0 To computedHash.Length - 1
                diff = diff Or (computedHash(i) Xor expectedHash(i))
            Next
            Return diff = 0
        End Function

    End Class

End Namespace
