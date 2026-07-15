Public Class Form1
    Private Sub btnRemark_Click(sender As Object, e As EventArgs) Handles btnRemark.Click

        'Declare variable
        Dim grade As String

        'Read input and convert to uppercase
        grade = UCase(txtGrade.Text)

        'Decision structure
        Select Case grade

            Case "A"
                MessageBox.Show("Excellent")

            Case "B"
                MessageBox.Show("Very Good")

            Case "C"
                MessageBox.Show("Good")

            Case "D"
                MessageBox.Show("Credit")

            Case "E"
                MessageBox.Show("Pass")

            Case "F"
                MessageBox.Show("Fail")

            Case Else
                MessageBox.Show("Invalid Grade! Enter A - F")

        End Select

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Me.Close()

    End Sub

End Class
