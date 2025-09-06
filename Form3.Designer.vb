<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        paneldashboard = New Panel()
        btnlogoutdb = New Button()
        btnpayrolldb = New Button()
        btnemployeedb = New Button()
        btndepartmentdb = New Button()
        btnconsultationdb = New Button()
        btndashboarddb = New Button()
        lbldash = New Label()
        PictureBox1 = New PictureBox()
        Panel2 = New Panel()
        Timer1 = New Timer(components)
        timer = New Label()
        lbldashboard = New Label()
        paneldep1 = New Panel()
        lblpresentcar = New Label()
        lbllatecar = New Label()
        lblabsentcar = New Label()
        Label3 = New Label()
        paneldep2 = New Panel()
        lblpresentped = New Label()
        Label4 = New Label()
        lbllateped = New Label()
        lblabsentped = New Label()
        lbltotalemp = New Label()
        lblpresentemp = New Label()
        Panel1 = New Panel()
        btnrefreshdb = New Button()
        paneldashboard.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        paneldep1.SuspendLayout()
        paneldep2.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' paneldashboard
        ' 
        paneldashboard.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        paneldashboard.Controls.Add(btnlogoutdb)
        paneldashboard.Controls.Add(btnpayrolldb)
        paneldashboard.Controls.Add(btnemployeedb)
        paneldashboard.Controls.Add(btndepartmentdb)
        paneldashboard.Controls.Add(btnconsultationdb)
        paneldashboard.Controls.Add(btndashboarddb)
        paneldashboard.Controls.Add(lbldash)
        paneldashboard.Controls.Add(PictureBox1)
        paneldashboard.Location = New Point(-3, -2)
        paneldashboard.Name = "paneldashboard"
        paneldashboard.Size = New Size(334, 739)
        paneldashboard.TabIndex = 0
        ' 
        ' btnlogoutdb
        ' 
        btnlogoutdb.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnlogoutdb.FlatStyle = FlatStyle.Flat
        btnlogoutdb.Font = New Font("Berlin Sans FB Demi", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnlogoutdb.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnlogoutdb.Location = New Point(0, 689)
        btnlogoutdb.Name = "btnlogoutdb"
        btnlogoutdb.Size = New Size(328, 47)
        btnlogoutdb.TabIndex = 14
        btnlogoutdb.Text = "LOG OUT"
        btnlogoutdb.TextAlign = ContentAlignment.MiddleLeft
        btnlogoutdb.UseVisualStyleBackColor = True
        ' 
        ' btnpayrolldb
        ' 
        btnpayrolldb.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnpayrolldb.FlatStyle = FlatStyle.Flat
        btnpayrolldb.Font = New Font("Berlin Sans FB Demi", 18F, FontStyle.Bold)
        btnpayrolldb.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnpayrolldb.Location = New Point(0, 459)
        btnpayrolldb.Name = "btnpayrolldb"
        btnpayrolldb.Size = New Size(328, 47)
        btnpayrolldb.TabIndex = 13
        btnpayrolldb.Text = "PAYROLL"
        btnpayrolldb.TextAlign = ContentAlignment.MiddleLeft
        btnpayrolldb.UseVisualStyleBackColor = True
        ' 
        ' btnemployeedb
        ' 
        btnemployeedb.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnemployeedb.FlatStyle = FlatStyle.Flat
        btnemployeedb.Font = New Font("Berlin Sans FB Demi", 18F, FontStyle.Bold)
        btnemployeedb.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnemployeedb.Location = New Point(3, 400)
        btnemployeedb.Name = "btnemployeedb"
        btnemployeedb.Size = New Size(328, 47)
        btnemployeedb.TabIndex = 12
        btnemployeedb.Text = "EMPLOYEE"
        btnemployeedb.TextAlign = ContentAlignment.MiddleLeft
        btnemployeedb.UseVisualStyleBackColor = True
        ' 
        ' btndepartmentdb
        ' 
        btndepartmentdb.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btndepartmentdb.FlatStyle = FlatStyle.Flat
        btndepartmentdb.Font = New Font("Berlin Sans FB Demi", 18F, FontStyle.Bold)
        btndepartmentdb.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btndepartmentdb.Location = New Point(0, 345)
        btndepartmentdb.Name = "btndepartmentdb"
        btndepartmentdb.Size = New Size(328, 47)
        btndepartmentdb.TabIndex = 11
        btndepartmentdb.Text = "DEPARTMENT"
        btndepartmentdb.TextAlign = ContentAlignment.MiddleLeft
        btndepartmentdb.UseVisualStyleBackColor = True
        ' 
        ' btnconsultationdb
        ' 
        btnconsultationdb.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnconsultationdb.FlatStyle = FlatStyle.Flat
        btnconsultationdb.Font = New Font("Berlin Sans FB Demi", 18F, FontStyle.Bold)
        btnconsultationdb.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnconsultationdb.Location = New Point(0, 291)
        btnconsultationdb.Name = "btnconsultationdb"
        btnconsultationdb.Size = New Size(328, 47)
        btnconsultationdb.TabIndex = 10
        btnconsultationdb.Text = "CONSULTATION"
        btnconsultationdb.TextAlign = ContentAlignment.MiddleLeft
        btnconsultationdb.UseVisualStyleBackColor = True
        ' 
        ' btndashboarddb
        ' 
        btndashboarddb.BackColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btndashboarddb.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btndashboarddb.FlatStyle = FlatStyle.Flat
        btndashboarddb.Font = New Font("Berlin Sans FB Demi", 18F, FontStyle.Bold)
        btndashboarddb.ForeColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btndashboarddb.Location = New Point(0, 238)
        btndashboarddb.Name = "btndashboarddb"
        btndashboarddb.Size = New Size(328, 47)
        btndashboarddb.TabIndex = 9
        btndashboarddb.Text = "DASHBOARD"
        btndashboarddb.TextAlign = ContentAlignment.MiddleLeft
        btndashboarddb.UseVisualStyleBackColor = False
        ' 
        ' lbldash
        ' 
        lbldash.Font = New Font("Lucida Calligraphy", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbldash.ForeColor = Color.FromArgb(CByte(17), CByte(63), CByte(103))
        lbldash.Location = New Point(3, 21)
        lbldash.Name = "lbldash"
        lbldash.Size = New Size(318, 41)
        lbldash.TabIndex = 1
        lbldash.Text = "Aska Medika Hospital"
        lbldash.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.download
        PictureBox1.Location = New Point(98, 80)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(119, 116)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        Panel2.Location = New Point(324, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(10, 737)
        Panel2.TabIndex = 8
        ' 
        ' Timer1
        ' 
        Timer1.Enabled = True
        Timer1.Interval = 1000
        ' 
        ' timer
        ' 
        timer.Font = New Font("Berlin Sans FB Demi", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        timer.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        timer.Location = New Point(428, 140)
        timer.Name = "timer"
        timer.Size = New Size(225, 33)
        timer.TabIndex = 1
        ' 
        ' lbldashboard
        ' 
        lbldashboard.Font = New Font("Lucida Calligraphy", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbldashboard.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        lbldashboard.Location = New Point(283, 21)
        lbldashboard.Name = "lbldashboard"
        lbldashboard.Size = New Size(412, 73)
        lbldashboard.TabIndex = 2
        lbldashboard.Text = "Dashboard"
        ' 
        ' paneldep1
        ' 
        paneldep1.BackColor = Color.FromArgb(CByte(205), CByte(232), CByte(229))
        paneldep1.BorderStyle = BorderStyle.Fixed3D
        paneldep1.Controls.Add(lblpresentcar)
        paneldep1.Controls.Add(lbllatecar)
        paneldep1.Controls.Add(lblabsentcar)
        paneldep1.Controls.Add(Label3)
        paneldep1.Font = New Font("Berlin Sans FB Demi", 22.2F, FontStyle.Bold)
        paneldep1.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        paneldep1.Location = New Point(417, 367)
        paneldep1.Name = "paneldep1"
        paneldep1.Size = New Size(298, 253)
        paneldep1.TabIndex = 3
        ' 
        ' lblpresentcar
        ' 
        lblpresentcar.AutoSize = True
        lblpresentcar.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblpresentcar.Location = New Point(23, 170)
        lblpresentcar.Name = "lblpresentcar"
        lblpresentcar.Size = New Size(94, 26)
        lblpresentcar.TabIndex = 9
        lblpresentcar.Text = "Present: "
        ' 
        ' lbllatecar
        ' 
        lbllatecar.AutoSize = True
        lbllatecar.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbllatecar.Location = New Point(23, 128)
        lbllatecar.Name = "lbllatecar"
        lbllatecar.Size = New Size(67, 26)
        lbllatecar.TabIndex = 8
        lbllatecar.Text = "Late: "
        ' 
        ' lblabsentcar
        ' 
        lblabsentcar.AutoSize = True
        lblabsentcar.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblabsentcar.Location = New Point(23, 88)
        lblabsentcar.Name = "lblabsentcar"
        lblabsentcar.Size = New Size(95, 26)
        lblabsentcar.TabIndex = 7
        lblabsentcar.Text = "Absent:  "
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(48, 22)
        Label3.Name = "Label3"
        Label3.Size = New Size(201, 43)
        Label3.TabIndex = 6
        Label3.Text = "Cardiology"
        ' 
        ' paneldep2
        ' 
        paneldep2.BackColor = Color.FromArgb(CByte(205), CByte(232), CByte(229))
        paneldep2.BorderStyle = BorderStyle.Fixed3D
        paneldep2.Controls.Add(lblpresentped)
        paneldep2.Controls.Add(Label4)
        paneldep2.Controls.Add(lbllateped)
        paneldep2.Controls.Add(lblabsentped)
        paneldep2.Font = New Font("Berlin Sans FB Demi", 22.2F, FontStyle.Bold)
        paneldep2.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        paneldep2.Location = New Point(863, 367)
        paneldep2.Name = "paneldep2"
        paneldep2.Size = New Size(298, 253)
        paneldep2.TabIndex = 4
        ' 
        ' lblpresentped
        ' 
        lblpresentped.AutoSize = True
        lblpresentped.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblpresentped.Location = New Point(36, 170)
        lblpresentped.Name = "lblpresentped"
        lblpresentped.Size = New Size(94, 26)
        lblpresentped.TabIndex = 12
        lblpresentped.Text = "Present: "
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(63, 22)
        Label4.Name = "Label4"
        Label4.Size = New Size(182, 43)
        Label4.TabIndex = 7
        Label4.Text = "Pediatrics"
        ' 
        ' lbllateped
        ' 
        lbllateped.AutoSize = True
        lbllateped.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbllateped.Location = New Point(36, 128)
        lbllateped.Name = "lbllateped"
        lbllateped.Size = New Size(61, 26)
        lbllateped.TabIndex = 11
        lbllateped.Text = "Late:"
        ' 
        ' lblabsentped
        ' 
        lblabsentped.AutoSize = True
        lblabsentped.Font = New Font("Berlin Sans FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblabsentped.Location = New Point(36, 88)
        lblabsentped.Name = "lblabsentped"
        lblabsentped.Size = New Size(89, 26)
        lblabsentped.TabIndex = 10
        lblabsentped.Text = "Absent: "
        ' 
        ' lbltotalemp
        ' 
        lbltotalemp.Font = New Font("Berlin Sans FB Demi", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbltotalemp.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        lbltotalemp.Location = New Point(428, 191)
        lbltotalemp.Name = "lbltotalemp"
        lbltotalemp.Size = New Size(295, 37)
        lbltotalemp.TabIndex = 5
        lbltotalemp.Text = "Total Employees: "
        ' 
        ' lblpresentemp
        ' 
        lblpresentemp.Font = New Font("Berlin Sans FB Demi", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblpresentemp.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        lblpresentemp.Location = New Point(428, 263)
        lblpresentemp.Name = "lblpresentemp"
        lblpresentemp.Size = New Size(465, 46)
        lblpresentemp.TabIndex = 6
        lblpresentemp.Text = "Total Present Employees Today: "
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        Panel1.Controls.Add(lbldashboard)
        Panel1.Location = New Point(325, -2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(918, 108)
        Panel1.TabIndex = 7
        ' 
        ' btnrefreshdb
        ' 
        btnrefreshdb.BackColor = Color.FromArgb(CByte(205), CByte(232), CByte(229))
        btnrefreshdb.FlatAppearance.BorderColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnrefreshdb.FlatAppearance.BorderSize = 3
        btnrefreshdb.FlatStyle = FlatStyle.Flat
        btnrefreshdb.Font = New Font("Berlin Sans FB Demi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnrefreshdb.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnrefreshdb.Location = New Point(1032, 260)
        btnrefreshdb.Name = "btnrefreshdb"
        btnrefreshdb.Size = New Size(129, 39)
        btnrefreshdb.TabIndex = 9
        btnrefreshdb.Text = "Refresh"
        btnrefreshdb.UseVisualStyleBackColor = False
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(223), CByte(242), CByte(235))
        ClientSize = New Size(1241, 734)
        Controls.Add(btnrefreshdb)
        Controls.Add(Panel2)
        Controls.Add(paneldashboard)
        Controls.Add(Panel1)
        Controls.Add(timer)
        Controls.Add(lblpresentemp)
        Controls.Add(lbltotalemp)
        Controls.Add(paneldep2)
        Controls.Add(paneldep1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        MinimizeBox = False
        Name = "Form3"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Aska Medika Hospital"
        paneldashboard.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        paneldep1.ResumeLayout(False)
        paneldep1.PerformLayout()
        paneldep2.ResumeLayout(False)
        paneldep2.PerformLayout()
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents paneldashboard As Panel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents timer As Label
    Friend WithEvents lbldash As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lbldashboard As Label
    Friend WithEvents paneldep1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents paneldep2 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents lbltotalemp As Label
    Friend WithEvents lblpresentemp As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnlogoutdb As Button
    Friend WithEvents btnpayrolldb As Button
    Friend WithEvents btnemployeedb As Button
    Friend WithEvents btndepartmentdb As Button
    Friend WithEvents btnconsultationdb As Button
    Friend WithEvents btndashboarddb As Button
    Friend WithEvents lbllatecar As Label
    Friend WithEvents lblabsentcar As Label
    Friend WithEvents lblpresentcar As Label
    Friend WithEvents lblpresentped As Label
    Friend WithEvents lbllateped As Label
    Friend WithEvents lblabsentped As Label
    Friend WithEvents btnrefreshdb As Button
End Class
