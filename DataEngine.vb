Imports System.IO

Module DataEngine
    Public dtBills As DataTable
    Public dtFunds As DataTable

    Public ReadOnly Property IsDataLocationValid As Boolean
        Get
            Dim path As String = My.Settings.DataFilePath
            ' It must not be empty AND the folder must actually exist on the drive
            Return Not String.IsNullOrEmpty(path) AndAlso IO.Directory.Exists(path)
        End Get
    End Property

    Public Sub InitializeDataConnection(Optional forcePrompt As Boolean = False)
        Dim currentPath As String = My.Settings.DataFilePath

        ' Determine if we are in a "broken" or "first-run" state
        If forcePrompt OrElse Not IsDataLocationValid Then
            Using fbd As New FolderBrowserDialog()
                fbd.Description = "Select your DoBills XML Data Folder"
                fbd.SelectedPath = If(IO.Directory.Exists(currentPath), currentPath, Application.StartupPath)

                If fbd.ShowDialog() = DialogResult.OK Then
                    My.Settings.DataFilePath = fbd.SelectedPath
                    My.Settings.Save()

                    ' If switching paths, wipe the current memory-resident data
                    dtBills?.Clear()
                    dtFunds?.Clear()
                Else
                    ' If they cancel and we have no valid path, we can't continue
                    If Not IsDataLocationValid Then
                        MsgBox("A valid data location is required.")
                        Application.Exit()
                        Return
                    End If
                End If
            End Using
        End If

        ' Now that path is guaranteed, run the startup sequence
        PrepareDataEngine()
        LoadData()
    End Sub

    Public Sub PrepareDataEngine()
        ' 1. Define the Schema (Blueprint)
        dtBills = New DataTable("Bills")
        dtBills.Columns.Add("EntryDate", GetType(DateTime))
        dtBills.Columns.Add("Description", GetType(String))
        dtBills.Columns.Add("Amount", GetType(Decimal))
        dtBills.Columns.Add("X", GetType(Boolean))
        dtBills.Columns.Add("Note", GetType(String))

        dtFunds = dtBills.Clone()
        dtFunds.TableName = "Funds"

        ' 3. Hook up the DATA-ONLY handler
        ' This prevents the user from bypassing limits via imports or background tasks
        AddHandler dtBills.TableNewRow, AddressOf EnforceRecordLimit
        AddHandler dtFunds.TableNewRow, AddressOf EnforceRecordLimit

        ' 2. Load the XML (The time-consuming part)
        ' This is what makes the Splash Screen persist for a few seconds
        LoadData()

        ' 3. Pre-calculate so the Main Form has numbers ready immediately
        GetCalculatedTotals()
    End Sub

    Public Sub LoadData()
        Dim billsFile As String = Path.Combine(My.Settings.DataFilePath, "bills.xml")
        Dim fundsFile As String = Path.Combine(My.Settings.DataFilePath, "funds.xml")

        Try
            ' 1. Initialize if needed
            If dtBills Is Nothing Then dtBills = New DataTable("Bills")
            If dtFunds Is Nothing Then dtFunds = New DataTable("Funds")

            ' 2. Standard Read (No extra arguments to break the compiler)
            If IO.File.Exists(billsFile) Then
                dtBills.Clear()
                dtBills.ReadXml(billsFile)
            End If

            If IO.File.Exists(fundsFile) Then
                dtFunds.Clear()
                dtFunds.ReadXml(fundsFile)
            End If

            ' 3. The "Insanity Fix": If ReadXml turned our column into a String, 
            ' we must ensure the DataView treats it as a Date.
            ' (We do this in the Filter itself to avoid re-cloning the table)

        Catch ex As Exception
            Debug.WriteLine("Load Error: " & ex.Message)
        End Try
    End Sub

    Public Function GetCalculatedTotals(Optional uiFilter As String = "") As (Bills As Decimal, Funds As Decimal)
        If dtBills Is Nothing OrElse dtFunds Is Nothing Then Return (0D, 0D)

        Try
            ' Combine your "Unpaid" filter (X=False) with the Date filter from the UI
            Dim finalFilter As String = "X = False OR X IS NULL"

            If Not String.IsNullOrEmpty(uiFilter) Then
                ' Wrap in parens to ensure the AND applies to the whole date logic
                finalFilter = String.Format("({0}) AND ({1})", finalFilter, uiFilter)
            End If

            Dim billsSum = dtBills.Compute("Sum(Amount)", finalFilter)
            Dim fundsSum = dtFunds.Compute("Sum(Amount)", finalFilter)

            Dim bTotal As Decimal = If(IsDBNull(billsSum), 0D, CDec(billsSum))
            Dim fTotal As Decimal = If(IsDBNull(fundsSum), 0D, CDec(fundsSum))

            Return (bTotal, fTotal)
        Catch ex As Exception
            Debug.WriteLine("Math Error: " & ex.Message)
            Return (0D, 0D)
        End Try
    End Function

    'Public Sub SaveDataToDisk()
    '    ' Guard against saving while loading/processing
    '    If IsLoading Then Exit Sub

    '    Dim billsFile As String = Path.Combine(My.Settings.DataFilePath, "bills.xml")
    '    Dim fundsFile As String = Path.Combine(My.Settings.DataFilePath, "funds.xml")

    '    ' DIAGNOSTIC POPUP: Run this once to see EXACTLY where it's saving
    '    MessageBox.Show("Saving to: " & billsFile)

    '    ' DEBUG: Print the path to the Output Window (Ctrl+Alt+O)
    '    Debug.WriteLine("SAVING TO: " & billsFile)

    '    Try
    '        ' Write the actual XML files
    '        dtBills.WriteXml(billsFile, XmlWriteMode.WriteSchema)
    '        dtFunds.WriteXml(fundsFile, XmlWriteMode.WriteSchema)
    '    Catch ex As Exception
    '        ' Log it or re-throw it to be caught by the UI
    '        Throw New Exception("File access error: " & ex.Message)
    '    End Try
    'End Sub

    'Public Sub SaveDataToDisk()
    '    Dim billsFile As String = Path.Combine(My.Settings.DataFilePath, "bills.xml")
    '    Dim fundsFile As String = Path.Combine(My.Settings.DataFilePath, "funds.xml")

    '    Try
    '        ' 1. Final UI Commit
    '        frmDoBills.dgvBills.EndEdit()
    '        frmDoBills.dgvFunds.EndEdit()

    '        ' 2. Save Bills (Handling both Table and DataView)
    '        SaveSourceToFile(frmDoBills.dgvBills.DataSource, billsFile)

    '        ' 3. Save Funds (Handling both Table and DataView)
    '        SaveSourceToFile(frmDoBills.dgvFunds.DataSource, fundsFile)

    '        Debug.WriteLine("HARD SAVE SUCCESSFUL AT " & Now.ToLongTimeString())
    '    Catch ex As Exception
    '        Debug.WriteLine("CRITICAL DISK ERROR: " & ex.Message)
    '    End Try
    'End Sub

    ' This helper solves the casting error you saw in the log
    Public Sub SaveDataToDisk()
        Try
            ' 1. FORCE the grid to finish the current edit
            ' This is the most common reason for "missing" the last record
            frmDoBills.dgvBills.EndEdit()
            frmDoBills.Validate()

            ' 2. Use the path from settings
            Dim folderPath As String = My.Settings.DataFilePath

            ' 3. Safety Check: If the folder doesn't exist, create it
            If Not Directory.Exists(folderPath) Then
                Directory.CreateDirectory(folderPath)
            End If

            Dim billsFile As String = Path.Combine(folderPath, "bills.xml")

            ' 4. Access the DataTable and save
            Dim dtB As DataTable = GetTableFromGrid(frmDoBills.dgvBills)

            If dtB IsNot Nothing Then
                ' This pushes the "Proposed" changes into the "Current" row state
                dtB.AcceptChanges()

                dtB.WriteXml(billsFile, XmlWriteMode.WriteSchema)
                Debug.WriteLine("SAVED TO SETTINGS PATH: " & billsFile)
                Debug.WriteLine("RECORDS SAVED: " & dtB.Rows.Count)
            End If

        Catch ex As Exception
            MsgBox("Save failed: " & ex.Message)
        End Try
    End Sub

    ' Helper to extract the DataTable regardless of how it's bound
    Public Function GetTableFromGrid(dgv As DataGridView) As DataTable
        ' If you bound the grid to a DataView or DataTable
        If dgv.DataSource IsNot Nothing Then
            If TypeOf dgv.DataSource Is DataView Then
                Return DirectCast(dgv.DataSource, DataView).Table
            ElseIf TypeOf dgv.DataSource Is DataTable Then
                Return DirectCast(dgv.DataSource, DataTable)
            End If
        End If
        Return Nothing
    End Function
End Module
