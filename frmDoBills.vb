Imports System.Data
Imports System.Linq
Imports System.IO
Imports System.Windows.Forms
Imports System.Drawing.Drawing2D
Imports StoreLicensingHelper
Imports System.Xml.Serialization
Imports System.ComponentModel

Public Class frmDoBills

#Region "My Defines"

    Public CurrentGrid As String = "Bills"

    Public DueDateSelected As Date
    Public TempDueDateSelected As Date
    Public CLEAR_DUEDATE As Boolean
    Public InitialDueDate As Boolean
    Public REMAINDER_DEFICIT As Boolean = False

    Private dtBills As DataTable
    Private dtFunds As DataTable

    ' --- LICENSE FLAGS (Fixes BC03451) ---
    Private IsMilitaryLicense As Boolean = False
    Private IsProLicense As Boolean = False
    Private EasterEggActive As Boolean = False
    Private MaxRecordsAllowed As Integer = 40 ' Default for Free Version

    ' Track which grid is currently active
    Private CurrentGridName As String = "Bills"

    Private isInitializing As Boolean = True
    'Private IsLoading As Boolean = True

    Private _isDirty As Boolean = False

    ' Optional: A property to handle the color change automatically
    Public Property IsDirty As Boolean
        Get
            Return _isDirty
        End Get
        Set(value As Boolean)
            _isDirty = value
            If _isDirty Then
                btnSave.ForeColor = Color.Gold
            Else
                btnSave.ForeColor = Color.White
            End If
        End Set
    End Property

    ' UI Constants for Segoe MDL2 Assets
    Public Const ICON_LOCKED As String = ChrW(&HE1F6)
    Public Const ICON_UNLOCKED As String = ChrW(&HE1F7)

    ' Standard Fonts to ensure consistency
    Public FONT_ICONS As New Font("Segoe MDL2 Assets", 12)
    Public FONT_NUMBERS As New Font("Calibri", 12, FontStyle.Bold)
#End Region

