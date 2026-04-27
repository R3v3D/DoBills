'Imports Microsoft.Data.Sqlite
'Imports System.Data

'Module DbManager
'    ' This is updated by your Form's InitializeDataConnection sub
'    Public Property CurrentDbPath As String = ""

'    Private Function GetConnectionString() As String
'        ' Keeping it simple and direct
'        Return $"Data Source={CurrentDbPath};"
'    End Function

'    ' <summary>
'    ' Validates that the file has 2 tables (Bills/Funds) with the 
'    ' exact 6 fields in the exact order: ID, Date, Description, Amount, Note, X.
'    ' </summary>
'    ' Remove "Shared" here if this is inside a Module
'    Public Function ValidateDatabaseStructure() As Boolean
'        Try
'            Using conn As New SqliteConnection(GetConnectionString())
'                conn.Open()

'                ' 1. Pull the column info for the Bills table
'                Dim cmd As New SqliteCommand("PRAGMA table_info(Bills);", conn)
'                Dim dt As New DataTable()
'                dt.Load(cmd.ExecuteReader())

'                ' 2. Check column count first
'                If dt.Rows.Count <> 6 Then
'                    MsgBox("Schema Error: Expected 6 columns, but found " & dt.Rows.Count)
'                    Return False
'                End If

'                ' 3. Check names and order (The "vocal" loop)
'                Dim expected As String() = {"ID", "Date", "Description", "Amount", "Note", "X"}

'                For i As Integer = 0 To 5
'                    ' Compare the actual name from SQLite to our expected array
'                    If dt.Rows(i)("name").ToString().ToLower() <> expected(i).ToLower() Then
'                        ' This MsgBox will trigger if the order or name is wrong
'                        MsgBox("Validation Failed!" & Environment.NewLine &
'                           "Position: " & i & Environment.NewLine &
'                           "Expected: " & expected(i) & Environment.NewLine &
'                           "Actually Found: " & dt.Rows(i)("name").ToString())
'                        Return False
'                    End If
'                Next

'            End Using
'            Return True ' If we made it through the loop, it's a match!
'        Catch ex As Exception
'            ' This catches cases where the 'Bills' table doesn't even exist
'            MsgBox("Critical Database Error: " & ex.Message)
'            Return False
'        End Try
'    End Function

'    ''' <summary>
'    ''' The "Emergency Builder" - Creates the structure if the template is missing.
'    ''' </summary>
'    Public Sub EnsureSchema()
'        ' Using brackets [] because 'Date' and 'Description' can be reserved words
'        Dim sqlTableLayout As String = " (ID INTEGER PRIMARY KEY AUTOINCREMENT, " &
'                                       "[Date] TEXT, [Description] TEXT, Amount REAL, [Note] TEXT, X INTEGER);"

'        ExecuteSql("CREATE TABLE IF NOT EXISTS Bills" & sqlTableLayout)
'        ExecuteSql("CREATE TABLE IF NOT EXISTS Funds" & sqlTableLayout)
'    End Sub

'    ''' <summary>
'    ''' Standard SELECT tool. Use this to fill your dgvBills and dgvFunds.
'    ''' </summary>
'    Public Function GetDataTable(sql As String) As DataTable
'        Dim dt As New DataTable()
'        Try
'            Using conn As New SqliteConnection(GetConnectionString())
'                Using cmd As New SqliteCommand(sql, conn)
'                    conn.Open()
'                    dt.Load(cmd.ExecuteReader())
'                End Using
'            End Using
'        Catch ex As Exception
'            MsgBox("Database Error: " & ex.Message)
'        End Try
'        Return dt
'    End Function

'    ''' <summary>
'    ''' Standard Action tool. Use for INSERT, UPDATE (Checking the 'X'), and DELETE.
'    ''' </summary>
'    Public Sub ExecuteSql(sql As String)
'        Try
'            Using conn As New SqliteConnection(GetConnectionString())
'                Using cmd As New SqliteCommand(sql, conn)
'                    conn.Open()
'                    cmd.ExecuteNonQuery()
'                End Using
'            End Using
'        Catch ex As Exception
'            MsgBox("Update Error: " & ex.Message)
'        End Try
'    End Sub
'End Module