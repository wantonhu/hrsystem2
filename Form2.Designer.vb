Imports MySql.Data.MySqlClient

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Public Class Form2

    Inherits System.Windows.Forms.Form
    Private Sub btnloginadmin_Click(sender As Object, e As EventArgs) Handles btnloginadmin.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Friend WithEvents chkuser As CheckBox

    Private Sub btnloginusermain_Click(sender As Object, e As EventArgs) Handles btnloginusermain.Click
        Dim connStr As MySqlConnection = DBConnection.GetConnection()
        connStr.Open()

        Dim enteredUser As String = txtunuser.Text.Trim()
        Dim enteredPass As String = txtpwuser.Text.Trim()

        Dim sql As String = "SELECT u.UserID, u.EmployeeID, e.FullName, e.Position 
                             FROM users u
                             INNER JOIN employees e ON u.EmployeeID = e.EmployeeID
                             WHERE u.Username=@Username AND u.Password=@Password"
        Dim cmd As New MySqlCommand(sql, connStr)
        cmd.Parameters.AddWithValue("@Username", enteredUser)
        cmd.Parameters.AddWithValue("@Password", enteredPass)

        Dim reader As MySqlDataReader = cmd.ExecuteReader()

        If reader.Read() Then
            ' Login success
            Dim empName As String = reader("FullName").ToString()
            Dim empPosition As String = reader("Position").ToString()

            MessageBox.Show("Login Successful! Welcome to the system.", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Example: show Employee Dashboard form
            'Dim empForm As New FormEmployeeDashboard()
            ' empForm.lblEmpName.Text = empName
            ' empForm.lblEmpPosition.Text = empPosition
            ' empForm.Show()
            ' Me.Hide()
        Else
            ' Login failed
            MessageBox.Show("Invalid Username or Password!", "Login Failed")
            txtunuser.Text = ""
            txtpwuser.Text = ""
        End If

        connStr.Close()
    End Sub

    Private Sub txtpwuser_TextChanged(sender As Object, e As EventArgs) Handles txtpwuser.TextChanged
        txtpwuser.PasswordChar = "*"c
    End Sub

    Private Sub chkuser_CheckedChanged(sender As Object, e As EventArgs) Handles chkuser.CheckedChanged
        If chkuser.Checked Then
            txtpwuser.PasswordChar = ControlChars.NullChar
        Else
            txtpwuser.PasswordChar = "*"c
        End If
    End Sub
    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        btnloginadmin = New Button()
        btnloginusermain = New Button()
        pblogouser = New PictureBox()
        txtpwuser = New TextBox()
        txtunuser = New TextBox()
        Label6user = New Label()
        Label5user = New Label()
        label4user = New Label()
        aska = New Label()
        Label2user = New Label()
        Label3user = New Label()
        chkuser = New CheckBox()
        CType(pblogouser, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnloginadmin
        ' 
        btnloginadmin.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnloginadmin.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnloginadmin.FlatStyle = FlatStyle.Flat
        btnloginadmin.Font = New Font("Berlin Sans FB Demi", 12.0F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        btnloginadmin.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnloginadmin.Location = New Point(199, 475)
        btnloginadmin.Name = "btnloginadmin"
        btnloginadmin.Size = New Size(214, 46)
        btnloginadmin.TabIndex = 21
        btnloginadmin.Text = "Admin Log-in"
        btnloginadmin.UseVisualStyleBackColor = False
        ' 
        ' btnloginusermain
        ' 
        btnloginusermain.BackColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnloginusermain.FlatAppearance.BorderColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnloginusermain.FlatStyle = FlatStyle.Popup
        btnloginusermain.Font = New Font("Berlin Sans FB Demi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnloginusermain.ForeColor = Color.FromArgb(CByte(223), CByte(242), CByte(235))
        btnloginusermain.Location = New Point(245, 423)
        btnloginusermain.Name = "btnloginusermain"
        btnloginusermain.Size = New Size(124, 46)
        btnloginusermain.TabIndex = 20
        btnloginusermain.Text = "Log-in"
        btnloginusermain.UseVisualStyleBackColor = False
        ' 
        ' pblogouser
        ' 
        pblogouser.BackColor = Color.FromArgb(CByte(223), CByte(242), CByte(235))
        pblogouser.BackgroundImage = My.Resources.Resources.download
        pblogouser.BackgroundImageLayout = ImageLayout.None
        pblogouser.Image = My.Resources.Resources.download
        pblogouser.Location = New Point(245, 76)
        pblogouser.Name = "pblogouser"
        pblogouser.Size = New Size(146, 130)
        pblogouser.SizeMode = PictureBoxSizeMode.Zoom
        pblogouser.TabIndex = 19
        pblogouser.TabStop = False
        ' 
        ' txtpwuser
        ' 
        txtpwuser.BorderStyle = BorderStyle.FixedSingle
        txtpwuser.Font = New Font("Berlin Sans FB", 13.8F)
        txtpwuser.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        txtpwuser.Location = New Point(220, 323)
        txtpwuser.Name = "txtpwuser"
        txtpwuser.Size = New Size(243, 33)
        txtpwuser.TabIndex = 18
        ' 
        ' txtunuser
        ' 
        txtunuser.BorderStyle = BorderStyle.FixedSingle
        txtunuser.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtunuser.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        txtunuser.Location = New Point(220, 273)
        txtunuser.Name = "txtunuser"
        txtunuser.Size = New Size(243, 33)
        txtunuser.TabIndex = 17
        ' 
        ' Label6user
        ' 
        Label6user.AutoSize = True
        Label6user.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        Label6user.Font = New Font("Berlin Sans FB Demi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6user.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        Label6user.Location = New Point(96, 329)
        Label6user.Name = "Label6user"
        Label6user.Size = New Size(118, 27)
        Label6user.TabIndex = 16
        Label6user.Text = "Password:"
        ' 
        ' Label5user
        ' 
        Label5user.AutoSize = True
        Label5user.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        Label5user.Font = New Font("Berlin Sans FB Demi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5user.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        Label5user.Location = New Point(90, 279)
        Label5user.Name = "Label5user"
        Label5user.Size = New Size(124, 27)
        Label5user.TabIndex = 15
        Label5user.Text = "Username:"
        ' 
        ' label4user
        ' 
        label4user.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        label4user.Font = New Font("Berlin Sans FB Demi", 24.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        label4user.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        label4user.Location = New Point(220, 209)
        label4user.Name = "label4user"
        label4user.Size = New Size(193, 61)
        label4user.TabIndex = 14
        label4user.Text = "Log-in"
        label4user.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' aska
        ' 
        aska.AutoSize = True
        aska.BackColor = Color.FromArgb(CByte(223), CByte(242), CByte(235))
        aska.Font = New Font("Berlin Sans FB Demi", 24.0F, FontStyle.Bold)
        aska.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        aska.Location = New Point(113, 31)
        aska.Name = "aska"
        aska.Size = New Size(418, 45)
        aska.TabIndex = 11
        aska.Text = "Aska Medika Hospital"
        ' 
        ' Label2user
        ' 
        Label2user.BackColor = Color.FromArgb(CByte(223), CByte(242), CByte(235))
        Label2user.FlatStyle = FlatStyle.Flat
        Label2user.Location = New Point(0, 0)
        Label2user.Name = "Label2user"
        Label2user.Size = New Size(643, 209)
        Label2user.TabIndex = 12
        ' 
        ' Label3user
        ' 
        Label3user.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        Label3user.ForeColor = Color.Coral
        Label3user.Location = New Point(0, 209)
        Label3user.Name = "Label3user"
        Label3user.Size = New Size(643, 322)
        Label3user.TabIndex = 13
        ' 
        ' chkuser
        ' 
        chkuser.AutoSize = True
        chkuser.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        chkuser.Font = New Font("Berlin Sans FB", 9.0F)
        chkuser.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        chkuser.Location = New Point(220, 362)
        chkuser.Name = "chkuser"
        chkuser.Size = New Size(123, 21)
        chkuser.TabIndex = 22
        chkuser.Text = "Show Password"
        chkuser.UseVisualStyleBackColor = False
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(642, 522)
        Controls.Add(chkuser)
        Controls.Add(btnloginadmin)
        Controls.Add(btnloginusermain)
        Controls.Add(pblogouser)
        Controls.Add(txtpwuser)
        Controls.Add(txtunuser)
        Controls.Add(Label6user)
        Controls.Add(Label5user)
        Controls.Add(label4user)
        Controls.Add(aska)
        Controls.Add(Label2user)
        Controls.Add(Label3user)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Aska Medika Hospital"
        CType(pblogouser, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnloginadmin As Button
    Friend WithEvents btnloginusermain As Button
    Friend WithEvents pblogouser As PictureBox
    Friend WithEvents txtpwuser As TextBox
    Friend WithEvents txtunuser As TextBox
    Friend WithEvents Label6user As Label
    Friend WithEvents Label5user As Label
    Friend WithEvents label4user As Label
    Friend WithEvents aska As Label
    Friend WithEvents Label2user As Label
    Friend WithEvents Label3user As Label






End Class
