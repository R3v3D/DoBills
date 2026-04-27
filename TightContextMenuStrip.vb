Public Class TightContextMenuStrip
    Inherits ContextMenuStrip

    Public Overrides Function GetPreferredSize(proposedSize As Size) As Size
        Dim maxWidth As Integer = 0

        Using g As Graphics = Me.CreateGraphics()
            For Each item As ToolStripItem In Me.Items
                Dim textSize = g.MeasureString(item.Text, item.Font)
                maxWidth = Math.Max(maxWidth, CInt(textSize.Width))
            Next
        End Using

        ' Add your own minimal padding
        maxWidth += 8 ' 4px left + 4px right

        ' Keep the default height behavior
        Dim baseSize = MyBase.GetPreferredSize(proposedSize)
        Return New Size(maxWidth, baseSize.Height)
    End Function

End Class