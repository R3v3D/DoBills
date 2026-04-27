Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class UsageBar
    Inherits UserControl

    Private _percentage As Double = 0
    Private _fillStartColor As Color = Color.LightGreen
    Private _fillEndColor As Color = Color.Green
    Private _backgroundColor As Color = Color.LightGray
    Private _borderColor As Color = Color.DarkGray
    Private _borderThickness As Integer = 1
    Private _cornerRadius As Integer = 6
    Private _showGloss As Boolean = True
    Private _useAutoColor As Boolean = True

    Public Sub New()
        InitializeComponent()
        Me.DoubleBuffered = True
    End Sub

    ' -----------------------------
    ' DESIGN-TIME PROPERTIES
    ' -----------------------------

    <Category("UsageBar"), Description("Percentage from 0 to 1.")>
    Public Property Percentage As Double
        Get
            Return _percentage
        End Get
        Set(value As Double)
            _percentage = Math.Max(0, Math.Min(1, value))
            Me.Invalidate()
        End Set
    End Property

    <Category("UsageBar"), Description("Start color of the fill gradient.")>
    Public Property FillStartColor As Color
        Get
            Return _fillStartColor
        End Get
        Set(value As Color)
            _fillStartColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("UsageBar"), Description("End color of the fill gradient.")>
    Public Property FillEndColor As Color
        Get
            Return _fillEndColor
        End Get
        Set(value As Color)
            _fillEndColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("UsageBar"), Description("Background color of the bar.")>
    Public Property BarBackgroundColor As Color
        Get
            Return _backgroundColor
        End Get
        Set(value As Color)
            _backgroundColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("UsageBar"), Description("Border color.")>
    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("UsageBar"), Description("Border thickness in pixels.")>
    Public Property BorderThickness As Integer
        Get
            Return _borderThickness
        End Get
        Set(value As Integer)
            _borderThickness = Math.Max(0, value)
            Me.Invalidate()
        End Set
    End Property

    <Category("UsageBar"), Description("Corner radius for rounded edges.")>
    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            _cornerRadius = Math.Max(0, value)
            Me.Invalidate()
        End Set
    End Property

    <Category("UsageBar"), Description("Show glossy highlight overlay.")>
    Public Property ShowGloss As Boolean
        Get
            Return _showGloss
        End Get
        Set(value As Boolean)
            _showGloss = value
            Me.Invalidate()
        End Set
    End Property

    <Category("UsageBar"), Description("Automatically shift color from green to red based on percentage.")>
    Public Property UseAutoColor As Boolean
        Get
            Return _useAutoColor
        End Get
        Set(value As Boolean)
            _useAutoColor = value
            Me.Invalidate()
        End Set
    End Property

    ' -----------------------------
    ' PAINTING
    ' -----------------------------

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim rect = New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)

        ' Background
        Using bg As New SolidBrush(_backgroundColor)
            g.FillRectangle(bg, rect)
        End Using

        ' Filled portion
        Dim fillWidth As Integer = CInt(rect.Width * _percentage)
        If fillWidth > 0 Then
            Dim fillRect As New Rectangle(0, 0, fillWidth, rect.Height)

            Dim startColor = _fillStartColor
            Dim endColor = _fillEndColor

            If _useAutoColor Then
                startColor = InterpolateColor(Color.LightGreen, Color.Red, _percentage)
                endColor = InterpolateColor(Color.Green, Color.DarkRed, _percentage)
            End If

            Using lg As New LinearGradientBrush(fillRect, startColor, endColor, LinearGradientMode.Horizontal)
                g.FillRectangle(lg, fillRect)
            End Using

            ' Gloss overlay
            If _showGloss Then
                Dim glossRect As New Rectangle(0, 0, fillWidth, rect.Height \ 2)
                Using gloss As New LinearGradientBrush(glossRect, Color.FromArgb(120, Color.White), Color.FromArgb(0, Color.White), LinearGradientMode.Vertical)
                    g.FillRectangle(gloss, glossRect)
                End Using
            End If
        End If

        ' Border
        If _borderThickness > 0 Then
            Using p As New Pen(_borderColor, _borderThickness)
                g.DrawRectangle(p, rect)
            End Using
        End If
    End Sub

    Private Function InterpolateColor(c1 As Color, c2 As Color, t As Double) As Color
        Dim r = CInt(c1.R + (c2.R - c1.R) * t)
        Dim g = CInt(c1.G + (c2.G - c1.G) * t)
        Dim b = CInt(c1.B + (c2.B - c1.B) * t)
        Return Color.FromArgb(r, g, b)
    End Function

End Class
