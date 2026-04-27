Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class ShadowForm
    Inherits Form

    Public Sub New()
        Me.FormBorderStyle = FormBorderStyle.None
        Me.ShowInTaskbar = False
        Me.BackColor = Color.Black
        Me.Opacity = 1.0
        Me.StartPosition = FormStartPosition.Manual
        Me.Padding = New Padding(20)
        Me.DoubleBuffered = True
    End Sub

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams

            ' WS_EX_LAYERED (0x80000)
            ' WS_EX_TRANSPARENT (0x20)
            ' WS_EX_NOACTIVATE (0x08000000)
            cp.ExStyle = cp.ExStyle Or &H80000 Or &H20 Or &H8000000

            Return cp
        End Get
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim rect As Rectangle = Me.ClientRectangle
        Dim layers As Integer = 12
        Dim maxAlpha As Integer = 120 ' 0–255

        For i As Integer = 0 To layers - 1
            Dim alpha As Integer = CInt(maxAlpha * (1.0 - (i / layers)))

            Using brush As New SolidBrush(Color.FromArgb(alpha, 0, 0, 0))
                Dim inset As Integer = i

                Dim r As New Rectangle(
                    rect.X + inset,
                    rect.Y + inset,
                    rect.Width - (inset * 2),
                    rect.Height - (inset * 2)
                )

                g.FillRectangle(brush, r)
            End Using
        Next
    End Sub

End Class