Public Class FinancialEntry
    Public Property Id As Integer
    Public Property EntryDate As DateTime
    Public Property Description As String
    Public Property Amount As Decimal
    Public Property Category As String
    Public Property IsCleared As Boolean
    Public Property Note As String
    Public Property X As String ' Used for the "Checkmark" column in your UI

    ' REQUIRED: The empty constructor for XML Saving
    Public Sub New()
    End Sub

    ' Helper for the DataGridView to handle currency display
    ' Note: We mark this as <XmlIgnore> so it doesn't try to save the 
    ' formatted string to the file (it only saves the raw Amount).
    <Xml.Serialization.XmlIgnore>
    Public ReadOnly Property FormattedAmount As String
        Get
            Return Amount.ToString("C2")
        End Get
    End Property
End Class