#Region "My Functions"

    ''' <summary>
    ''' Helper to reduce code duplication for Pro status
    ''' </summary>
    Private Sub ApplyProStatus(titleText As String)
        IsProLicense = True
        MaxRecordsAllowed = 9999
        Me.lblTitle.Text = titleText
        My.Settings.LastSyncDate = DateTime.Today ' Reset the 10-day clock
        My.Settings.Save()
        UpdateLimitDisplay()
    End Sub

    ''' <summary>
    ''' Updates local settings with the latest Store data
    ''' </summary>
    Private Sub UpdateSyncSettings(expiryDate As String)
        Dim parsedDate As DateTime
        If DateTime.TryParse(expiryDate, parsedDate) Then
            My.Settings.LastKnownExpiry = parsedDate
        End If
        My.Settings.LastSyncDate = DateTime.Today
        My.Settings.Save()
    End Sub

    'If IsProLicense Then ToolTip.SetToolTip(lblRecordUsage, "Days Remaining Is " & daysRemaining)

    Private Sub HandleGracePeriod()
        ' 1. Check if we even care about a grace period
        ' If it's not Pro, it's just the Free version. Period.
        If Not AppState.IsProLicense Then
            lblTitle.Text = "- Free Version (" & AppState.MaxRecordsAllowed & "-Records limit)"
            lblRecordsAllowed.BackColor = Color.Transparent
            lblRecordsAllowed.Font = FONT_NUMBERS
            lblRecordsAllowed.Text = AppState.MaxRecordsAllowed.ToString()
            Return ' Exit early; don't calculate days
        End If

        ' 2. If we ARE Pro, check if we are offline
        Dim daysSinceLastSync As Integer = (DateTime.Today - My.Settings.LastSyncDate.Date).Days
        Dim graceDaysRemaining As Integer = 10 - daysSinceLastSync

        If graceDaysRemaining > 0 Then
            ' Within 10 day window - Show Gold/Unlocked
            lblRecordsAllowed.BackColor = Color.Gold
            lblRecordsAllowed.Font = FONT_ICONS
            lblRecordsAllowed.Text = ICON_UNLOCKED
            lblTitle.Text = "- (Offline Mode: " & graceDaysRemaining & " days left to sync)"
        Else
            ' Expired - Show Red/Locked
            lblRecordsAllowed.BackColor = Color.Red
            lblRecordsAllowed.Font = FONT_ICONS
            lblRecordsAllowed.Text = ICON_LOCKED
            lblTitle.Text = "- (Connection Required)"

            ' Drop them back to Free limits because they are too far out of sync
            AppState.MaxRecordsAllowed = If(AppState.EasterEggActive, 100, 40)
        End If
    End Sub

    Private Sub ShowExpirationPanel(daysRemaining As Integer)
        pnlExpiryWarning.BringToFront()
        pnlExpiryWarning.Visible = True

        Dim msg As String = ""
        If daysRemaining = 1 Then
            msg = "Your subscription expires tomorrow!" & vbCrLf & vbCrLf & "Please connect to the internet to renew."
        Else
            msg = "Your subscription has expired." & vbCrLf & vbCrLf & "Access is restricted until you renew."
        End If

        lblExpiryMessage.Text = msg
    End Sub

    Private Sub InitializeStartupState()
        IsLoading = True ' Lock grid events while we build the engine

        Try
            DataEngine.PrepareDataEngine()

            ' Change your AddHandler lines to this:
            AddHandler DataEngine.dtBills.RowChanged, AddressOf TableDataChanged
            AddHandler DataEngine.dtBills.RowDeleted, AddressOf TableDataChanged

            AddHandler DataEngine.dtFunds.RowChanged, AddressOf TableDataChanged
            AddHandler DataEngine.dtFunds.RowDeleted, AddressOf TableDataChanged

            ' 2. Load data (This uses your Settings path internally)
            LoadData()

            ' 3. Prepare the Grids (Manual Column Setup)
            FormatFinancialGrid(dgvBills)
            FormatFinancialGrid(dgvFunds)

            ' 4. Bind using DataViews with your Specific Sorting Rules
            ' Bills: Chronological (Oldest at top)
            Dim viewBills As New DataView(DataEngine.dtBills)
            viewBills.Sort = "EntryDate ASC"
            dgvBills.DataSource = viewBills

            ' Funds: Reverse Chronological (Newest at top)
            Dim viewFunds As New DataView(DataEngine.dtFunds)
            viewFunds.Sort = "EntryDate DESC"
            dgvFunds.DataSource = viewFunds

            ' 5. UI Polishing & "Blackout Fix"
            EnableDoubleBuffered(dgvBills)
            EnableDoubleBuffered(dgvFunds)

            CalcTotals()
            Me.Update()

        Catch ex As Exception
            MessageBox.Show("Startup Error: " & ex.Message, "DoBills Error")
        Finally
            IsLoading = False
        End Try
    End Sub

    ' Helper to keep the code clean
    Private Sub EnableDoubleBuffered(dgv As DataGridView)
        GetType(DataGridView).GetProperty("DoubleBuffered",
        System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic).
        SetValue(dgv, True, Nothing)
    End Sub

    Private Sub AddDefaultRow(dt As DataTable)
        Dim dr As DataRow = dt.NewRow()
        dr("ID") = 0 ' Temporary ID
        dr("Date") = Today.ToString("yyyy-MM-dd")
        dr("Description") = "New Entry"
        dr("Amount") = 0.0
        dr("Note") = ""
        dr("X") = 0
        dt.Rows.Add(dr)
    End Sub

    Private Sub SetBackupLocation()
        Using fbd As New FolderBrowserDialog
            fbd.Description = "Select your dedicated Backup Drive or Folder"
            fbd.ShowNewFolderButton = True

            If Not String.IsNullOrEmpty(My.Settings.BackupFolderPath) Then
                fbd.SelectedPath = My.Settings.BackupFolderPath
            End If

            If fbd.ShowDialog() = DialogResult.OK Then
                ' Normalize paths for comparison
                Dim selectedPath As String = IO.Path.GetFullPath(fbd.SelectedPath).TrimEnd(IO.Path.DirectorySeparatorChar)
                Dim liveDataPath As String = IO.Path.GetFullPath(My.Settings.DataFilePath).TrimEnd(IO.Path.DirectorySeparatorChar)

                ' ERROR CHECK: Is it the same as the data folder?
                If selectedPath.Equals(liveDataPath, StringComparison.OrdinalIgnoreCase) Then
                    MessageBox.Show("Security Rule: You cannot use your live Data folder as a Backup location." & vbCrLf & vbCrLf &
                                "Please choose a different folder or drive.", "Invalid Location",
                                MessageBoxButtons.OK, MessageBoxIcon.Hand)

                    ' Disable the menu and clear setting to be safe
                    My.Settings.BackupFolderPath = ""
                    mnuRunBackup.Enabled = False
                    Return
                End If

                Try
                    If Not IO.Directory.Exists(selectedPath) Then IO.Directory.CreateDirectory(selectedPath)

                    ' If we got here, the path is valid!
                    My.Settings.BackupFolderPath = selectedPath
                    My.Settings.Save()

                    ' ENABLE the menu now that we have a valid target
                    mnuRunBackup.Enabled = True

                    MessageBox.Show("Backup location confirmed: " & selectedPath)
                Catch ex As Exception
                    MessageBox.Show("Folder Error: " & ex.Message)
                    mnuRunBackup.Enabled = False
                End Try
            End If
        End Using
    End Sub

    Private Sub BackupData()
        ' 1. Check if the user has ever set a backup location
        If String.IsNullOrEmpty(My.Settings.BackupFolderPath) OrElse Not IO.Directory.Exists(My.Settings.BackupFolderPath) Then
            MessageBox.Show("Please select a backup location first.", "Location Required")
            SetBackupLocation()
            If String.IsNullOrEmpty(My.Settings.BackupFolderPath) Then Return
        End If

        Try
            ' 2. Define the target
            Dim backupRoot As String = My.Settings.BackupFolderPath
            Dim timestamp As String = DateTime.Now.ToString("yyyy_MM_dd_HHmmss")
            Dim targetFolder As String = IO.Path.Combine(backupRoot, "DoBills_Backup_" & timestamp)

            ' 3. Create the timestamped folder 
            ' This makes it visible in Windows Explorer immediately
            IO.Directory.CreateDirectory(targetFolder)

            ' 4. Define the source
            Dim sourceFolder As String = My.Settings.DataFilePath
            Dim filesToBackUp() As String = {"bills.xml", "funds.xml"}

            ' 5. Perform the copy
            For Each fileName In filesToBackUp
                Dim sourcePath As String = IO.Path.Combine(sourceFolder, fileName)
                Dim targetPath As String = IO.Path.Combine(targetFolder, fileName)

                If IO.File.Exists(sourcePath) Then
                    IO.File.Copy(sourcePath, targetPath, True)
                End If
            Next

            ' 6. Force a tiny wait or refresh so Windows Explorer "sees" it
            ' This ensures the folder doesn't appear "Empty" if the user opens it instantly
            Threading.Thread.Sleep(100)

            Me.lblTitle.Text = "- Backup Successful (" & DateTime.Now.ToShortTimeString() & ")"
            MessageBox.Show("Files safely copied to: " & targetFolder, "Backup Complete")

        Catch ex As Exception
            MessageBox.Show("Backup failed: " & ex.Message, "Error")
        End Try
    End Sub

    Private Sub dgv_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles dgvBills.DataError, dgvFunds.DataError
        ' Log it for your own debugging
        Debug.WriteLine("Grid Error: " & e.Exception.Message)

        ' If the error is a bad number format, give a gentle nudge
        If TypeOf e.Exception Is FormatException Then
            MessageBox.Show("Please enter a valid number in the Amount column.", "Entry Error")
        End If

        ' CRITICAL: This stops the app from crashing/showing the default error dialog
        e.ThrowException = False
    End Sub

    Private Sub InitializeDataConnection(Optional forcePrompt As Boolean = False)
        ' 1. Use the setting as a FOLDER path
        Dim currentFolder As String = My.Settings.DataFilePath

        ' Check if we need to ask the user for a location
        ' (Empty setting, Directory doesn't exist anymore, or user clicked "Change Location")
        Dim needsPrompt As Boolean = forcePrompt OrElse
                                 String.IsNullOrEmpty(currentFolder) OrElse
                                 Not Directory.Exists(currentFolder)

        If needsPrompt Then
            Using fbd As New FolderBrowserDialog()
                fbd.Description = "Select the folder where you want to store your DoBills XML data."
                fbd.ShowNewFolderButton = True

                ' Start the browser in the current folder if it exists
                If Directory.Exists(currentFolder) Then fbd.SelectedPath = currentFolder

                If fbd.ShowDialog() = DialogResult.OK Then
                    currentFolder = fbd.SelectedPath
                    My.Settings.DataFilePath = currentFolder
                    My.Settings.Save()

                    ' CRITICAL: If we are "forcing" a change while the app is open, 
                    ' we must clear the old data before loading the new folder.
                    If forcePrompt Then
                        If dtBills IsNot Nothing Then dtBills.Clear()
                        If dtFunds IsNot Nothing Then dtFunds.Clear()
                    End If
                Else
                    ' Emergency Exit: If they cancel and have NO path at all
                    If String.IsNullOrEmpty(My.Settings.DataFilePath) Then
                        MessageBox.Show("DoBills requires a data location to function.", "Setup Required")
                        Application.Exit()
                        Return
                    End If
                    ' If they cancel a "Change Location" request, just keep the old one
                    Return
                End If
            End Using
        End If

        ' 2. Finalize: Show the path in the title bar
        Me.lblTitle.Text = "- " & currentFolder

        ' 3. Fire up the engine
        ' This handles Schema definition, File Loading (ReadXml), and Grid Binding
        InitializeStartupState()
    End Sub

    Public Function CreateRoundedRegion(rect As Rectangle, radius As Integer) As Region
        Dim path As New GraphicsPath()

        path.StartFigure()
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()

        Return New Region(path)
    End Function

    Public Sub CalcTotals()
        If IsLoading Then Exit Sub

        ' 1. Get the Views
        Dim dvBills As DataView = TryCast(dgvBills.DataSource, DataView)
        Dim dvFunds As DataView = TryCast(dgvFunds.DataSource, DataView)

        ' If using BindingSource, get the view from there
        If TypeOf dgvBills.DataSource Is BindingSource Then
            dvBills = DirectCast(DirectCast(dgvBills.DataSource, BindingSource).List, DataView)
        End If

        ' 2. Calculate directly from the filtered views
        ' This respects the Date Filter AND the Checkbox status instantly
        Dim totalBills As Decimal = 0
        Dim totalFunds As Decimal = 0

        ' 1. Build the Bills Filter safely
        Dim billsFilter As String = "X = False OR X IS NULL"
        If Not String.IsNullOrEmpty(dvBills.RowFilter) Then
            billsFilter = String.Format("({0}) AND ({1})", dvBills.RowFilter, billsFilter)
        End If
        totalBills = If(IsDBNull(dvBills.Table.Compute("Sum(Amount)", billsFilter)), 0D, CDec(dvBills.Table.Compute("Sum(Amount)", billsFilter)))

        ' 2. Build the Funds Filter safely
        Dim fundsFilter As String = "X = False OR X IS NULL"
        If Not String.IsNullOrEmpty(dvFunds.RowFilter) Then
            fundsFilter = String.Format("({0}) AND ({1})", dvFunds.RowFilter, fundsFilter)
        End If
        totalFunds = If(IsDBNull(dvFunds.Table.Compute("Sum(Amount)", fundsFilter)), 0D, CDec(dvFunds.Table.Compute("Sum(Amount)", fundsFilter)))

        ' 3. Update UI
        Me.lblTotalBills.Text = FormatCurrency(totalBills)
        Me.lblTotalFunds.Text = FormatCurrency(totalFunds)

        Dim remainder As Decimal = totalFunds - totalBills
        Me.lblRemainder.Text = FormatCurrency(remainder)

        ' 4. UI Polishing
        Me.lblRemainder.ForeColor = If(remainder < 0, Color.Red, Color.SeaGreen)
        REMAINDER_DEFICIT = (remainder < 0)
        Me.lblTotalBills.ForeColor = If(totalBills < 0, Color.Red, Color.Black)
        Me.lblDoBills.Text = "Analysis as of " & Now.ToString("G")
    End Sub

    ' 1. The moment the box is clicked, the "Dirty" state changes.
    ' We force it to commit immediately instead of waiting for a focus change.
    Private Sub Grids_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles dgvBills.CurrentCellDirtyStateChanged, dgvFunds.CurrentCellDirtyStateChanged
        If IsLoading Then Exit Sub

        Dim dgv = DirectCast(sender, DataGridView)

        ' Only act if it's the checkbox column (assuming your checkbox is "X")
        If dgv.CurrentCell.OwningColumn.Name = "X" Then
            ' 1. Push the UI value to the cell
            dgv.CommitEdit(DataGridViewDataErrorContexts.Commit)

            ' 2. Force the Data Source to accept the change immediately
            ' This is the "secret sauce" that makes the DataTable update without leaving the row
            If dgv.DataSource IsNot Nothing Then
                Dim cm As CurrencyManager = DirectCast(dgv.BindingContext(dgv.DataSource), CurrencyManager)
                cm.EndCurrentEdit()
            End If

            ' 3. Since EndCurrentEdit might not trigger CellValueChanged in some setups,
            ' we call CalcTotals directly here to be 100% sure.
            CalcTotals()
        End If
    End Sub

    ' 2. Because of the CommitEdit above, this event will now fire the instant 
    ' the user clicks, rather than when they leave the row.
    Private Sub Grids_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBills.CellValueChanged, dgvFunds.CellValueChanged
        If IsLoading OrElse e.RowIndex < 0 Then Exit Sub

        ' Flag the data as changed for your save logic
        Me.IsDirty = True

        ' Recalculate totals immediately
        CalcTotals()
    End Sub

    Private Function GetMaxRecordsAllowed() As Integer
        Dim baseLimit As Integer = 40 ' Default Free

        ' Check Paid Tiers
        Select Case My.Settings.IsPaidVersion
            Case 1, 2
                baseLimit = 500
        End Select

        ' Check Easter Egg
        Dim eggLimit As Integer = 0
        If My.Settings.MilitaryPerk Then
            eggLimit = 100
        End If

        ' Return whichever is higher: the License or the Egg
        Return Math.Max(baseLimit, eggLimit)
    End Function

    Private Function GetTotalRecordsUsed() As Integer
        ' Count the actual rows visible in the Grids
        ' We subtract 1 if AllowUserToAddRows is True to ignore the empty "*" row
        Dim currentBills As Integer = dgvBills.Rows.Count
        If dgvBills.AllowUserToAddRows Then currentBills -= 1

        Dim currentFunds As Integer = dgvFunds.Rows.Count
        If dgvFunds.AllowUserToAddRows Then currentFunds -= 1

        Return currentBills + currentFunds
    End Function

    Private Sub UpdateLimitDisplay()
        lblRecordsAllowed.Font = New Font("Calibri", 12, FontStyle.Bold)
        ' 1. THE SHIELD: If we are Offline/Required, STOP HERE.
        ' This preserves the Gold/Red colors set by HandleGracePeriod.
        If lblTitle.Text.Contains("Offline") OrElse lblTitle.Text.Contains("Required") Then
            Return
        End If

        ' 2. Calculate current usage
        Dim currentTotal As Integer = dtBills.Rows.Count + dtFunds.Rows.Count
        Dim warningThreshold As Double = MaxRecordsAllowed * 0.8

        ' 3. Reset Defaults for "Live" Mode
        ' We only get here if Me.Text DOES NOT contain Offline/Required
        lblRecordsAllowed.FlatStyle = FlatStyle.Flat ' Back to normal look
        lblRecordsAllowed.BackColor = Color.Transparent

        ' 4. Handle Standard Licensing (Live Connection)
        If IsProLicense AndAlso My.Settings.LastKnownExpiry > #1/1/1900# Then
            ' --- PRO VERSION LOGIC (Online) ---
            lblRecordsAllowed.Font = FONT_ICONS
            lblRecordsAllowed.Text = ICON_UNLOCKED ' Unlocked Lock

            Dim daysLeft As Integer = (My.Settings.LastKnownExpiry.Date - DateTime.Today).Days
            If daysLeft <= 1 Then
                lblRecordsAllowed.BackColor = Color.Red
            End If
        Else
            ' --- FREE / VETERAN EDITION ---
            ' FIX: Force the font back to Calibri so numbers don't render as icons
            lblRecordsAllowed.Font = New Font("Calibri", 12, FontStyle.Bold)

            ' Set the limit based on Veteran (EasterEgg) status
            MaxRecordsAllowed = If(EasterEggActive, 100, 40)
            lblRecordsAllowed.Text = MaxRecordsAllowed.ToString()

            ' Warning for users approaching the limit
            If currentTotal >= warningThreshold AndAlso currentTotal > 0 Then
                lblRecordsAllowed.BackColor = Color.Red
            End If
        End If

        Debug.Print("Form Text: " & Me.Text)
        Debug.Print("Label Text: " & lblTitle.Text)
    End Sub

    Private Sub UpdateRecordUsageIndicator()
        Dim used = GetTotalRecordsUsed()
        Dim allowed = GetMaxRecordsAllowed()

        ' ----- Text -----
        Dim allowedText As String =
        If(allowed = Integer.MaxValue, "Unlimited", allowed.ToString())

        'lblRecordUsage.Text = $"{used} / {allowedText} Records Used"
        lblRecordsAllowed.Text = $"{allowedText}"
        lblRecordUsage.Text = $"{used}"

        ' Add literal markers to see which label is which
        lblRecordsAllowed.Text = "A: " & allowedText
        lblRecordUsage.Text = "U: " & used.ToString()

        utblAnalysis.UpdateUsage(used, allowed)

        ' Clear the labels first to ensure no old data is sticking around
        lblRecordsAllowed.Text = ""
        lblRecordUsage.Text = ""

        ' Force a very specific string format
        lblRecordsAllowed.Text = allowedText.Trim()
        lblRecordUsage.Text = used.ToString().Trim()

        Me.lblTitle.Text = "- Free Version (" & allowed & "-Records limit)"

        ' Log it to the Output Window (View -> Output)
        Debug.WriteLine("CRITICAL CHECK - Used: " & used & " | Allowed: " & allowed)
    End Sub

    Private Sub TableDataChanged(sender As Object, e As DataRowChangeEventArgs)
        ' This fires whenever a row is added, changed, or deleted
        UpdateRecordUsageIndicator()

        ' Since we're here, we might as well update totals too!
        If Not IsLoading Then CalcTotals()
    End Sub
