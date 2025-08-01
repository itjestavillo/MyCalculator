Public Class Form1

    Dim calc As New Calculator()

    Private Sub AppendDigit(digit As String)
        If calc.IsNewEntry Then
            TextBox3.Clear()
            calc.IsNewEntry = False
        End If
        TextBox3.Text &= digit
    End Sub

    ' Digit buttons
    Private Sub Digit_Click(sender As Object, e As EventArgs) Handles Button2.Click, Button3.Click, Button4.Click,
        Button6.Click, Button7.Click, Button8.Click, Button9.Click, Button10.Click, Button11.Click, Button12.Click, Button14.Click

        Dim btn As Button = CType(sender, Button)
        AppendDigit(btn.Text)
    End Sub

    ' Decimal point
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        If Not TextBox3.Text.Contains(".") Then
            AppendDigit(".")
        End If
    End Sub

    ' Operation buttons (+, -, *, /)
    Private Sub Operator_Click(sender As Object, e As EventArgs) Handles Button1.Click, Button5.Click, Button17.Click, Button16.Click
        Dim btn As Button = CType(sender, Button)

        If Double.TryParse(TextBox3.Text, Nothing) Then
            calc.CurrentValue = Val(TextBox3.Text)
            calc.Operator = btn.Text.Chars(0) ' + - * /
            calc.IsNewEntry = True
        End If
    End Sub

    ' Equals
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        Try
            Dim result As Double = calc.Calculate(Val(TextBox3.Text))
            TextBox3.Text = result.ToString()
            calc.IsNewEntry = True
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    ' Clear All
    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        TextBox3.Clear()
        calc.Clear()
    End Sub

    ' Backspace
    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        If TextBox3.Text.Length > 0 Then
            TextBox3.Text = TextBox3.Text.Substring(0, TextBox3.Text.Length - 1)
        End If
    End Sub

End Class


