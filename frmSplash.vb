Imports StoreLicensingHelper

Public Class frmSplash
    ' Inside frmSplash.vb
    Private Async Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Call the actual logic
        Await ValidateLicenseTask()
    End Sub

    Private Async Function ValidateLicenseTask() As Task
        Try
            ' 1. Talk to the Store
            Licensing.Initialize(Me.Handle)

            Dim isLicensed As Boolean = Await Licensing.IsLicensedAsync()
            Dim isTrial As Boolean = Await Licensing.IsTrialAsync()

            ' 2. Update the "Brain" (AppState)
            AppState.EasterEggActive = My.Settings.MilitaryPerk

            If isLicensed AndAlso Not isTrial Then
                AppState.IsProLicense = True
                AppState.MaxRecordsAllowed = 9999
            Else
                AppState.IsProLicense = False
                ' 100 for Veterans/Easter Egg, 40 for Free
                AppState.MaxRecordsAllowed = If(AppState.EasterEggActive, 100, 40)
            End If

        Catch ex As Exception
            ' Fallback if internet is down
            AppState.IsProLicense = False
            AppState.MaxRecordsAllowed = 40
        End Try

    End Function

    ' Inside frmSplash
    Private Async Sub frmSplash_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        ' Pass the Splash Screen's handle to the licensing module
        Await AppState.ValidateLicenseTask(Me.Handle)

        ' Once this returns, the Splash screen can close and open MainForm
        Me.Close()
    End Sub
End Class