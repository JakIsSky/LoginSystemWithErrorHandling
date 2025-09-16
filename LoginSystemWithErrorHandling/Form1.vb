Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel

Public Class Form1
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            Dim username As String = txtUsername.Text
            Dim password As String = txtPassword.Text
            If username = "" AndAlso password = "" Then
                Throw New Exception("Username and password cannot empty.")
            ElseIf username = "" Then
                Throw New Exception("Username cannot empty.")
            ElseIf password = "" Then
                Throw New Exception("Password cannot empty.")
            Else
                lblDisplay.Text = "Login Successfully"
            End If
        Catch ex As Exception
            lblDisplay.Text = ex.Message
        End Try
    End Sub
End Class