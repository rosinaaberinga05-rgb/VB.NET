Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Public Class Form1

        Private Sub btnRemark_Click(sender As Object, e As EventArgs) Handles btnRemark.Click
            Dim marks As Integer
            Dim grade As String
            Dim remark As String

            'Validate numeric input
            If Integer.TryParse(txtMarks.Text, marks) Then
                Select Case marks
                    Case Is >= 80
                        grade = "A" : remark = "Excellent"
                    Case 70 To 79
                        grade = "B" : remark = "Very Good"
                    Case 60 To 69
                        grade = "C" : remark = "Good"
                    Case 50 To 59
                        grade = "D" : remark = "Credit"
                    Case 45 To 49
                        grade = "E" : remark = "Pass"
                    Case Is < 45
                        grade = "F" : remark = "Fail"
                    Case Else
                        grade = "Invalid" : remark = "Marks must be between 0 and 100"
                End Select

                'Show results in labels
                lblGrade.Text = "Grade: " & grade
                lblRemark.Text = "Remark: " & remark
            Else
                MessageBox.Show("Please enter a valid numeric mark!")
            End If
        End Sub

        Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
            Me.Close()
        End Sub

    End Class

    End Sub
End Class
