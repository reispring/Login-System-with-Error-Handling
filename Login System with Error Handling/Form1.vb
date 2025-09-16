Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim username As String = TextBox1.Text
            Dim password As String = TextBox2.Text

            ' Check if fields are empty
            If username = "" OrElse password = "" Then
                Throw New ApplicationException("Username and Password cannot be empty!")
            End If

            ' Hardcoded valid credentials
            Dim validUser As String = "drei"
            Dim validPass As String = "12345"

            ' Validation
            If username = validUser AndAlso password = validPass Then
                Label1.Text = "Login Successful!"
                Label1.ForeColor = Color.Green
            Else
                Label1.Text = "Invalid Username or Password"
                Label1.ForeColor = Color.Red
            End If

        Catch ex As ApplicationException
            Label1.Text = ex.Message
            Label1.ForeColor = Color.OrangeRed
        Catch ex As Exception
            Label1.Text = "An unexpected error occurred."
            Label1.ForeColor = Color.Red
        End Try
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox2.UseSystemPasswordChar = True
        Label1.Text = ""
    End Sub
End Class
