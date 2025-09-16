Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            Dim input As String = TextBox1.Text.Trim()


            Dim number As Integer = Integer.Parse(input)

            Label1.Text = "You entered the number: " & number.ToString()

        Catch ex As FormatException

            MessageBox.Show("Error: The input is not a valid number. Please enter a valid integer.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Label1.Text = "Invalid input. Please enter a valid integer."
        End Try
    End Sub

End Class