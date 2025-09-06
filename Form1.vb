Imports System.Data.Common
Imports MySql.Data.MySqlClient

Public Class Form1
    Private Sub btnloginadminmain_Click(sender As Object, e As EventArgs) Handles btnloginadminmain.Click
        Dim conn As MySqlConnection = DBConnection.GetConnection()
        conn.Open()

        Dim enteredUser As String = txtunadmin.Text.Trim()
        Dim enteredPass As String = txtpwadmin.Text.Trim()

        Dim sql As String = "SELECT * FROM admins WHERE Username=@Username AND Password=@Password"
        Dim cmd As New MySqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@Username", enteredUser)
        cmd.Parameters.AddWithValue("@Password", enteredPass)

        Dim reader As MySqlDataReader = cmd.ExecuteReader()

        If reader.HasRows Then
            MessageBox.Show("Login Successful! Welcome to the system.", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Form3.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid login! Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtunadmin.Text = ""
            txtpwadmin.Text = ""
        End If

        conn.Close()
    End Sub

    Private Sub chkshowpw_CheckedChanged(sender As Object, e As EventArgs) Handles chkshowpw.CheckedChanged
        If chkshowpw.Checked Then
            txtpwadmin.PasswordChar = ControlChars.NullChar
        Else
            txtpwadmin.PasswordChar = "*"c
        End If
    End Sub

    Private Sub txtpwadmin_TextChanged(sender As Object, e As EventArgs) Handles txtpwadmin.TextChanged
        txtpwadmin.PasswordChar = "*"c
    End Sub

    Private Sub btnloginuser_Click(sender As Object, e As EventArgs) Handles btnloginuser.Click
        Me.Hide()
        Form2.Show()
    End Sub
End Class
