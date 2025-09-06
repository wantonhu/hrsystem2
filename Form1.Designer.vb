<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        txtunadmin = New TextBox()
        txtpwadmin = New TextBox()
        pblogo = New PictureBox()
        btnloginadminmain = New Button()
        btnloginuser = New Button()
        chkshowpw = New CheckBox()
        CType(pblogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(223), CByte(242), CByte(235))
        Label1.Font = New Font("Berlin Sans FB Demi", 24F, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        Label1.Location = New Point(114, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(418, 45)
        Label1.TabIndex = 0
        Label1.Text = "Aska Medika Hospital"
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.FromArgb(CByte(223), CByte(242), CByte(235))
        Label2.FlatStyle = FlatStyle.Flat
        Label2.Location = New Point(1, -1)
        Label2.Name = "Label2"
        Label2.Size = New Size(643, 209)
        Label2.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        Label3.ForeColor = Color.Coral
        Label3.Location = New Point(1, 208)
        Label3.Name = "Label3"
        Label3.Size = New Size(643, 322)
        Label3.TabIndex = 2
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        Label4.Font = New Font("Berlin Sans FB Demi", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        Label4.Location = New Point(221, 208)
        Label4.Name = "Label4"
        Label4.Size = New Size(193, 61)
        Label4.TabIndex = 3
        Label4.Text = "Log-in"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        Label5.Font = New Font("Berlin Sans FB Demi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        Label5.Location = New Point(87, 278)
        Label5.Name = "Label5"
        Label5.Size = New Size(124, 27)
        Label5.TabIndex = 4
        Label5.Text = "Username:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        Label6.Font = New Font("Berlin Sans FB Demi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        Label6.Location = New Point(87, 325)
        Label6.Name = "Label6"
        Label6.Size = New Size(118, 27)
        Label6.TabIndex = 5
        Label6.Text = "Password:"
        ' 
        ' txtunadmin
        ' 
        txtunadmin.BorderStyle = BorderStyle.FixedSingle
        txtunadmin.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtunadmin.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        txtunadmin.Location = New Point(217, 272)
        txtunadmin.Name = "txtunadmin"
        txtunadmin.Size = New Size(243, 33)
        txtunadmin.TabIndex = 6
        ' 
        ' txtpwadmin
        ' 
        txtpwadmin.BorderStyle = BorderStyle.FixedSingle
        txtpwadmin.Font = New Font("Berlin Sans FB", 13.8F)
        txtpwadmin.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        txtpwadmin.Location = New Point(217, 324)
        txtpwadmin.Name = "txtpwadmin"
        txtpwadmin.Size = New Size(243, 33)
        txtpwadmin.TabIndex = 7
        ' 
        ' pblogo
        ' 
        pblogo.BackColor = Color.FromArgb(CByte(223), CByte(242), CByte(235))
        pblogo.BackgroundImage = My.Resources.Resources.download
        pblogo.BackgroundImageLayout = ImageLayout.None
        pblogo.Image = My.Resources.Resources.download
        pblogo.Location = New Point(246, 75)
        pblogo.Name = "pblogo"
        pblogo.Size = New Size(146, 130)
        pblogo.SizeMode = PictureBoxSizeMode.Zoom
        pblogo.TabIndex = 8
        pblogo.TabStop = False
        ' 
        ' btnloginadminmain
        ' 
        btnloginadminmain.BackColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnloginadminmain.FlatAppearance.BorderColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnloginadminmain.FlatStyle = FlatStyle.Popup
        btnloginadminmain.Font = New Font("Berlin Sans FB Demi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnloginadminmain.ForeColor = Color.FromArgb(CByte(223), CByte(242), CByte(235))
        btnloginadminmain.Location = New Point(246, 422)
        btnloginadminmain.Name = "btnloginadminmain"
        btnloginadminmain.Size = New Size(124, 46)
        btnloginadminmain.TabIndex = 9
        btnloginadminmain.Text = "Log-in"
        btnloginadminmain.UseVisualStyleBackColor = False
        ' 
        ' btnloginuser
        ' 
        btnloginuser.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnloginuser.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnloginuser.FlatStyle = FlatStyle.Flat
        btnloginuser.Font = New Font("Berlin Sans FB Demi", 12F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        btnloginuser.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnloginuser.Location = New Point(217, 474)
        btnloginuser.Name = "btnloginuser"
        btnloginuser.Size = New Size(187, 46)
        btnloginuser.TabIndex = 10
        btnloginuser.Text = "User Log-in"
        btnloginuser.UseVisualStyleBackColor = False
        ' 
        ' chkshowpw
        ' 
        chkshowpw.AutoSize = True
        chkshowpw.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        chkshowpw.Font = New Font("Berlin Sans FB", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        chkshowpw.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        chkshowpw.Location = New Point(217, 363)
        chkshowpw.Name = "chkshowpw"
        chkshowpw.Size = New Size(123, 21)
        chkshowpw.TabIndex = 11
        chkshowpw.Text = "Show Password"
        chkshowpw.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(642, 522)
        Controls.Add(chkshowpw)
        Controls.Add(btnloginuser)
        Controls.Add(btnloginadminmain)
        Controls.Add(pblogo)
        Controls.Add(txtpwadmin)
        Controls.Add(txtunadmin)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Controls.Add(Label3)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Aska Medika Hospital"
        CType(pblogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtunadmin As TextBox
    Friend WithEvents txtpwadmin As TextBox
    Friend WithEvents pblogo As PictureBox
    Friend WithEvents btnloginadminmain As Button
    Friend WithEvents btnloginuser As Button
    Friend WithEvents chkshowpw As CheckBox

End Class