#End Region

#Region "Main Form"

    Public Sub ApplyRoundedRegions()
        pnlDelete.Region = CreateRoundedRegion(pnlDelete.ClientRectangle, 15)
        pnlAdvance.Region = CreateRoundedRegion(pnlAdvance.ClientRectangle, 15)
        flyCalendar.Region = CreateRoundedRegion(flyCalendar.ClientRectangle, 15)
        pnlAbout.Region = CreateRoundedRegion(pnlAbout.ClientRectangle, 15)
        dgvBills.Region = CreateRoundedRegion(dgvBills.ClientRectangle, 10)
        dgvFunds.Region = CreateRoundedRegion(dgvFunds.ClientRectangle, 10)
    End Sub

    Private Async Sub CheckLicenseStatus()
        Dim isLicensed As Boolean = Await StoreLicensingHelper.Licensing.IsLicensedAsync()
        If Not isLicensed Then
            ' You could show a "Trial Mode" message here if you wanted
            Debug.WriteLine("App running in trial or unlicensed mode.")
        End If
    End Sub

    Private Sub frmDoBills_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' --- 1. SETTINGS & DATA ---
        'EasterEggActive = My.Settings.MilitaryPerk
        StoreLicensingHelper.Licensing.Initialize(Me.Handle)

        InitializeStartupState()

        'MsgBox(My.Settings.DataFilePath)

        ' Just apply the visuals immediately based on the variables already set
        If IsProLicense Then
            lblTitle.Text = "- Pro Version"
            lblRecordsAllowed.Text = ICON_UNLOCKED
        Else
            lblTitle.Text = "- Free Version (" & MaxRecordsAllowed & "-Records limit)"
            lblRecordsAllowed.Text = MaxRecordsAllowed.ToString()
        End If

        ' --- 2. WINDOW POSITION & EFFECTS ---
        ' Set position BEFORE applying rounded regions or Mica
        Me.Top = My.Settings.StartTop
        Me.Left = My.Settings.StartLeft
        Me.MonthCalendar.SetDate(My.Settings.StartDueDate)

        ' Inside Form_Load
        If My.Settings.StartDueDate <> DateTime.MinValue Then
            ' User had a filter active on last close, re-apply it
            ApplyDueDateFilter(My.Settings.StartDueDate)
        Else
            ' User had no filter, show everything
            tabBills.Text = "All Bills"
            CalcTotals()
        End If

        WindowEffects.Attach(Me)
        WindowEffects.EnableMica(Me)
        WindowEffects.EnableDragMove(Me, Me)

        ' --- 3. CUSTOM CONTROL LINKING ---
        tabBills.AssociatedGrid = dgvBills
        tabFunds.AssociatedGrid = dgvFunds

        ' Establish the Sync Group
        tabBills.AddToSyncGroup(btnCalendar, btnClear)
        btnCalendar.AddToSyncGroup(tabBills, btnClear)
        btnClear.AddToSyncGroup(tabBills, btnCalendar)

        ' --- 4. THE "STAY ON TOP" UI RULES ---
        ' Set the initial visible tab
        tabBills.SetState(True)
        tabFunds.SetState(False)

        ' Apply the rounding and force the Grids to the front
        ApplyRoundedRegions()
        dgvBills.BringToFront()
        dgvFunds.BringToFront()
        'Me.MonthCalendar.BringToFront()

        ' --- 6. VETERAN STATUS (Indiana Rule) ---
        lblMilitary.Text = If(My.Settings.MilitaryPerk, "", "")
        ToolTip.SetToolTip(lblMilitary, If(My.Settings.MilitaryPerk, "Thank you for your service.", "Veteran Owned & Operated - Indiana, USA"))

        ' Apply the Z-Order rules immediately
        tabBills.SetState(tabBills.IsActive)
        tabFunds.SetState(tabFunds.IsActive)
        dgvBills.BringToFront()
        dgvFunds.BringToFront()

        UpdateAboutMessages()

        ' THE BLACKOUT FIX: Finalize the rounding and grids visually
        Me.Update()
        CalcTotals() ' Ensure totals are calculated after loading data
    End Sub

    Private Sub frmDoBills_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        DataEngine.InitializeDataConnection()
        UpdateRecordUsageIndicator()
        Me.Update() ' Ensure the UI updates after the potentially slow data load
        CalcTotals() ' Recalculate totals after data is loaded
        AppState.IsLoading = False
    End Sub

    Private Sub UpdateAboutMessages()
        Dim myAppVersionInfo As String = My.Application.Info.Version.ToString()

        ' 1. THE EGG MESSAGE (The Tooltip for your app icon)
        Dim EggMessage As String = "DoBills is free for up to 40 records." & vbCrLf & vbCrLf &
         "Your purchase of the Pro version helps support me. If you're" & vbCrLf &
         "a student, veteran, or first responder in a tough spot, look " & vbCrLf &
         "for the Easter egg — there's a way to increase your limit, " & vbCrLf &
         "but please be honest."

        ' 2. THE MAIN ABOUT MESSAGE (For the lblAbout)
        ' We customize the "Features" list based on their license
        Dim LicenseType As String = If(IsProLicense, "Pro Version", "Free Edition")

        Dim AboutMessage As String = "DoBills (v " & myAppVersionInfo & ") - " & LicenseType & vbCrLf &
        "Developed by a veteran who just wanted a better way to manage bill payment." & vbCrLf & vbCrLf &
        "Features:" & vbCrLf &
        "- Simple, intuitive interface" & vbCrLf &
        "- XML data storage for easy backup and editing" & vbCrLf &
        "- Customizable record and due date filtering" & vbCrLf &
        "- Visual indicators for totals and deficits" & vbCrLf

        ' Add the specific limit info to the bottom of the about message
        If IsProLicense Then
            AboutMessage &= "- Unlimited records (Pro License Active)" & vbCrLf
        Else
            AboutMessage &= $"- Standard {MaxRecordsAllowed} record limit" & vbCrLf
        End If

        AboutMessage &= vbCrLf & "Thank you for using DoBills! If you have any feedback or suggestions, please reach out."

        ' 3. APPLY TO THE UI
        Me.tipAbout.SetToolTip(Me.picIcon, EggMessage)
        lblAbout.Text = AboutMessage
    End Sub

    Public Sub SaveData()
        If IsLoading Then Exit Sub

        Try
            Me.Validate()
            ' 1. FORCE DATA COMMITMENT
            ' Using the dgv.EndEdit is good, but we need to ensure 
            ' the underlying row state is committed.
            dgvBills.EndEdit()
            dgvFunds.EndEdit()

            ' If you have BindingSources, use them here. 
            ' If not, we skip the BindingContext to avoid the "null dataSource" error.
            ' Instead, we let the rowView.EndEdit from your Case 400 do the heavy lifting.

            ' 2. APPLY UI "BLACKOUT FIX"
            Me.ActiveControl = Nothing
            Me.Update()

            ' 3. THE ENGINE CALL
            DataEngine.SaveDataToDisk()

            ' 4. REFRESH TOTALS
            CalcTotals()

        Catch ex As Exception
            ' This is where your "dataSource" error was being caught
            Debug.WriteLine("Save Error Trace: " & ex.StackTrace)
            MessageBox.Show("An error occurred while saving: " & ex.Message)
        End Try
    End Sub

    Private Sub frmDoBills_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        My.Settings.StartTop = Me.Top
        My.Settings.StartLeft = Me.Left
    End Sub

    Public a As Integer
    Public b As Integer
    Public newPoint As New System.Drawing.Point()

    Private Sub pnlTitlebar_MouseDown(sender As Object, e As MouseEventArgs) _
        Handles pnlTitlebar.MouseDown, lblTitle.MouseDown, lblDoBills.MouseDown

        a = MousePosition.X - Me.Location.X
        b = MousePosition.Y - Me.Location.Y
    End Sub

    Private Sub pnlTitlebar_MouseMove(sender As Object, e As MouseEventArgs) _
        Handles pnlTitlebar.MouseMove, lblTitle.MouseMove, lblDoBills.MouseMove

        If e.Button = MouseButtons.Left Then
            newPoint = MousePosition
            newPoint.X = newPoint.X - a
            newPoint.Y = newPoint.Y - b
            Me.Location = newPoint
        End If
    End Sub
