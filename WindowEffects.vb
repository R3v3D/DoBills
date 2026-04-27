Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Public Module WindowEffects

        Private ShadowsTable As New Dictionary(Of Form, ShadowForm)()

#Region "Win32 API Imports"

        <DllImport("user32.dll")>
        Private Function SetWindowPos(hWnd As IntPtr, hWndInsertAfter As IntPtr,
                                      X As Integer, Y As Integer,
                                      cx As Integer, cy As Integer,
                                      uFlags As UInteger) As Boolean
        End Function

        Private ReadOnly HWND_BOTTOM As New IntPtr(1)
        Private Const SWP_NOSIZE As UInteger = &H1
        Private Const SWP_NOMOVE As UInteger = &H2
        Private Const SWP_NOACTIVATE As UInteger = &H10
        Private Const SWP_SHOWWINDOW As UInteger = &H40

        <DllImport("dwmapi.dll")>
        Private Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer,
                                               ByRef attrValue As Integer,
                                               attrSize As Integer) As Integer
        End Function

        Private Const DWMWA_WINDOW_CORNER_PREFERENCE As Integer = 33
        Private Const DWMWCP_ROUND As Integer = 2
        Private Const DWMWA_SYSTEMBACKDROP_TYPE As Integer = 38
        Private Const DWMWA_MICA_EFFECT As Integer = 1029
        Private Const DWMSBT_MAINWINDOW As Integer = 2

        <DllImport("user32.dll")>
        Private Function SendMessage(hWnd As IntPtr, msg As Integer,
                                     wParam As Integer, lParam As Integer) As Integer
        End Function

        <DllImport("user32.dll")>
        Private Function ReleaseCapture() As Boolean
        End Function

        Private Const WM_NCLBUTTONDOWN As Integer = &HA1
        Private Const HTCAPTION As Integer = 2

        <DllImport("gdi32.dll", EntryPoint:="CreateRoundRectRgn")>
        Private Function CreateRoundRectRgn(nLeftRect As Integer,
                                            nTopRect As Integer,
                                            nRightRect As Integer,
                                            nBottomRect As Integer,
                                            nWidthEllipse As Integer,
                                            nHeightEllipse As Integer) As IntPtr
        End Function

#End Region

        Public Sub DrawPanelShadow(g As Graphics, rect As Rectangle,
                                   shadowSize As Integer, opacity As Integer)

            Using path As New GraphicsPath()
                path.AddRectangle(New Rectangle(
                    rect.X - shadowSize, rect.Y - shadowSize,
                    rect.Width + (shadowSize * 2),
                    rect.Height + (shadowSize * 2)
                ))

                Using brush As New PathGradientBrush(path)
                    brush.CenterColor = Color.FromArgb(opacity, 0, 0, 0)
                    brush.SurroundColors = {Color.Transparent}
                    brush.FocusScales = New PointF(0.7F, 0.7F)

                    g.FillPath(brush, path)
                End Using
            End Using
        End Sub

        Public Sub RoundControl(control As Control, radius As Integer)
            control.Region = Region.FromHrgn(
                CreateRoundRectRgn(0, 0, control.Width, control.Height, radius, radius)
            )
        End Sub

        Public Sub Attach(form As Form)
            AddHandler form.Shown, AddressOf Form_Shown
            AddHandler form.Activated, AddressOf Form_Activated
            AddHandler form.Move, AddressOf Form_Move
            AddHandler form.Resize, AddressOf Form_Resize
            AddHandler form.FormClosing, AddressOf Form_FormClosing
        End Sub

        Public Sub EnableMica(form As Form)
            Try
                Dim mica As Integer = 1
                Dim backdrop As Integer = DWMSBT_MAINWINDOW

                DwmSetWindowAttribute(form.Handle, DWMWA_MICA_EFFECT, mica, Marshal.SizeOf(mica))
                DwmSetWindowAttribute(form.Handle, DWMWA_SYSTEMBACKDROP_TYPE, backdrop, Marshal.SizeOf(backdrop))
            Catch
                ' Ignore on older systems
            End Try
        End Sub

        Public Sub EnableDragMove(form As Form, dragControl As Control)
            AddHandler dragControl.MouseDown,
                Sub(s, e)
                    If e.Button = MouseButtons.Left Then
                        ReleaseCapture()
                        SendMessage(form.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0)
                    End If
                End Sub
        End Sub

        Private Sub Form_Shown(sender As Object, e As EventArgs)
            Dim frm As Form = DirectCast(sender, Form)

            Dim pref As Integer = DWMWCP_ROUND
            DwmSetWindowAttribute(frm.Handle, DWMWA_WINDOW_CORNER_PREFERENCE,
                                  pref, Marshal.SizeOf(pref))

            If Not ShadowsTable.ContainsKey(frm) Then
                Dim shadow As New ShadowForm() With {
                    .Size = New Size(frm.Width + 20, frm.Height + 20),
                    .Location = New Point(frm.Left - 10, frm.Top - 10)
                }

                shadow.Show()
                ShadowsTable(frm) = shadow
            End If

            frm.Activate()
            PushShadowBehind(frm)
        End Sub

        Private Sub Form_Activated(sender As Object, e As EventArgs)
            PushShadowBehind(DirectCast(sender, Form))
        End Sub

        Private Sub Form_Move(sender As Object, e As EventArgs)
            Dim frm As Form = DirectCast(sender, Form)
            Dim shadow = GetShadow(frm)
            If shadow Is Nothing Then Exit Sub

            shadow.Location = New Point(frm.Left - 10, frm.Top - 10)
            PushShadowBehind(frm)
        End Sub

        Private Sub Form_Resize(sender As Object, e As EventArgs)
            Dim frm As Form = DirectCast(sender, Form)
            Dim shadow = GetShadow(frm)
            If shadow Is Nothing Then Exit Sub

            shadow.Size = New Size(frm.Width + 20, frm.Height + 20)
            PushShadowBehind(frm)
        End Sub

        Private Sub Form_FormClosing(sender As Object, e As FormClosingEventArgs)
            Dim frm As Form = DirectCast(sender, Form)

            Dim shadow As ShadowForm = Nothing
            If ShadowsTable.TryGetValue(frm, shadow) Then
                shadow.Close()
                ShadowsTable.Remove(frm)
            End If
        End Sub

        Private Function GetShadow(frm As Form) As ShadowForm
            Dim shadow As ShadowForm = Nothing
            ShadowsTable.TryGetValue(frm, shadow)
            Return shadow
        End Function

    Private Sub PushShadowBehind(frm As Form)
        Dim shadow = GetShadow(frm)
        If shadow IsNot Nothing Then
            SetWindowPos(shadow.Handle, HWND_BOTTOM, 0, 0, 0, 0,
                         SWP_NOMOVE Or SWP_NOSIZE Or SWP_NOACTIVATE Or SWP_SHOWWINDOW)
        End If
    End Sub
End Module
