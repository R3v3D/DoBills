Namespace My
    ' The following events are available for MyApplication:
    ' Startup: Raised when the application starts, before the startup form is created.
    ' Shutdown: Raised after all application forms are closed.  This event is not raised if the application terminates abnormally.
    ' UnhandledException: Raised if the application encounters an unhandled exception.
    ' StartupNextInstance: Raised when launching a single-instance application and the application is already active. 
    ' NetworkAvailabilityChanged: Raised when the network connection is connected or disconnected.
    Partial Friend Class MyApplication
        Private Async Sub MyApplication_Startup(sender As Object, e As ApplicationServices.StartupEventArgs) Handles Me.Startup
            ' 1. This runs while the Splash Screen is visible
            ' 2. We pass IntPtr.Zero or the Splash handle to initialize
            Await CheckLicensingData(IntPtr.Zero)

            ' Once this Await finishes, the Main Form finally starts loading.
        End Sub
    End Class
End Namespace