#End Region

#Region "Tabs"

    Private Sub TabButton_Click(sender As Object, e As EventArgs) _
    Handles tabBills.Click, tabFunds.Click, btnCalendar.Click, btnClear.Click
        If IsLoading Then Exit Sub
        Select Case True

        '-----------------------------------------
        ' 1. MAIN TABS
        '-----------------------------------------
            Case sender Is tabBills
                CurrentGrid = "Bills"

                dgvBills.Visible = True
                dgvFunds.Visible = False
                dgvBills.BringToFront()

                btnCalendar.Enabled = True
                btnClear.Enabled = True

                flyCalendar.Visible = False

            Case sender Is tabFunds
                CurrentGrid = "Funds"

                dgvBills.Visible = False
                dgvFunds.Visible = True
                dgvFunds.BringToFront()

                btnCalendar.Enabled = False
                btnClear.Enabled = False

                flyCalendar.Visible = False

        '-----------------------------------------
        ' 2. TOOL BUTTONS (Calendar, Clear)
        '-----------------------------------------
            Case sender Is btnCalendar
                flyCalendar.Visible = Not flyCalendar.Visible

                If flyCalendar.Visible Then
                    flyCalendar.BringToFront()

                    ' 1. Check if the string actually has content
                    If Not String.IsNullOrWhiteSpace(Me.DueDateSelected) Then
                        Dim tempDate As DateTime

                        ' 2. Try to parse it safely without crashing
                        If DateTime.TryParse(Me.DueDateSelected, tempDate) Then
                            ' 3. Only set the date if it's a "real" modern date (after 1900)
                            If tempDate.Year > 1900 Then
                                Me.MonthCalendar.SetDate(tempDate)
                            Else
                                Me.MonthCalendar.SetDate(DateTime.Today)
                            End If
                        Else
                            ' If it's a garbled string, default to Today
                            Me.MonthCalendar.SetDate(DateTime.Today)
                        End If
                    Else
                        ' If it's empty, default to Today
                        Me.MonthCalendar.SetDate(DateTime.Today)
                    End If
                End If

            Case sender Is btnClear
                Dim view = GetBillsView()
                Dim isCurrentlyFiltered As Boolean = Not String.IsNullOrEmpty(view.RowFilter)

                If isCurrentlyFiltered Then
                    ' --- TURN FILTER OFF ---
                    view.RowFilter = ""
                    tabBills.Text = "All Bills"

                    ' Clear the setting so it doesn't re-apply on next run
                    My.Settings.StartDueDate = DateTime.MinValue
                    My.Settings.Save()

                    Me.Update()
                    CalcTotals()
                Else
                    ' --- TURN FILTER ON ---
                    ' Use Today as a default if no date is stored, 
                    ' otherwise use the last date they actually selected.
                    Dim targetDate As DateTime = If(My.Settings.StartDueDate = DateTime.MinValue,
                                        DateTime.Today,
                                        My.Settings.StartDueDate)
                    ApplyDueDateFilter(targetDate)
                End If
        End Select
    End Sub

    ' Helper to find the view regardless of the binding method
    Private Function GetBillsView() As DataView
        If TypeOf dgvBills.DataSource Is BindingSource Then
            Return DirectCast(DirectCast(dgvBills.DataSource, BindingSource).List, DataView)
        Else
            Return TryCast(dgvBills.DataSource, DataView)
        End If
    End Function

