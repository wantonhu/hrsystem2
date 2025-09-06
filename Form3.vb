
Imports System.Diagnostics.Eventing
Imports MySql.Data.MySqlClient
Public Class Form3
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim connStr As MySqlConnection = DBConnection.GetConnection()
        connStr.Open()

        Dim sqlTotalEmp As String = "SELECT COUNT(*) FROM employees"
        Dim cmdEmp As New MySqlCommand(sqlTotalEmp, connStr)
        Dim totalEmployees As Integer = Convert.ToInt32(cmdEmp.ExecuteScalar())
        lbltotalemp.Text = "Total Employees: " & totalEmployees

        Dim sqlPresent As String = "SELECT COUNT(*) 
                                    FROM attendance 
                                    WHERE Date = CURDATE() AND Status = 'Present'"

        Dim cmdPresent As New MySqlCommand(sqlPresent, connStr)
        Dim totalPresent As Integer = Convert.ToInt32(cmdPresent.ExecuteScalar())
        lblpresentemp.Text = "Present Today: " & totalPresent

        Dim sqlDept As String = "
            Select d.DepartmentName,
            SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END) AS PresentCount,
                   SUM(CASE WHEN a.Status = 'Absent' THEN 1 ELSE 0 END) AS AbsentCount,
                   SUM(CASE WHEN a.Status = 'Late' THEN 1 ELSE 0 END) AS LateCount
            FROM employees e
            INNER JOIN departments d ON e.DepartmentID = d.DepartmentID
            LEFT JOIN attendance a ON e.EmployeeID = a.EmployeeID AND a.Date = CURDATE()
            GROUP BY d.DepartmentName"



        Dim cmdDept As New MySqlCommand(sqlDept, connStr)
        Dim reader As MySqlDataReader = cmdDept.ExecuteReader()
        While reader.Read()
            Dim deptName As String = reader("DepartmentName").ToString()
            Dim present As Integer = Convert.ToInt32(reader("PresentCount"))
            Dim absent As Integer = Convert.ToInt32(reader("AbsentCount"))
            Dim late As Integer = Convert.ToInt32(reader("LateCount"))

            If deptName = "Cardiology" Then
                lblpresentcar.Text = "Present: " & present
                lblabsentcar.Text = "Absent: " & absent
                lbllatecar.Text = "Late: " & late
            ElseIf deptName = "Pediatrics" Then
                lblpresentped.Text = "Present: " & present
                lblabsentped.Text = "Absent: " & absent
                lbllateped.Text = "Late: " & late
            End If
        End While

        reader.Close()
        connStr.Close()


        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        timer.Text = DateTime.Now.ToString("hh:mm:ss tt")
    End Sub

    Private Sub btnrefreshdb_Click(sender As Object, e As EventArgs) Handles btnrefreshdb.Click
        Dim connStr As MySqlConnection = DBConnection.GetConnection()
        connStr.Open()

        Using cmdEmp As New MySqlCommand("SELECT COUNT(*) FROM employees;", connStr)
            lbltotalemp.Text = "Total Employees: " & Convert.ToInt32(cmdEmp.ExecuteScalar()).ToString()
        End Using

        Using cmdPresent As New MySqlCommand("SELECT COUNT(*) FROM attendance WHERE `Date` = CURDATE() AND Status = 'Present';", connStr)
            lblpresentemp.Text = "Present Today: " & Convert.ToInt32(cmdPresent.ExecuteScalar()).ToString()
        End Using

        Dim sqlDept As String =
           "SELECT d.DepartmentName, " &
           " COALESCE(SUM(CASE WHEN a.Status='Present' THEN 1 ELSE 0 END),0) AS PresentCount, " &
           " COALESCE(SUM(CASE WHEN a.Status='Absent'  THEN 1 ELSE 0 END),0) AS AbsentCount, " &
           " COALESCE(SUM(CASE WHEN a.Status='Late'    THEN 1 ELSE 0 END),0) AS LateCount " &
           "FROM departments d " &
           "LEFT JOIN employees e ON e.DepartmentID = d.DepartmentID " &
           "LEFT JOIN attendance a ON a.EmployeeID = e.EmployeeID AND a.`Date` = CURDATE() " &
           "GROUP BY d.DepartmentName;"


        Using cmdDept As New MySqlCommand(sqlDept, connStr)
            Using rdr As MySqlDataReader = cmdDept.ExecuteReader()
                ' reset labels
                lblpresentcar.Text = "Present: 0" : lblabsentcar.Text = "Absent: 0" : lbllatecar.Text = "Late: 0"
                lblpresentped.Text = "Present: 0" : lblabsentped.Text = "Absent: 0" : lbllateped.Text = "Late: 0"

                While rdr.Read()
                    Dim deptName As String = rdr("DepartmentName").ToString()
                    Dim present As Integer = Convert.ToInt32(rdr("PresentCount"))
                    Dim absent As Integer = Convert.ToInt32(rdr("AbsentCount"))
                    Dim late As Integer = Convert.ToInt32(rdr("LateCount"))

                    If deptName.Equals("Cardiology", StringComparison.OrdinalIgnoreCase) Then
                        lblpresentcar.Text = "Present: " & present
                        lblabsentcar.Text = "Absent: " & absent
                        lbllatecar.Text = "Late: " & late
                    ElseIf deptName.Equals("Pediatrics", StringComparison.OrdinalIgnoreCase) Then
                        lblpresentped.Text = "Present: " & present
                        lblabsentped.Text = "Absent: " & absent
                        lbllateped.Text = "Late: " & late
                    End If
                End While
            End Using
        End Using
    End Sub
End Class