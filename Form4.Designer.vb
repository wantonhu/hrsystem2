<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Panel2 = New Panel()
        lblconsultation = New Label()
        paneldashboard = New Panel()
        btnlogoutdb = New Button()
        btnpayrollcs = New Button()
        btnemployeecs = New Button()
        btndepartmentcs = New Button()
        btnconsultationcs = New Button()
        btndashboardcs = New Button()
        lblcons = New Label()
        pbcons = New PictureBox()
        Timer1 = New Timer(components)
        Panel1 = New Panel()
        timer = New Label()
        Panel3 = New Panel()
        DataGridView1 = New DataGridView()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        paneldashboard.SuspendLayout()
        CType(pbcons, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel3.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        Panel2.Location = New Point(324, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(10, 737)
        Panel2.TabIndex = 17
        ' 
        ' lblconsultation
        ' 
        lblconsultation.Font = New Font("Lucida Calligraphy", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblconsultation.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        lblconsultation.Location = New Point(254, 21)
        lblconsultation.Name = "lblconsultation"
        lblconsultation.Size = New Size(485, 73)
        lblconsultation.TabIndex = 2
        lblconsultation.Text = "Consultation"
        ' 
        ' paneldashboard
        ' 
        paneldashboard.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        paneldashboard.Controls.Add(btnlogoutdb)
        paneldashboard.Controls.Add(btnpayrollcs)
        paneldashboard.Controls.Add(btnemployeecs)
        paneldashboard.Controls.Add(btndepartmentcs)
        paneldashboard.Controls.Add(btnconsultationcs)
        paneldashboard.Controls.Add(btndashboardcs)
        paneldashboard.Controls.Add(lblcons)
        paneldashboard.Controls.Add(pbcons)
        paneldashboard.Location = New Point(-3, -2)
        paneldashboard.Name = "paneldashboard"
        paneldashboard.Size = New Size(334, 739)
        paneldashboard.TabIndex = 10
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
        ' btnpayrollcs
        ' 
        btnpayrollcs.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnpayrollcs.FlatStyle = FlatStyle.Flat
        btnpayrollcs.Font = New Font("Berlin Sans FB Demi", 18F, FontStyle.Bold)
        btnpayrollcs.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnpayrollcs.Location = New Point(0, 459)
        btnpayrollcs.Name = "btnpayrollcs"
        btnpayrollcs.Size = New Size(328, 47)
        btnpayrollcs.TabIndex = 13
        btnpayrollcs.Text = "PAYROLL"
        btnpayrollcs.TextAlign = ContentAlignment.MiddleLeft
        btnpayrollcs.UseVisualStyleBackColor = True
        ' 
        ' btnemployeecs
        ' 
        btnemployeecs.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnemployeecs.FlatStyle = FlatStyle.Flat
        btnemployeecs.Font = New Font("Berlin Sans FB Demi", 18F, FontStyle.Bold)
        btnemployeecs.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnemployeecs.Location = New Point(3, 400)
        btnemployeecs.Name = "btnemployeecs"
        btnemployeecs.Size = New Size(328, 47)
        btnemployeecs.TabIndex = 12
        btnemployeecs.Text = "EMPLOYEE"
        btnemployeecs.TextAlign = ContentAlignment.MiddleLeft
        btnemployeecs.UseVisualStyleBackColor = True
        ' 
        ' btndepartmentcs
        ' 
        btndepartmentcs.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btndepartmentcs.FlatStyle = FlatStyle.Flat
        btndepartmentcs.Font = New Font("Berlin Sans FB Demi", 18F, FontStyle.Bold)
        btndepartmentcs.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btndepartmentcs.Location = New Point(0, 345)
        btndepartmentcs.Name = "btndepartmentcs"
        btndepartmentcs.Size = New Size(328, 47)
        btndepartmentcs.TabIndex = 11
        btndepartmentcs.Text = "DEPARTMENT"
        btndepartmentcs.TextAlign = ContentAlignment.MiddleLeft
        btndepartmentcs.UseVisualStyleBackColor = True
        ' 
        ' btnconsultationcs
        ' 
        btnconsultationcs.BackColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btnconsultationcs.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnconsultationcs.FlatStyle = FlatStyle.Flat
        btnconsultationcs.Font = New Font("Berlin Sans FB Demi", 18F, FontStyle.Bold)
        btnconsultationcs.ForeColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btnconsultationcs.Location = New Point(0, 291)
        btnconsultationcs.Name = "btnconsultationcs"
        btnconsultationcs.Size = New Size(328, 47)
        btnconsultationcs.TabIndex = 10
        btnconsultationcs.Text = "CONSULTATION"
        btnconsultationcs.TextAlign = ContentAlignment.MiddleLeft
        btnconsultationcs.UseVisualStyleBackColor = False
        ' 
        ' btndashboardcs
        ' 
        btndashboardcs.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btndashboardcs.FlatAppearance.BorderColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        btndashboardcs.FlatStyle = FlatStyle.Flat
        btndashboardcs.Font = New Font("Berlin Sans FB Demi", 18F, FontStyle.Bold)
        btndashboardcs.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        btndashboardcs.Location = New Point(0, 238)
        btndashboardcs.Name = "btndashboardcs"
        btndashboardcs.Size = New Size(328, 47)
        btndashboardcs.TabIndex = 9
        btndashboardcs.Text = "DASHBOARD"
        btndashboardcs.TextAlign = ContentAlignment.MiddleLeft
        btndashboardcs.UseVisualStyleBackColor = False
        ' 
        ' lblcons
        ' 
        lblcons.Font = New Font("Lucida Calligraphy", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblcons.ForeColor = Color.FromArgb(CByte(17), CByte(63), CByte(103))
        lblcons.Location = New Point(3, 21)
        lblcons.Name = "lblcons"
        lblcons.Size = New Size(318, 41)
        lblcons.TabIndex = 1
        lblcons.Text = "Aska Medika Hospital"
        lblcons.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pbcons
        ' 
        pbcons.Image = My.Resources.Resources.download
        pbcons.Location = New Point(98, 80)
        pbcons.Name = "pbcons"
        pbcons.Size = New Size(119, 116)
        pbcons.SizeMode = PictureBoxSizeMode.Zoom
        pbcons.TabIndex = 0
        pbcons.TabStop = False
        ' 
        ' Timer1
        ' 
        Timer1.Enabled = True
        Timer1.Interval = 1000
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(185), CByte(229), CByte(232))
        Panel1.Controls.Add(lblconsultation)
        Panel1.Location = New Point(325, -2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(918, 108)
        Panel1.TabIndex = 16
        ' 
        ' timer
        ' 
        timer.Font = New Font("Berlin Sans FB Demi", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        timer.ForeColor = Color.FromArgb(CByte(74), CByte(98), CByte(138))
        timer.Location = New Point(604, -19)
        timer.Name = "timer"
        timer.Size = New Size(225, 33)
        timer.TabIndex = 11
        ' 
        ' Panel3
        ' 
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(Label3)
        Panel3.Controls.Add(Label2)
        Panel3.Controls.Add(Label1)
        Panel3.Controls.Add(timer)
        Panel3.Location = New Point(387, 139)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(799, 197)
        Panel3.TabIndex = 18
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(387, 416)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(799, 295)
        DataGridView1.TabIndex = 19
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(29, 23)
        Label1.Name = "Label1"
        Label1.Size = New Size(53, 20)
        Label1.TabIndex = 12
        Label1.Text = "Label1"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(29, 66)
        Label2.Name = "Label2"
        Label2.Size = New Size(53, 20)
        Label2.TabIndex = 13
        Label2.Text = "Label2"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(29, 106)
        Label3.Name = "Label3"
        Label3.Size = New Size(53, 20)
        Label3.TabIndex = 14
        Label3.Text = "Label3"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(29, 150)
        Label4.Name = "Label4"
        Label4.Size = New Size(53, 20)
        Label4.TabIndex = 15
        Label4.Text = "Label4"
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1241, 734)
        Controls.Add(DataGridView1)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(paneldashboard)
        Controls.Add(Panel1)
        Name = "Form4"
        Text = "Form4"
        paneldashboard.ResumeLayout(False)
        CType(pbcons, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblconsultation As Label
    Friend WithEvents paneldashboard As Panel
    Friend WithEvents btnlogoutdb As Button
    Friend WithEvents btnpayrollcs As Button
    Friend WithEvents btnemployeecs As Button
    Friend WithEvents btndepartmentcs As Button
    Friend WithEvents btnconsultationcs As Button
    Friend WithEvents btndashboardcs As Button
    Friend WithEvents lblcons As Label
    Friend WithEvents pbcons As PictureBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Panel1 As Panel
    Friend WithEvents timer As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridView1 As DataGridView
End Class