#End Region

#Region "Buttons"
    Public Sub btnClick(sender As Object, e As EventArgs) Handles btnAdvance.Click,
        btnSave.Click,
        btnDelete.Click,
        btnMinimize.Click,
        btnClose.Click,
        btnCommit.Click,
        btnDelYes.Click,
        btnDelNo.Click,
        btnMilitaryYes.Click,
        btnMilitaryNo.Click,
        lblMilitary.Click,
        lblRecordsAllowed.Click,
        btnUpgradYes.Click,
        btnUpgradeNo.Click,
        btnChangeDB.Click,
        btnFreeby.Click,
        lblUnlock.Click

        If IsLoading Then Exit Sub
        Select Case sender.Tag
            Case 300 'Advance
                If pnlAdvance.Visible = False Then
                    ' 1. Determine which grid we are looking at
                    Dim activeGrid As DataGridView = If(CurrentGrid = "Bills", dgvBills, dgvFunds)

                    If activeGrid.CurrentRow IsNot Nothing Then
                        ' 2. Use NAMED cell access instead of indexes
                        ' This prevents bugs if you ever reorder columns in FormatFinancialGrid
                        Dim activeDateValue As Object = activeGrid.CurrentRow.Cells("EntryDate").Value
                        Dim activeDesc As String = activeGrid.CurrentRow.Cells("Description").Value.ToString()

                        ' Format the date nicely for the label
                        Dim displayDate As String = "N/A"
                        If TypeOf activeDateValue Is DateTime Then
                            displayDate = DirectCast(activeDateValue, DateTime).ToShortDateString()
                        End If

                        ' 3. Update the Label
                        If CurrentGrid = "Bills" Then
                            lblAdvance.Text = $"Advance {activeDesc} due on {displayDate}?"
                        Else
                            lblAdvance.Text = $"Advance {activeDesc} received on {displayDate}?"
                        End If

                        ' 4. Show the panel (UI Rule: Keep active controls on top)
                        pnlAdvance.Visible = True
                        pnlAdvance.BringToFront()

                        ' 5. SAVE CHANGES 
                        Try
                            ' This pushes any pending edits from the grid into the DataTable and saves to XML
                            SaveData()
                        Catch ex As Exception
                            Debug.WriteLine("Advance Save Error: " & ex.Message)
                        End Try
                    End If
                Else
                    ' Hide the panel if it was already visible
                    pnlAdvance.Visible = False
                    pnlAdvance.SendToBack()
                End If
            Case 302 'Save
                dgvBills.EndEdit()
                dgvFunds.EndEdit()
                SaveData()
            Case 301 'Delete
                If pnlDelete.Visible = False Then
                    Dim msgMessage As String = ""

                    ' 1. Identify the row's data
                    Dim activeGrid As DataGridView = If(CurrentGrid = "Bills", dgvBills, dgvFunds)

                    ' Guard against clicking delete on an empty row or the "New Row" line
                    If activeGrid.CurrentRow IsNot Nothing AndAlso Not activeGrid.CurrentRow.IsNewRow Then

                        ' NEW ENGINE CAST: DataBoundItem is now a DataRowView
                        Dim rowView = DirectCast(activeGrid.CurrentRow.DataBoundItem, DataRowView)

                        ' 2. Generate the message using the DataRowView fields
                        ' We use the column names we defined in InitializeStartupState
                        Dim desc As String = rowView("Description").ToString()
                        Dim amt As Decimal = CDec(rowView("Amount"))
                        Dim entryDate As DateTime = CDate(rowView("EntryDate"))

                        If CurrentGrid = "Bills" Then
                            msgMessage = "Are you sure you want to delete this bill?" & Environment.NewLine & Environment.NewLine &
                         "To: " & Chr(9) & desc & Environment.NewLine &
                         "Amount: " & Chr(9) & Format(amt, "Currency") & Environment.NewLine &
                         "Due: " & Chr(9) & entryDate.ToShortDateString()
                        Else
                            msgMessage = "Are you sure you want to delete this deposit?" & Environment.NewLine & Environment.NewLine &
                         "From: " & Chr(9) & desc & Environment.NewLine &
                         "Amount: " & Chr(9) & Format(amt, "Currency") & Environment.NewLine &
                         "Received: " & Chr(9) & entryDate.ToShortDateString()
                        End If

                        lblDeleteMsg.Text = msgMessage
                        pnlDelete.Visible = True
                        pnlDelete.BringToFront()
                    End If
                Else
                    pnlDelete.Visible = False
                    pnlDelete.SendToBack()
                End If

            'Case 400 ' Commit advance
            '    Dim activeGrid As DataGridView = If(Me.CurrentGrid = "Bills", dgvBills, dgvFunds)

            '    ' Ensure we have a row and it's not the "New Record" blank row
            '    If activeGrid.CurrentRow IsNot Nothing AndAlso Not activeGrid.CurrentRow.IsNewRow Then
            '        Dim row = activeGrid.CurrentRow

            '        Try
            '            ' 1. Pull the RowView (The "End Game" way to access the underlying data)
            '            Dim rowView = DirectCast(row.DataBoundItem, DataRowView)

            '            ' 2. Use our named column "EntryDate"
            '            Dim oldDate As Date = CDate(rowView("EntryDate"))

            '            ' 3. Determine the interval
            '            Dim interval As DateInterval = DateInterval.Month
            '            If radDays.Checked Then interval = DateInterval.Day
            '            If radYears.Checked Then interval = DateInterval.Year

            '            ' 4. Calculate the new date
            '            Dim amountToAdd As Integer = CInt(Val(txtAdvance.Text))
            '            Dim newDate As Date = DateAdd(interval, amountToAdd, oldDate)

            '            ' 5. Update the DataRow directly
            '            ' This instantly triggers the Grid to update and Re-Sort!
            '            rowView("EntryDate") = newDate
            '            rowView("X") = False ' Reset the checkbox to unchecked (Boolean)

            '            ' 6. Save and Cleanup
            '            ' No need to re-initialize the whole app anymore!
            '            SaveData()

            '            pnlAdvance.Visible = False
            '            pnlAdvance.SendToBack()
            '            Me.lblTitle.Text = "- Record Advanced"

            '        Catch ex As Exception
            '            MsgBox("Error advancing record: " & ex.Message)
            '        End Try
            '    End If

            Case 400 ' Commit advance
                Dim activeGrid As DataGridView = If(Me.CurrentGrid = "Bills", dgvBills, dgvFunds)

                If activeGrid.CurrentRow IsNot Nothing AndAlso Not activeGrid.CurrentRow.IsNewRow Then
                    ' Capture the RowView
                    Dim rowView = DirectCast(activeGrid.CurrentRow.DataBoundItem, DataRowView)

                    Try
                        ' 1. Calculate
                        Dim oldDate As Date = CDate(rowView("EntryDate"))
                        Dim interval As DateInterval = If(radDays.Checked, DateInterval.Day, If(radYears.Checked, DateInterval.Year, DateInterval.Month))
                        Dim amountToAdd As Integer = CInt(Val(txtAdvance.Text))
                        Dim newDate As Date = DateAdd(interval, amountToAdd, oldDate)

                        ' 2. Commit to the DataTable BEFORE the UI hides it
                        rowView.BeginEdit()
                        rowView("EntryDate") = newDate
                        rowView("X") = False
                        rowView.EndEdit()

                        'rowView.Row.AcceptChanges()

                        SaveData()

                        ' 3. EXPLICIT DISK WRITE
                        ' Do not rely on SaveData() yet; call the engine directly 
                        ' to ensure the table state is captured while the row is still fresh.
                        DataEngine.SaveDataToDisk()

                        ' 4. UI Cleanup
                        pnlAdvance.Visible = False
                        pnlAdvance.SendToBack()
                        Me.lblTitle.Text = "- Record Advanced"

                        ' 5. Trigger updates
                        CalcTotals()
                        Me.Update() ' Blackout Fix

                    Catch ex As Exception
                        MsgBox("Commit Error: " & ex.Message)
                    End Try
                End If

            Case 500 ' Confirm delete
                ' 1. Identify the active grid
                Dim activeGrid As DataGridView = If(CurrentGrid = "Bills", dgvBills, dgvFunds)

                ' 2. Perform the removal
                If activeGrid.CurrentRow IsNot Nothing AndAlso Not activeGrid.CurrentRow.IsNewRow Then
                    ' This line is the "Trigger." It causes RowDeleted to fire.
                    activeGrid.Rows.Remove(activeGrid.CurrentRow)
                End If

                ' 3. UI Cleanup
                pnlDelete.Visible = False
                pnlDelete.SendToBack()

                ' 4. Persistence
                ' SaveData writes the current state of dtBills/dtFunds to the XML file.
                SaveData()

                ' Note: We REMOVED CalcTotals from here because UpdateCountAfterChange 
                ' (the Handler) will run it for us the millisecond the row is removed.

            Case 501 ' Cancel delete
                pnlDelete.Visible = False
                pnlDelete.SendToBack()

            Case 600 'lblMilitary
                Me.pnlMilitary.Visible = True
                Me.pnlMilitary.BringToFront()
            Case 601 'btnMilitaryYes
                Me.lblMilitary.Text = ""
                Me.ToolTip.SetToolTip(lblMilitary, "Thank you for your service.")
                Me.pnlMilitary.Visible = False
                Me.pnlMilitary.SendToBack()
                My.Settings.MilitaryPerk = True
                My.Settings.Save()
                MaxRecordsAllowed = 100
                UpdateRecordUsageIndicator()
            Case 602 'btnMilitaryNo
                Me.lblMilitary.Text = ""
                Me.ToolTip.SetToolTip(lblMilitary, "Veteran Owned & Operated - Indiana, USA")
                Me.pnlMilitary.Visible = False
                Me.pnlMilitary.SendToBack()
                My.Settings.MilitaryPerk = False
                My.Settings.Save()
                MaxRecordsAllowed = 40
                UpdateRecordUsageIndicator()

            Case 700 'Upgrade
                ' If LicenseManager.CurrentTier = LicenseTier.PaidTier Then Exit Sub
                pnlUpgrade.Visible = True
                pnlUpgrade.BringToFront()
            Case 701
                '  Await LicenseManager.PurchaseSubscriptionAsync()
                pnlUpgrade.Visible = False
                pnlUpgrade.SendToBack()
            Case 702
                pnlUpgrade.Visible = False
                pnlUpgrade.SendToBack()
            Case 703 'Freeby
                pnlAbout.Visible = False
            Case 777 ' Unlock
                ' 1. Ask for a code (or leave blank for the Honesty Egg)
                Dim input = InputBox("Enter a Promo Code or click 'Cancel' for the Honesty Check:", "Rev3D Access")

                ' 2. Check for your Secret "Friends & Family" Code
                If input.ToUpper() = "VETERAN-GIFT" Then
                    IsProLicense = True
                    MaxRecordsAllowed = 9999
                    My.Settings.IsUnlockedByCode = True ' Save this so it stays Pro next time they open it
                    My.Settings.Save()
                    MessageBox.Show("Pro Version Unlocked. Welcome to the Rev3D Family!", "Success")
                    Return
                End If

                ' 3. If they didn't enter the secret code, fall back to the Honesty Egg
                If Not IsProLicense Then
                    Dim result = MessageBox.Show("Are you a student or veteran in need of a limit increase?",
                                   "Honesty Check", MessageBoxButtons.YesNo)

                    If result = DialogResult.Yes Then
                        EasterEggActive = True
                        MaxRecordsAllowed = 100
                        MessageBox.Show("Limit increased to 100 records.", "Honesty Policy")
                    End If
                End If

            Case 997 'Set db
                mnuSettings.Show(btnChangeDB, New Point(0, btnChangeDB.Height))
            Case 998  'Minimize
                Me.WindowState = FormWindowState.Minimized
            Case 999 'Close  
                Me.Close()
        End Select
    End Sub

    Public Sub btnEnter(sender As Object, e As EventArgs) Handles btnAdvance.MouseEnter,
        btnSave.MouseEnter,
        btnDelete.MouseEnter,
        btnSave.MouseEnter,
        btnDelete.MouseEnter,
        btnAdvance.MouseEnter,
        btnCommit.MouseEnter

        Select Case sender.Tag
            Case 300 'Advance
                sender.ForeColor = Color.LawnGreen
            Case 302 'Save
                sender.ForeColor = Color.DeepSkyBlue
            Case 301 'Delete
                sender.ForeColor = Color.Red
            Case 400
                'Commit advance
                sender.ForeColor = Color.LimeGreen
            Case 600 'Military 
                sender.ForeColor = Color.LimeGreen
            Case 700 'Upgrade
                sender.BackColor = Color.LimeGreen
        End Select
    End Sub

    Public Sub btnLeave(sender As Object, e As EventArgs) Handles btnAdvance.MouseLeave,
        btnSave.MouseLeave,
        btnDelete.MouseLeave,
        btnSave.MouseLeave,
        btnDelete.MouseLeave,
        btnCommit.MouseLeave

        Select Case sender.tag
            Case 300, 301, 302, 400
                sender.ForeColor = Color.White
            Case 600
                sender.ForeColor = Color.Black
        End Select
    End Sub

