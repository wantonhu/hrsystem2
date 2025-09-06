Imports MySql.Data.MySqlClient

Module DBConnection
    ' 🔹 Put your actual database details here
    Public connStr As String = "server=localhost;userid=root;password=root123;database=aska_db;"

    ' 🔹 Function to get a new connection
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connStr)
    End Function
End Module