Public Class FrmMain

    'Array to store the Fibonacci series
    Dim fib() As Integer

    '==========================
    'GENERATE FIBONACCI SERIES
    '==========================
    Public Sub GenerateSeries()

        Try

            If txtFirst.Text = "" Or txtSecond.Text = "" Or txtTerms.Text = "" Then
                MessageBox.Show("Please enter all values.")
                Exit Sub
            End If

            Dim first As Integer = Integer.Parse(txtFirst.Text)
            Dim second As Integer = Integer.Parse(txtSecond.Text)
            Dim terms As Integer = Integer.Parse(txtTerms.Text)

            If terms < 2 Then
                MessageBox.Show("Number of terms must be at least 2.")
                Exit Sub
            End If

            ReDim fib(terms - 1)

            fib(0) = first
            fib(1) = second

            cboSeries.Items.Clear()
            cboReverse.Items.Clear()

            cboSeries.Items.Add(fib(0))
            cboSeries.Items.Add(fib(1))

            For i As Integer = 2 To terms - 1
                fib(i) = fib(i - 1) + fib(i - 2)
                cboSeries.Items.Add(fib(i))
            Next

            MessageBox.Show("Fibonacci Series Generated Successfully.")

        Catch ex As Exception
            MessageBox.Show("Please enter valid numeric values.")
        End Try

    End Sub

    '==========================
    'REVERSE SERIES
    '==========================
    Public Sub ReverseSeries()

        If fib Is Nothing Then
            MessageBox.Show("Generate the Fibonacci series first.")
            Exit Sub
        End If

        cboReverse.Items.Clear()

        For i As Integer = fib.Length - 1 To 0 Step -1
            cboReverse.Items.Add(fib(i))
        Next

    End Sub

    '==========================
    'MEDIAN
    '==========================
    Public Sub FindMedian()

        If fib Is Nothing Then
            MessageBox.Show("Generate the Fibonacci series first.")
            Exit Sub
        End If

        Dim n As Integer = fib.Length

        If n Mod 2 = 1 Then
            txtMedian.Text = fib(n \ 2).ToString()
        Else
            Dim med As Double
            med = (fib((n \ 2) - 1) + fib(n \ 2)) / 2
            txtMedian.Text = med.ToString()
        End If

    End Sub

    '==========================
    'SUM
    '==========================
    Public Sub FindSum()

        If fib Is Nothing Then
            MessageBox.Show("Generate the Fibonacci series first.")
            Exit Sub
        End If

        Dim total As Integer = 0

        For Each num As Integer In fib
            total += num
        Next

        txtSum.Text = total.ToString()

    End Sub

    '==========================
    'CLEAR CONTROLS
    '==========================
    Public Sub ClearControls()

        If MessageBox.Show("Do you want to clear all controls?",
                       "Confirmation",
                       MessageBoxButtons.YesNo,
                       MessageBoxIcon.Question) = DialogResult.Yes Then

            txtFirst.Clear()
            txtSecond.Clear()
            txtTerms.Clear()
            txtMedian.Clear()
            txtSum.Clear()

            cboSeries.Items.Clear()
            cboReverse.Items.Clear()

            Erase fib

            txtFirst.Focus()

        End If

    End Sub

    '==========================
    'EXIT PROGRAM
    '==========================
    Public Sub ExitProgram()

        If MessageBox.Show("Do you want to Exit?",
                       "Exit",
                       MessageBoxButtons.YesNo,
                       MessageBoxIcon.Question) = DialogResult.Yes Then

            Me.Close()

        End If

    End Sub

    '==========================
    'BUTTON EVENTS
    '==========================

    Private Sub btnFibonacci_Click(sender As Object, e As EventArgs) Handles btnFibonacci.Click
        GenerateSeries()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearControls()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        ExitProgram()
    End Sub
    Public Class frmMain

        Dim f As New frmMain

        Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load

            f.MdiParent = Me
            f.Show()

        End Sub

        Private Sub FibonacciSeriesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FibonacciSeriesToolStripMenuItem_Click
            f.GenerateSeries()
        End Sub

        Private Sub ReverseSeriesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReverseSeriesToolStripMenuItem.Click
            f.ReverseSeries()
        End Sub

        Private Sub MedianToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MedianToolStripMenuItem.Click
            f.FindMedian()
        End Sub

        Private Sub SumToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SumToolStripMenuItem.Click
            f.FindSum()
        End Sub

        Private Sub ClearAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearAllToolStripMenuItem.Click
            f.ClearControls()
        End Sub

        Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
            f.ExitProgram()
        End Sub

    End Class