#End Region

#Region "Advance/Calendar"

    Private Sub MonthCalendar_DateSelected(sender As Object, e As DateRangeEventArgs) Handles MonthCalendar.DateSelected
        ApplyDueDateFilter(e.Start)
        flyCalendar.Visible = False
    End Sub

    Private Sub ApplyDueDateFilter(targetDate As DateTime)
        Dim deadline As String = targetDate.ToString("yyyy-MM-dd") & " 23:59:59"
        Dim filterString As String = String.Format("[EntryDate] <= #{0}#", deadline)
        Dim view = GetBillsView()

        If view IsNot Nothing Then
            view.RowFilter = filterString
            tabBills.Text = "Due: " & targetDate.ToShortDateString()

            ' Record this as the active filter date
            My.Settings.StartDueDate = targetDate
            My.Settings.Save()

            Me.Update()
            CalcTotals()
        End If
    End Sub

    Private Sub radDays_Click(sender As Object, e As EventArgs)
        If Me.radMonths.Checked = True Then
            Me.txtAdvance.Text = 1
        ElseIf Me.radDays.Checked = True Then
            Me.txtAdvance.Text = 28
        ElseIf Me.radYears.Checked = True Then
            Me.txtAdvance.Text = 1
        End If
    End Sub
#End Region

