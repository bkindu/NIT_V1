' Forms call ApplyTheme from Load. Colors live in Theme.

Public Module modTheme
    Public ReadOnly Primary As Color = Theme.Primary
    Public ReadOnly DeepRed As Color = Theme.[Error]
    Public ReadOnly Gold As Color = Theme.Accent
    Public ReadOnly Paper As Color = Theme.Surface
    Public ReadOnly Ink As Color = Theme.Text
    Public ReadOnly Zebra As Color = Theme.Line

    Public Sub ApplyTheme(form As Form)
        ThemeApplier.Apply(form)
        AddHandler form.KeyDown, AddressOf Form_KeyDown
    End Sub

    Private Sub Form_KeyDown(sender As Object, e As KeyEventArgs)
        Dim form = DirectCast(sender, Form)
        If e.KeyCode = Keys.Escape Then
            If form.CancelButton IsNot Nothing Then
                form.CancelButton.PerformClick()
            Else
                form.Close()
            End If
            e.Handled = True
            e.SuppressKeyPress = True
            Return
        End If
        If e.KeyCode <> Keys.Enter Then Return
        If form.AcceptButton IsNot Nothing Then Return
        Dim active = form.ActiveControl
        If TypeOf active Is Button Then Return
        If TypeOf active Is DataGridView Then Return
        If TypeOf active Is RichTextBox Then Return
        If TypeOf active Is TextBox AndAlso DirectCast(active, TextBox).Multiline Then Return
        form.SelectNextControl(active, True, True, True, True)
        e.Handled = True
        e.SuppressKeyPress = True
    End Sub
End Module
