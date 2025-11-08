Imports System
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Collections.Generic

Module Module1

    ''' <summary>
    ''' Главная точка входа приложения
    ''' </summary>
    Sub Main(args As String())
        If args.Length = 0 Then
            ShowUsage()
            Return
        End If

        Dim algorithm As String = ""
        Dim filePath As String = ""
        Dim showList As Boolean = False

        ' Парсинг аргументов
        For i As Integer = 0 To args.Length - 1
            Select Case args(i).ToLower()
                Case "-a", "--algorithm", "/a"
                    If i + 1 < args.Length Then
                        algorithm = args(i + 1).ToLower()
                        i += 1
                    End If
                Case "-f", "--file", "/f"
                    If i + 1 < args.Length Then
                        filePath = args(i + 1)
                        i += 1
                    End If
                Case "-l", "--list", "/l"
                    showList = True
                Case "-h", "--help", "/?", "/help"
                    ShowUsage()
                    Return
            End Select
        Next

        ' Показать список алгоритмов
        If showList Then
            ShowAlgorithms()
            Return
        End If

        ' Проверка наличия файла
        If String.IsNullOrEmpty(filePath) Then
            Console.WriteLine("Ошибка: Не указан файл для обработки.")
            Console.WriteLine("Используйте -f <путь_к_файлу>")
            Return
        End If

        If Not File.Exists(filePath) Then
            Console.WriteLine("Ошибка: Файл не найден: " & filePath)
            Return
        End If

        ' Если алгоритм не указан, вычислить все
        If String.IsNullOrEmpty(algorithm) Then
            ComputeAllHashes(filePath)
        Else
            ComputeHash(filePath, algorithm)
        End If
    End Sub

    ''' <summary>
    ''' Показать справку по использованию
    ''' </summary>
    Sub ShowUsage()
        Console.WriteLine("cedar.pine - Утилита для подсчета контрольных сумм")
        Console.WriteLine()
        Console.WriteLine("Использование:")
        Console.WriteLine("  cedar.pine -f <файл> [-a <алгоритм>]")
        Console.WriteLine()
        Console.WriteLine("Параметры:")
        Console.WriteLine("  -f, --file <путь>     Путь к файлу для обработки")
        Console.WriteLine("  -a, --algorithm <алг> Алгоритм хеширования (по умолчанию - все)")
        Console.WriteLine("  -l, --list            Показать список доступных алгоритмов")
        Console.WriteLine("  -h, --help            Показать эту справку")
        Console.WriteLine()
        Console.WriteLine("Примеры:")
        Console.WriteLine("  cedar.pine -f file.txt")
        Console.WriteLine("  cedar.pine -f file.txt -a md5")
        Console.WriteLine("  cedar.pine -l")
    End Sub

    ''' <summary>
    ''' Показать список доступных алгоритмов
    ''' </summary>
    Sub ShowAlgorithms()
        Console.WriteLine("Доступные алгоритмы хеширования:")
        Console.WriteLine()
        Console.WriteLine("  MD5        - Message Digest Algorithm 5 (128 бит)")
        Console.WriteLine("  SHA1       - Secure Hash Algorithm 1 (160 бит)")
        Console.WriteLine("  SHA256     - Secure Hash Algorithm 256 (256 бит)")
        Console.WriteLine("  SHA384     - Secure Hash Algorithm 384 (384 бит)")
        Console.WriteLine("  SHA512     - Secure Hash Algorithm 512 (512 бит)")
        Console.WriteLine("  RIPEMD160  - RACE Integrity Primitives Evaluation Message Digest 160 (160 бит)")
        Console.WriteLine("  CRC32      - Cyclic Redundancy Check 32 (32 бит)")
        Console.WriteLine("  ADLER32    - Adler-32 checksum (32 бит)")
        Console.WriteLine()
        Console.WriteLine("Используйте: cedar.pine -f <файл> -a <алгоритм>")
    End Sub

    ''' <summary>
    ''' Вычислить все хеши для файла
    ''' </summary>
    Sub ComputeAllHashes(filePath As String)
        Dim algorithms As String() = {"md5", "sha1", "sha256", "sha384", "sha512", "ripemd160", "crc32", "adler32"}
        
        Console.WriteLine("Вычисление контрольных сумм для файла: " & filePath)
        Console.WriteLine("Размер файла: " & FormatFileSize(New FileInfo(filePath).Length))
        Console.WriteLine()
        
        For Each alg As String In algorithms
            ComputeHash(filePath, alg)
        Next
    End Sub

    ''' <summary>
    ''' Вычислить хеш для файла используя указанный алгоритм
    ''' </summary>
    Sub ComputeHash(filePath As String, algorithm As String)
        Try
            Dim hashValue As String = ""
            Dim algorithmName As String = ""

            Select Case algorithm.ToLower()
                Case "md5"
                    hashValue = ComputeMD5(filePath)
                    algorithmName = "MD5"
                Case "sha1"
                    hashValue = ComputeSHA1(filePath)
                    algorithmName = "SHA1"
                Case "sha256"
                    hashValue = ComputeSHA256(filePath)
                    algorithmName = "SHA256"
                Case "sha384"
                    hashValue = ComputeSHA384(filePath)
                    algorithmName = "SHA384"
                Case "sha512"
                    hashValue = ComputeSHA512(filePath)
                    algorithmName = "SHA512"
                Case "ripemd160"
                    hashValue = ComputeRIPEMD160(filePath)
                    algorithmName = "RIPEMD160"
                Case "crc32"
                    hashValue = ComputeCRC32(filePath)
                    algorithmName = "CRC32"
                Case "adler32"
                    hashValue = ComputeAdler32(filePath)
                    algorithmName = "Adler32"
                Case Else
                    Console.WriteLine("Ошибка: Неизвестный алгоритм '" & algorithm & "'")
                    Console.WriteLine("Используйте -l для списка доступных алгоритмов")
                    Return
            End Select

            Console.WriteLine(algorithmName & "  : " & hashValue)
        Catch ex As Exception
            Console.WriteLine("Ошибка при вычислении " & algorithm & ": " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Вычислить MD5 хеш
    ''' </summary>
    Function ComputeMD5(filePath As String) As String
        Using md5 As MD5 = MD5.Create()
            Using stream As FileStream = File.OpenRead(filePath)
                Dim hashBytes As Byte() = md5.ComputeHash(stream)
                Return BytesToHex(hashBytes)
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Вычислить SHA1 хеш
    ''' </summary>
    Function ComputeSHA1(filePath As String) As String
        Using sha1 As SHA1 = SHA1.Create()
            Using stream As FileStream = File.OpenRead(filePath)
                Dim hashBytes As Byte() = sha1.ComputeHash(stream)
                Return BytesToHex(hashBytes)
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Вычислить SHA256 хеш
    ''' </summary>
    Function ComputeSHA256(filePath As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Using stream As FileStream = File.OpenRead(filePath)
                Dim hashBytes As Byte() = sha256.ComputeHash(stream)
                Return BytesToHex(hashBytes)
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Вычислить SHA384 хеш
    ''' </summary>
    Function ComputeSHA384(filePath As String) As String
        Using sha384 As SHA384 = SHA384.Create()
            Using stream As FileStream = File.OpenRead(filePath)
                Dim hashBytes As Byte() = sha384.ComputeHash(stream)
                Return BytesToHex(hashBytes)
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Вычислить SHA512 хеш
    ''' </summary>
    Function ComputeSHA512(filePath As String) As String
        Using sha512 As SHA512 = SHA512.Create()
            Using stream As FileStream = File.OpenRead(filePath)
                Dim hashBytes As Byte() = sha512.ComputeHash(stream)
                Return BytesToHex(hashBytes)
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Вычислить RIPEMD160 хеш
    ''' </summary>
    Function ComputeRIPEMD160(filePath As String) As String
        Try
            Using ripemd160 As RIPEMD160 = RIPEMD160.Create()
                Using stream As FileStream = File.OpenRead(filePath)
                    Dim hashBytes As Byte() = ripemd160.ComputeHash(stream)
                    Return BytesToHex(hashBytes)
                End Using
            End Using
        Catch ex As Exception
            ' RIPEMD160 может быть недоступен в некоторых версиях .NET
            Throw New NotSupportedException("RIPEMD160 не поддерживается в данной версии .NET Framework", ex)
        End Try
    End Function

    ''' <summary>
    ''' Вычислить CRC32 контрольную сумму
    ''' </summary>
    Function ComputeCRC32(filePath As String) As String
        Dim crc As UInteger = &HFFFFFFFFUI
        Dim polynomial As UInteger = &HEDB88320UI

        Using stream As FileStream = File.OpenRead(filePath)
            Dim buffer As Byte() = New Byte(8191) {}
            Dim bytesRead As Integer

            Do
                bytesRead = stream.Read(buffer, 0, buffer.Length)
                For i As Integer = 0 To bytesRead - 1
                    crc = crc Xor buffer(i)
                    For j As Integer = 0 To 7
                        If (crc And 1) = 1 Then
                            crc = (crc >> 1) Xor polynomial
                        Else
                            crc >>= 1
                        End If
                    Next
                Next
            Loop While bytesRead > 0
        End Using

        crc = crc Xor &HFFFFFFFFUI
        Return Convert.ToUInt32(crc).ToString("X8")
    End Function

    ''' <summary>
    ''' Вычислить Adler-32 контрольную сумму
    ''' </summary>
    Function ComputeAdler32(filePath As String) As String
        Dim a As UInteger = 1
        Dim b As UInteger = 0
        Const MOD_ADLER As UInteger = 65521

        Using stream As FileStream = File.OpenRead(filePath)
            Dim buffer As Byte() = New Byte(8191) {}
            Dim bytesRead As Integer

            Do
                bytesRead = stream.Read(buffer, 0, buffer.Length)
                For i As Integer = 0 To bytesRead - 1
                    a = (a + buffer(i)) Mod MOD_ADLER
                    b = (b + a) Mod MOD_ADLER
                Next
            Loop While bytesRead > 0
        End Using

        Dim result As UInteger = (b << 16) Or a
        Return Convert.ToUInt32(result).ToString("X8")
    End Function

    ''' <summary>
    ''' Преобразовать массив байтов в шестнадцатеричную строку
    ''' </summary>
    Function BytesToHex(bytes As Byte()) As String
        Dim sb As New StringBuilder(bytes.Length * 2)
        For Each b As Byte In bytes
            sb.Append(b.ToString("X2"))
        Next
        Return sb.ToString()
    End Function

    ''' <summary>
    ''' Форматировать размер файла для отображения
    ''' </summary>
    Function FormatFileSize(bytes As Long) As String
        Dim sizes() As String = {"B", "KB", "MB", "GB", "TB"}
        Dim order As Double = 0
        Dim size As Double = bytes

        While size >= 1024 AndAlso order < sizes.Length - 1
            order += 1
            size = size / 1024
        End While

        Return String.Format("{0:0.##} {1}", size, sizes(order))
    End Function

End Module