#Region "DataGridView Events"

    Private Sub SetupGrid(dgv As DataGridView, source As Object)
        dgv.DataSource = Nothing
        dgv.AutoGenerateColumns = False ' Let the Class define the columns
        dgv.DataSource = source

        ' Formatting the "Smart" Columns
        If dgv.Columns.Contains("ID") Then dgv.Columns("ID").Visible = False

        ' Force the column name to match the Property name if AutoGenerate is True
        If dgv.Columns.Contains("EntryDate") Then
            With dgv.Columns("EntryDate")
                .HeaderText = "Date" ' This changes the label the user sees
                .DefaultCellStyle.Format = "M/d/yy" ' This changes the format
                .Width = 77
            End With
        End If

        If dgv.Columns.Contains("Amount") Then
            With dgv.Columns("Amount")
                .DefaultCellStyle.Format = "c" ' Currency
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                .Width = 82
            End With
        End If

        dgv.BringToFront() ' Your UI layering rule
    End Sub

    Private Sub FormatFinancialGrid(dgv As DataGridView)
        dgv.AutoGenerateColumns = False
        dgv.Columns.Clear()

        ' 0. Hidden ID
        dgv.Columns.Add(New DataGridViewTextBoxColumn With {
        .DataPropertyName = "Id",
        .Name = "Id",
        .Visible = False
    })

        ' 1. Date (Centered)
        Dim colDate As New DataGridViewTextBoxColumn With {
        .DataPropertyName = "EntryDate",
        .Name = "EntryDate", ' Changed from colDate to match DataPropertyName
        .HeaderText = "Date",
        .Width = 77,
        .ValueType = GetType(DateTime)
    }
        colDate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns.Add(colDate)

        ' 2. Description
        dgv.Columns.Add(New DataGridViewTextBoxColumn With {
        .DataPropertyName = "Description",
        .Name = "Description",
        .HeaderText = "Description",
        .Width = 150
    })

        ' 3. Amount (Right Aligned + Currency)
        Dim colAmount As New DataGridViewTextBoxColumn With {
        .DataPropertyName = "Amount",
        .Name = "Amount",
        .HeaderText = "Amount",
        .Width = 82,
        .ValueType = GetType(Decimal)
    }
        colAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colAmount.DefaultCellStyle.Format = "c"
        dgv.Columns.Add(colAmount)

        ' 4. Note
        dgv.Columns.Add(New DataGridViewTextBoxColumn With {
        .DataPropertyName = "Note",
        .Name = "Note",
        .HeaderText = "Note",
        .Width = 156
    })

        ' 5. X (Checkbox) 
        ' Since dtBills defines "X" as Boolean, we don't need TrueValue="1" anymore!
        Dim colX As New DataGridViewCheckBoxColumn With {
        .DataPropertyName = "X",
        .Name = "X",
        .HeaderText = "X",
        .Width = 24,
        .ThreeState = False
    }
        colX.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns.Add(colX)

        ' Final UI Settings
        dgv.BringToFront()
        dgv.ReadOnly = False
        dgv.AllowUserToAddRows = True
        dgv.EditMode = DataGridViewEditMode.EditOnEnter

        ' CRITICAL: Enable Automatic Sorting for ALL columns
        For Each col As DataGridViewColumn In dgv.Columns
            col.SortMode = DataGridViewColumnSortMode.Automatic
        Next
    End Sub

    Public Sub RefreshGrids()
        If IsLoading Then Exit Sub

        ' 1. Set the sort order on the View
        ' ASC = Oldest to Newest, DESC = Newest to Oldest
        dtBills.DefaultView.Sort = "EntryDate ASC"
        dtFunds.DefaultView.Sort = "EntryDate DESC"

        ' 2. Bind the Grids to the Views
        dgvBills.DataSource = dtBills.DefaultView
        dgvFunds.DataSource = dtFunds.DefaultView

        ' 3. Apply your existing formatting
        FormatFinancialGrid(dgvBills)
        FormatFinancialGrid(dgvFunds)

        ' 4. The Blackout Fix
        Me.Update()
    End Sub

    Private Sub dgvBills_SelectionChanged(sender As Object, e As EventArgs) Handles dgvBills.SelectionChanged, dgvFunds.SelectionChanged
        If isInitializing Then Exit Sub
    End Sub

    Private Sub dgv_DefaultValuesNeeded(sender As Object, e As DataGridViewRowEventArgs) _
    Handles dgvBills.DefaultValuesNeeded, dgvFunds.DefaultValuesNeeded

        ' 1. Use the actual Date object, not a string
        ' This ensures the sorting engine knows it's a date from the very start
        e.Row.Cells("EntryDate").Value = DateTime.Today

        ' 2. Use a Decimal for the amount
        e.Row.Cells("Amount").Value = 0.00D ' The 'D' suffix forces it to be a Decimal

        ' 3. Default the Checkbox to False (Unchecked)
        e.Row.Cells("X").Value = False
    End Sub

    Private Sub dgvFunds_RowValidated(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFunds.RowValidated
        ' Check if the row actually has data and isn't just the empty 'new' row
        If dgvBills.IsCurrentRowDirty Then
            ' Logic to save to your list or database
            dgvBills.EndEdit()
            dgvFunds.EndEdit()
            SaveData()
            'SaveNewBill(dgvBills.Rows(e.RowIndex))

            ' Apply your UI fix to ensure the grid repaints correctly over the buttons
            Me.Update()
        End If
    End Sub

    Private Sub dgvBills_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles dgvBills.DataBindingComplete, dgvFunds.DataBindingComplete
        ' This event fires AFTER the grid is bound. 
        ' It's the best place to force column visibility.

        If sender.Columns.Contains("Id") Then
            sender.Columns("Id").Visible = False
        End If

        ' Force the "New Row" capability here
        sender.AllowUserToAddRows = True
        sender.ReadOnly = False
    End Sub

    Private Sub UpdateCountAfterChange(sender As Object, e As DataRowChangeEventArgs)
        ' This is called AFTER a row is removed.
        ' It's a great spot to refresh your lblRemainder or Status totals.
        CalcTotals()

        Debug.WriteLine("Record removed. New Total: " & (dtBills.Rows.Count + dtFunds.Rows.Count))
    End Sub
#End Region

#Region "Menu"
    Private Sub mnuSettings_Layout(sender As Object, e As LayoutEventArgs) _
    Handles mnuSettings.Layout

        Dim minWidth As Integer = 10 ' your desired width
        If mnuSettings.Width < minWidth Then
            mnuSettings.Width = minWidth
        End If
    End Sub

    Private Sub mnuDataLocation_Click(sender As Object, e As EventArgs) Handles mnuDataLocation.Click,
        mnuBackupLoction.Click,
        mnuRunBackup.Click

        Select Case sender.tag
            Case 1001
                InitializeDataConnection(forcePrompt:=True)
            Case 1002
                SetBackupLocation()
            Case 1003
                BackupData()
        End Select
    End Sub

#End Region

    Private Sub picIcon_Click(sender As Object, e As EventArgs) Handles picIcon.Click
        pnlAbout.Visible = True
        pnlAbout.BringToFront()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        ' 1. Prime the "Brain" (The Settings)
        My.Settings.LastKnownExpiry = DateTime.Today.AddDays(30) ' User WAS pro
        My.Settings.LastSyncDate = DateTime.Today.AddDays(-6)    ' Haven't seen internet in 6 days
        My.Settings.Save()

        ' 2. Trigger the logic
        HandleGracePeriod()

        ' 3. Force the Paint
        lblRecordsAllowed.FlatStyle = FlatStyle.Standard ' Force it to allow colors
        lblRecordsAllowed.Invalidate()
        Me.Refresh()
    End Sub

    'Private Sub Button1_Click(sender As Object, e As EventArgs)
    '    ' Add this temporarily to force a reset on next launch
    '    My.Settings.DataFilePath = ""
    '    My.Settings.Save()
    'End Sub
End Class
