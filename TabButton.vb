Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

<ToolboxItem(True)>
Public Class TabButton
    Inherits Button

    ' --- 1. APPEARANCE PROPERTIES ---
    Private _corners As New CornerRadius()
    <Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public Property Corners As CornerRadius
        Get
            Return _corners
        End Get
        Set(value As CornerRadius)
            _corners = value
            UpdateRegion()
            Me.Invalidate()
        End Set
    End Property

    <Category("TabButton Colors")> Public Property ActiveBackColor As Color = Color.LightSteelBlue
    <Category("TabButton Colors")> Public Property InactiveBackColor As Color = Color.Gray
    <Category("TabButton Colors")> Public Property ActiveForeColor As Color = Color.Black
    <Category("TabButton Colors")> Public Property InactiveForeColor As Color = Color.White

    ' --- 2. BEHAVIOR & STATE ---
    <Category("Behavior"), DefaultValue(False)>
    Public Property IsToggle As Boolean = False

    <Category("Custom State"), DefaultValue(False)>
    Public Property ToggledOn As Boolean = False

    <Category("Custom State")> Public Property OnTop As Integer = 10
    <Category("Custom State")> Public Property OffTop As Integer = 25
    <Category("Behavior")> Public Property AssociatedGrid As DataGridView

    <Category("Behavior"), DefaultValue(False)>
    Public Property IsTool As Boolean = False

    <Category("Behavior")>
    <TypeConverter(GetType(ReferenceConverter))>
    Public Property ParentTab As TabButton = Nothing

    <Browsable(False)>
    Public ReadOnly Property IsActive As Boolean
        Get
            Return _isActive
        End Get
    End Property

    ' Runtime-only sync management
    Private _syncGroup As New List(Of TabButton)
    Private Shared _isSyncing As Boolean = False
    Private _isActive As Boolean = False
    Private _isHovering As Boolean = False

    ' --- 3. CONSTRUCTOR ---
    Public Sub New()
        ' Set styles for custom painting and transparency
        Me.SetStyle(ControlStyles.SupportsTransparentBackColor Or
            ControlStyles.UserPaint Or
            ControlStyles.OptimizedDoubleBuffer Or
            ControlStyles.AllPaintingInWmPaint Or
            ControlStyles.ResizeRedraw, True)


        Me.SetStyle(ControlStyles.Selectable, False)
        Me.BackColor = Color.Transparent
        Me.FlatStyle = FlatStyle.Flat
        Me.FlatAppearance.BorderSize = 0
        Me.DoubleBuffered = True
    End Sub

    ' --- 4. LOGIC & SYNCING ---
    Public Sub AddToSyncGroup(ParamArray buttons() As TabButton)
        For Each b In buttons
            If b IsNot Nothing AndAlso b IsNot Me AndAlso Not _syncGroup.Contains(b) Then
                _syncGroup.Add(b)
            End If
        Next
    End Sub

    Public Sub SetState(isOn As Boolean, Optional fromSync As Boolean = False)
        ' If this is a tool button, it mirrors its parent tab
        If ParentTab IsNot Nothing Then
            _isActive = ParentTab._isActive
            Me.Top = ParentTab.Top
            Me.Invalidate()
            Return
        End If

        ' Prevent recursive loops during synchronization
        If Not fromSync And _isSyncing Then Exit Sub

        ' Update internal state
        _isActive = isOn
        If IsToggle Then ToggledOn = isOn

        ' Physical Movement (Visual "Active" vs "Inactive")
        ' Physical Movement (Tabs only)
        If Not IsTool Then
            Me.Top = If(_isActive, OnTop, OffTop)
        End If

        ' Handle Grid Visibility
        If AssociatedGrid IsNot Nothing Then
            AssociatedGrid.Visible = _isActive
            If _isActive Then AssociatedGrid.BringToFront()
        End If

        ' Cascade state to the SyncGroup (siblings)
        ' Cascade state to the SyncGroup (Tabs only)
        If Not fromSync AndAlso _syncGroup.Count > 0 AndAlso Not IsToggle AndAlso Not IsTool Then
            _isSyncing = True
            Try
                For Each btn In _syncGroup
                    btn.SetState(isOn, True)
                Next
            Finally
                _isSyncing = False
            End Try
        End If


        UpdateRegion()
        Me.Invalidate()
    End Sub

    ' --- 5. DRAWING LOGIC ---
    Public Sub UpdateRegion()
        If Me.Width < 5 Or Me.Height < 5 Then Exit Sub
        Using path As GraphicsPath = GetPath(Me.ClientRectangle)
            If Me.Region IsNot Nothing Then Me.Region.Dispose()
            Me.Region = New Region(path)
        End Using
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        ' Clear background with Parent's color to fix corner artifacts
        If Me.Parent IsNot Nothing Then
            Using br As New SolidBrush(Me.Parent.BackColor)
                g.FillRectangle(br, Me.ClientRectangle)
            End Using
        End If

        ' Determine Fill Color based on Active/Hover state
        Dim fill = If(_isActive, ActiveBackColor, InactiveBackColor)
        If _isHovering Then
            fill = Color.FromArgb(255, Math.Min(255, fill.R + 20), Math.Min(255, fill.G + 20), Math.Min(255, fill.B + 20))
        End If

        Using path As GraphicsPath = GetPath(Me.ClientRectangle)
            ' Fill Button Body
            Using b As New SolidBrush(fill) : g.FillPath(b, path) : End Using

            ' Draw Inset Border to hide 1px ghost lines
            Using p As New Pen(fill, 1.5F)
                p.Alignment = PenAlignment.Inset
                g.DrawPath(p, path)
            End Using
        End Using

        ' Draw Text centered
        Dim textCol = If(_isActive, ActiveForeColor, InactiveForeColor)
        TextRenderer.DrawText(g, Me.Text, Me.Font, Me.ClientRectangle, textCol,
                             TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
    End Sub

    Private Function GetPath(r As Rectangle) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim tl = Math.Max(1, Corners.TopLeft * 2), tr = Math.Max(1, Corners.TopRight * 2)
        Dim br = Math.Max(1, Corners.BottomRight * 2), bl = Math.Max(1, Corners.BottomLeft * 2)
        path.AddArc(r.X, r.Y, tl, tl, 180, 90)
        path.AddArc(r.Right - tr, r.Y, tr, tr, 270, 90)
        path.AddArc(r.Right - br, r.Bottom - br, br, br, 0, 90)
        path.AddArc(r.X, r.Bottom - bl, bl, bl, 90, 90)
        path.CloseAllFigures()
        Return path
    End Function

    ' --- 6. CORE EVENTS ---
    Protected Overrides Sub OnClick(e As EventArgs)

        ' --- 1. TOOL BUTTONS ---
        ' Tools do NOT toggle and do NOT change visual state.
        If IsTool Then
            MyBase.OnClick(e)
            Return
        End If

        ' --- 2. TOGGLE BUTTONS (rare) ---
        If IsToggle Then
            ToggledOn = Not ToggledOn
            SetState(ToggledOn)
        Else
            ' --- 3. TAB BUTTONS ---
            ToggledOn = True
            SetState(True)
        End If

        ' --- 4. SYNC LOGIC (Tabs only) ---
        If Not IsToggle AndAlso Not IsTool AndAlso Me.Parent IsNot Nothing Then
            For Each ctrl In Me.Parent.Controls
                If TypeOf ctrl Is TabButton AndAlso ctrl IsNot Me Then
                    Dim other = DirectCast(ctrl, TabButton)

                    If Not other.IsToggle AndAlso Not other.IsTool Then
                        other.ToggledOn = False
                        other.SetState(False)
                    End If
                End If
            Next
        End If

        MyBase.OnClick(e)
    End Sub


    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        _isHovering = True : Me.Invalidate() : MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        _isHovering = False : Me.Invalidate() : MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnLayout(levent As LayoutEventArgs)
        MyBase.OnLayout(levent) : UpdateRegion()
    End Sub
End Class

<TypeConverter(GetType(ExpandableObjectConverter))>
Public Class CornerRadius
    Public Property TopLeft As Integer = 20
    Public Property TopRight As Integer = 20
    Public Property BottomLeft As Integer = 0
    Public Property BottomRight As Integer = 0
    Public Overrides Function ToString() As String
        Return $"{TopLeft}, {TopRight}, {BottomLeft}, {BottomRight}"
    End Function
End Class