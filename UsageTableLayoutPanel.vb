Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class UsageTableLayoutPanel
    Inherits TableLayoutPanel

    ' ---------------------------
    '  Appearance Properties
    ' ---------------------------

    <Category("Appearance")>
    Public Property ShowBorder As Boolean = True

    <Category("Appearance")>
    Public Property BorderColor As Color = Color.Gray

    <Category("Appearance")>
    Public Property BorderThickness As Integer = 1

    <Category("Appearance")>
    Public Property CornerRadius As Integer = 12


    ' ---------------------------
    '  Usage Progress Properties
    ' ---------------------------

    <Category("Usage Progress")>
    Public Property ActiveRow As Integer = 0

    <Category("Usage Progress")>
    Public Property ActiveColumn As Integer = 0

    <Category("Usage Progress")>
    Public Property FilledColor As Color = Color.LightGreen

    <Category("Usage Progress")>
    Public Property WarningColor As Color = Color.DarkOrange

    <Category("Usage Progress")>
    Public Property CriticalColor As Color = Color.Red

    <Category("Usage Progress")>
    Public Property EmptyCellColor As Color = Color.Transparent

    Public Enum FillDirection
        LeftToRight
        RightToLeft
        TopToBottom
        BottomToTop
    End Enum

    <Category("Usage Progress")>
    Public Property ProgressFillDirection As FillDirection = FillDirection.LeftToRight

    ' ---------------------------
    '  Percentage Property
    ' ---------------------------

    Private _percentage As Double = 0

    <Category("Usage Progress")>
    Public Property Percentage As Double
        Get
            Return _percentage
        End Get
        Set(value As Double)
            _percentage = Math.Max(0, Math.Min(1, value))
            Me.Invalidate()
        End Set
    End Property


    ' ---------------------------
    '  Public Helper Method
    ' ---------------------------

    Public Sub UpdateUsage(used As Integer, allowed As Integer)
        If allowed <= 0 Then
            Percentage = 0
        Else
            Percentage = used / allowed
        End If
    End Sub


    ' ---------------------------
    '  Rounded Region
    ' ---------------------------

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Me.Region = New Region(RoundedRect(New Rectangle(0, 0, Me.Width, Me.Height), CornerRadius))
    End Sub

    Private Function RoundedRect(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2

        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        Return path
    End Function


    ' ---------------------------
    '  Border Drawing
    ' ---------------------------

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        If ShowBorder AndAlso BorderThickness > 0 Then
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

            Dim rect As New Rectangle(
                BorderThickness \ 2,
                BorderThickness \ 2,
                Me.Width - BorderThickness,
                Me.Height - BorderThickness
            )

            Using p As New Pen(BorderColor, BorderThickness)
                e.Graphics.DrawPath(p, RoundedRect(rect, CornerRadius))
            End Using
        End If
    End Sub


    ' ---------------------------
    '  Cell Painting (Hybrid B + C)
    ' ---------------------------

    Protected Overrides Sub OnCellPaint(e As TableLayoutCellPaintEventArgs)
        MyBase.OnCellPaint(e)

        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim rect = Rectangle.Inflate(e.CellBounds, -3, -3)

        Dim activeIndex As Integer = ActiveRow * Me.ColumnCount + ActiveColumn
        Dim cellIndex As Integer = e.Row * Me.ColumnCount + e.Column

        ' Non-active cells
        If cellIndex <> activeIndex Then
            Using b As New SolidBrush(If(EmptyCellColor = Color.Transparent, Me.BackColor, EmptyCellColor))
                g.FillRectangle(b, rect)
            End Using
            Return
        End If

        ' ----- Active cell (hybrid B + C) -----

        Dim fillColor As Color

        If _percentage >= 1 Then
            fillColor = CriticalColor
        ElseIf _percentage >= 0.8 Then
            fillColor = WarningColor
        Else
            fillColor = FilledColor
        End If

        Dim fillRect As Rectangle

        Select Case ProgressFillDirection

            Case FillDirection.LeftToRight
                Dim w = CInt(rect.Width * _percentage)
                fillRect = New Rectangle(rect.X, rect.Y, w, rect.Height)

            Case FillDirection.RightToLeft
                Dim w = CInt(rect.Width * _percentage)
                fillRect = New Rectangle(rect.Right - w, rect.Y, w, rect.Height)

            Case FillDirection.TopToBottom
                Dim h = CInt(rect.Height * _percentage)
                fillRect = New Rectangle(rect.X, rect.Y, rect.Width, h)

            Case FillDirection.BottomToTop
                Dim h = CInt(rect.Height * _percentage)
                fillRect = New Rectangle(rect.X, rect.Bottom - h, rect.Width, h)

        End Select

        Using b As New SolidBrush(fillColor)
            g.FillRectangle(b, fillRect)
        End Using

    End Sub

End Class
