Imports StoreLicensingHelper

Public Module AppState
    ' The Brain: These hold the status for the whole app
    Public IsMilitaryLicense As Boolean = False
    Public IsProLicense As Boolean = False
    Public EasterEggActive As Boolean = False
    Public MaxRecordsAllowed As Integer = 40
    Public IsLoading As Boolean = True
    Public LicensingStatusMessage As String = "Checking License..."

    ' This is the function we will call from the Splash/Startup
    Public Async Function CheckLicensingData(windowHandle As IntPtr) As Task
        Try
            ' This is your actual "Licensing Code"
            Licensing.Initialize(windowHandle)
            Dim isLicensed As Boolean = Await Licensing.IsLicensedAsync()
            Dim isTrial As Boolean = Await Licensing.IsTrialAsync()

            If isLicensed AndAlso Not isTrial Then
                IsProLicense = True
                MaxRecordsAllowed = 9999
            Else
                ' Use your existing setting for the Veteran/EasterEgg perk
                EasterEggActive = My.Settings.MilitaryPerk
                MaxRecordsAllowed = If(EasterEggActive, 100, 40)
            End If
        Catch ex As Exception
            ' If it fails, default to safe "Free" mode
            IsProLicense = False
            MaxRecordsAllowed = 40
        End Try
    End Function

    Public Sub EnforceRecordLimit(sender As Object, e As DataTableNewRowEventArgs)
        ' If we are currently loading the XML file, don't block anything.
        ' This variable should be Public in this module so LoadData() can flip it.
        If IsLoading Then Return

        ' Check the combined count of both tables
        ' Since dtBills/dtFunds are now Public in this module, we can see them here.
        Dim currentTotal As Integer = dtBills.Rows.Count + dtFunds.Rows.Count

        If Not IsProLicense AndAlso currentTotal >= MaxRecordsAllowed Then
            ' Reject the new row
            Throw New Exception($"Record limit reached. The Free Edition is limited to {MaxRecordsAllowed} records. " & vbCrLf & vbCrLf &
                                "Please remove old records or upgrade to the Pro Version.")
        End If
    End Sub

    Public Async Function ValidateLicenseTask(windowHandle As IntPtr) As Task
        Try
            ' 1. Initialize the C# Licensing module
            Licensing.Initialize(windowHandle)

            ' 2. Hit the Microsoft Store (The slow part)
            Dim isLicensed As Boolean = Await Licensing.IsLicensedAsync()
            Dim isTrial As Boolean = Await Licensing.IsTrialAsync()

            ' 3. Set our Global Variables
            IsProLicense = (isLicensed AndAlso Not isTrial)

            If IsProLicense Then
                MaxRecordsAllowed = 99999 ' Or whatever your Pro limit is
                LicensingStatusMessage = "- Pro Version"
            Else
                ' HandleGracePeriod logic simplified for the variable
                MaxRecordsAllowed = 40
                LicensingStatusMessage = "- Free Version"
            End If

        Catch ex As Exception
            ' Default to Free/Grace on error
            IsProLicense = False
            LicensingStatusMessage = "- Free Version (Offline)"
        End Try
    End Function

End Module