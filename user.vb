Imports Microsoft.Data.SqlClient
Imports System.Data

Public Class user

    Private connectionString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=LibraryDB;"

    Private Sub user_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CreateUserTables()
        SetTabOrder() ' Set tab order here

        ' Configure DataGridView
        DataGridView1.AutoGenerateColumns = True
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.ReadOnly = True
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.MultiSelect = False

        ' Set ScrollBars to both
        DataGridView1.ScrollBars = ScrollBars.Both

        ' Load data into DataGridView
        LoadUserData()

        ' Anchor to all sides and set height based on the form
        DataGridView1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        DataGridView1.Height = Me.ClientSize.Height - btn_add.Height - 50

        Timer1.Interval = 1000000
        Timer1.Start()
    End Sub

    '===========================================================
    ' SET TAB ORDER
    '===========================================================
    Private Sub SetTabOrder()
        ' Set logical tab order - typically left to right, top to bottom
        ' Adjust these based on your actual control names and desired order

        ' Example tab order - modify according to your form layout:
        ' firstName_txt.TabIndex = 0
        ' middleName_txt.TabIndex = 1
        ' lastName_txt.TabIndex = 2
        ' program_txt.TabIndex = 3
        ' department_txt.TabIndex = 4
        ' age_txt.TabIndex = 5
        ' yearLevel_txt.TabIndex = 6
        ' btn_add.TabIndex = 7
        ' DataGridView1.TabIndex = 8

        ' If you have search/find buttons, place them appropriately

        ' Optional: If you don't want DataGridView to get focus via Tab key
        ' DataGridView1.TabStop = False
    End Sub

    '===========================================================
    ' CREATE DATABASE + TABLES
    '===========================================================
    Private Sub CreateUserTables()
        Try
            ' Create Database If Needed
            Using connection As New SqlConnection("Server=(localdb)\MSSQLLocalDB;Integrated Security=true;")
                connection.Open()

                Dim createDb As String =
                "IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'LibraryDB') 
                 CREATE DATABASE LibraryDB;"

                Using cmd As New SqlCommand(createDb, connection)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Create Tables Inside LibraryDB
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                ' MAIN USER TABLE
                Dim createTable As String =
                "IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='user_log' AND xtype='U')
                 CREATE TABLE dbo.user_log (
                    Student_ID INT IDENTITY(20254240, 1) PRIMARY KEY,
                    FirstName NVARCHAR(100) NOT NULL,
                    MiddleName NVARCHAR(100),
                    LastName NVARCHAR(100) NOT NULL,
                    Program NVARCHAR(100),
                    Department NVARCHAR(100),
                    Age INT,
                    YearLevel NVARCHAR(50),
                    DateAdded DATETIME DEFAULT GETDATE()
                );"

                Using cmd As New SqlCommand(createTable, connection)
                    cmd.ExecuteNonQuery()
                End Using

                ' LOGIN TABLE
                Dim createStudentTable As String =
                "IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Student' AND xtype='U')
                 CREATE TABLE dbo.Student (
                    StudentID INT PRIMARY KEY,
                    Password NVARCHAR(100) DEFAULT '123',
                    FirstName NVARCHAR(100),
                    LastName NVARCHAR(100),
                    DateAdded DATETIME DEFAULT GETDATE()
                );"

                Using cmd As New SqlCommand(createStudentTable, connection)
                    cmd.ExecuteNonQuery()
                End Using

                ' Insert Sample Data (IF EMPTY)
                Dim insertData As String =
                "IF NOT EXISTS (SELECT * FROM dbo.user_log)
                 INSERT INTO dbo.user_log (FirstName, MiddleName, LastName, Program, Department, Age, YearLevel) VALUES
                 ('John', 'Michael', 'Doe', 'Computer Science', 'Engineering', 20, '2nd Year'),
                 ('Jane', 'Marie', 'Smith', 'Business Administration', 'Business', 19, '1st Year'),
                 ('Mike', 'Robert', 'Johnson', 'Psychology', 'Social Sciences', 21, '3rd Year');"

                Using cmd As New SqlCommand(insertData, connection)
                    cmd.ExecuteNonQuery()
                End Using

                Dim insertStudentData As String =
                "IF NOT EXISTS (SELECT * FROM dbo.Student)
                 INSERT INTO dbo.Student (StudentID, Password, FirstName, LastName) VALUES
                 (2024001, '123', 'John', 'Doe'),
                 (2024002, '123', 'Jane', 'Smith'),
                 (2024003, '123', 'Mike', 'Johnson');"

                Using cmd As New SqlCommand(insertStudentData, connection)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error creating user tables: " & ex.Message)
        End Try
    End Sub

    '===========================================================
    ' LOAD USER DATA
    '===========================================================
    Private Sub LoadUserData()
        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter(
            "SELECT Student_ID, FirstName, MiddleName, LastName, Program, Department, Age, YearLevel, DateAdded 
             FROM dbo.user_log ORDER BY Student_ID", connection)

                    Dim table As New DataTable()
                    adapter.Fill(table)

                    DataGridView1.DataSource = table

                    ' Disable auto-sizing so horizontal scroll bar works
                    DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
                    DataGridView1.ScrollBars = ScrollBars.Both

                    ' Manually set column widths for better visibility
                    DataGridView1.Columns("Student_ID").Width = 120
                    DataGridView1.Columns("FirstName").Width = 120
                    DataGridView1.Columns("MiddleName").Width = 120
                    DataGridView1.Columns("LastName").Width = 120
                    DataGridView1.Columns("Program").Width = 200
                    DataGridView1.Columns("Department").Width = 200
                    DataGridView1.Columns("Age").Width = 80
                    DataGridView1.Columns("YearLevel").Width = 150
                    DataGridView1.Columns("DateAdded").Width = 150

                    ' Ensure combined width of columns exceeds the DataGridView width
                    Dim totalWidth As Integer = 0
                    For Each column As DataGridViewColumn In DataGridView1.Columns
                        totalWidth += column.Width
                    Next

                    ' If combined column width exceeds DataGridView width, the horizontal scroll will appear
                    If totalWidth > DataGridView1.Width Then
                        DataGridView1.ScrollBars = ScrollBars.Both
                    Else
                        DataGridView1.ScrollBars = ScrollBars.Vertical
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading user data: " & ex.Message)
        End Try
    End Sub

    '===========================================================
    ' ADD USER
    '===========================================================
    Private Sub btn_add_Click(sender As Object, e As EventArgs) Handles btn_add.Click

        ' Validation
        If firstName_txt.Text = "" Or lastName_txt.Text = "" Then
            MessageBox.Show("Please fill all required fields.")
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                ' Insert Into dbo.user_log (Student_ID auto-generates, DateAdded defaults to GETDATE())
                Dim query As String =
                    "INSERT INTO dbo.user_log 
                    (FirstName, MiddleName, LastName, Program, Department, Age, YearLevel)
                    VALUES (@FirstName, @MiddleName, @LastName, @Program, @Department, @Age, @YearLevel);
                    SELECT SCOPE_IDENTITY();"

                Dim generatedID As Integer
                Using cmd As New SqlCommand(query, connection)
                    cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar).Value = firstName_txt.Text
                    cmd.Parameters.Add("@MiddleName", SqlDbType.NVarChar).Value =
                        If(middleName_txt.Text = "", DBNull.Value, middleName_txt.Text)
                    cmd.Parameters.Add("@LastName", SqlDbType.NVarChar).Value = lastName_txt.Text
                    cmd.Parameters.Add("@Program", SqlDbType.NVarChar).Value =
                        If(program_txt.Text = "", DBNull.Value, program_txt.Text)
                    cmd.Parameters.Add("@Department", SqlDbType.NVarChar).Value =
                        If(department_txt.Text = "", DBNull.Value, department_txt.Text)
                    cmd.Parameters.Add("@Age", SqlDbType.Int).Value =
                        If(age_txt.Text = "", DBNull.Value, Convert.ToInt32(age_txt.Text))
                    cmd.Parameters.Add("@YearLevel", SqlDbType.NVarChar).Value =
                        If(yearLevel_txt.Text = "", DBNull.Value, yearLevel_txt.Text)

                    ' Get the generated Student_ID
                    generatedID = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                ' Insert into dbo.Student login table
                Dim loginQuery As String =
                    "INSERT INTO dbo.Student (StudentID, Password, FirstName, LastName)
                     VALUES (@StudentID, @Password, @FirstName, @LastName)"

                Using cmdLogin As New SqlCommand(loginQuery, connection)
                    cmdLogin.Parameters.Add("@StudentID", SqlDbType.Int).Value = generatedID
                    cmdLogin.Parameters.Add("@Password", SqlDbType.NVarChar).Value = "123"
                    cmdLogin.Parameters.Add("@FirstName", SqlDbType.NVarChar).Value = firstName_txt.Text
                    cmdLogin.Parameters.Add("@LastName", SqlDbType.NVarChar).Value = lastName_txt.Text
                    cmdLogin.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("User added successfully! Default password = 123")
            ClearFields()
            LoadUserData()

        Catch ex As SqlException
            If ex.Number = 2627 Then
                MessageBox.Show("Student ID already exists.")
            Else
                MessageBox.Show("Error adding user: " & ex.Message)
            End If
        End Try
    End Sub

    '===========================================================
    ' UPDATE USER
    '===========================================================
    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a user from the table to update.")
            Return
        End If

        If firstName_txt.Text = "" Or lastName_txt.Text = "" Then
            MessageBox.Show("Please fill all required fields.")
            Return
        End If

        Try
            Dim selectedStudentID As Integer = Convert.ToInt32(DataGridView1.CurrentRow.Cells("Student_ID").Value)

            Using connection As New SqlConnection(connectionString)
                connection.Open()

                ' Update user_log table
                Dim query As String = "UPDATE dbo.user_log SET 
                    FirstName = @FirstName, 
                    MiddleName = @MiddleName, 
                    LastName = @LastName, 
                    Program = @Program, 
                    Department = @Department, 
                    Age = @Age, 
                    YearLevel = @YearLevel 
                    WHERE Student_ID = @StudentID"

                Using cmd As New SqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@StudentID", selectedStudentID)
                    cmd.Parameters.AddWithValue("@FirstName", firstName_txt.Text)
                    cmd.Parameters.AddWithValue("@MiddleName", If(middleName_txt.Text = "", DBNull.Value, middleName_txt.Text))
                    cmd.Parameters.AddWithValue("@LastName", lastName_txt.Text)
                    cmd.Parameters.AddWithValue("@Program", If(program_txt.Text = "", DBNull.Value, program_txt.Text))
                    cmd.Parameters.AddWithValue("@Department", If(department_txt.Text = "", DBNull.Value, department_txt.Text))
                    cmd.Parameters.AddWithValue("@Age", If(age_txt.Text = "", DBNull.Value, Convert.ToInt32(age_txt.Text)))
                    cmd.Parameters.AddWithValue("@YearLevel", If(yearLevel_txt.Text = "", DBNull.Value, yearLevel_txt.Text))

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        ' Update Student table
                        Dim updateStudentQuery As String = "UPDATE dbo.Student SET 
                            FirstName = @FirstName, 
                            LastName = @LastName 
                            WHERE StudentID = @StudentID"

                        Using cmdStudent As New SqlCommand(updateStudentQuery, connection)
                            cmdStudent.Parameters.AddWithValue("@StudentID", selectedStudentID)
                            cmdStudent.Parameters.AddWithValue("@FirstName", firstName_txt.Text)
                            cmdStudent.Parameters.AddWithValue("@LastName", lastName_txt.Text)
                            cmdStudent.ExecuteNonQuery()
                        End Using

                        MessageBox.Show("User updated successfully!")
                    Else
                        MessageBox.Show("No user found!")
                    End If
                End Using
            End Using

            ClearFields()
            LoadUserData()

        Catch ex As Exception
            MessageBox.Show("Error updating user: " & ex.Message)
        End Try
    End Sub

    '===========================================================
    ' DELETE USER
    '===========================================================
    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a user from the table to delete.")
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            Try
                Dim selectedStudentID As Integer = Convert.ToInt32(DataGridView1.CurrentRow.Cells("Student_ID").Value)

                Using connection As New SqlConnection(connectionString)
                    connection.Open()

                    ' Delete from Student table first
                    Dim deleteStudentQuery As String = "DELETE FROM dbo.Student WHERE StudentID = @StudentID"
                    Using cmdStudent As New SqlCommand(deleteStudentQuery, connection)
                        cmdStudent.Parameters.AddWithValue("@StudentID", selectedStudentID)
                        cmdStudent.ExecuteNonQuery()
                    End Using

                    ' Delete from user_log table
                    Dim deleteQuery As String = "DELETE FROM dbo.user_log WHERE Student_ID = @StudentID"
                    Using cmd As New SqlCommand(deleteQuery, connection)
                        cmd.Parameters.AddWithValue("@StudentID", selectedStudentID)
                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                        If rowsAffected > 0 Then
                            MessageBox.Show("User deleted successfully!")
                        Else
                            MessageBox.Show("No user found!")
                        End If
                    End Using
                End Using

                ClearFields()
                LoadUserData()

            Catch ex As Exception
                MessageBox.Show("Error deleting user: " & ex.Message)
            End Try
        End If
    End Sub

    '===========================================================
    ' FIND USER
    '===========================================================
    Private Sub btn_find_Click(sender As Object, e As EventArgs) Handles btn_find.Click
        If firstName_txt.Text = "" And lastName_txt.Text = "" Then
            MessageBox.Show("Please enter first name or last name to search.")
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim query As String = "SELECT * FROM dbo.user_log WHERE FirstName LIKE @FirstName OR LastName LIKE @LastName"
                Using cmd As New SqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@FirstName", "%" & firstName_txt.Text & "%")
                    cmd.Parameters.AddWithValue("@LastName", "%" & lastName_txt.Text & "%")

                    Using adapter As New SqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)

                        If table.Rows.Count > 0 Then
                            ' Display found users in DataGridView
                            DataGridView1.DataSource = table

                            ' AUTO-POPULATE THE FIELDS with the first found user's credentials
                            Dim row As DataRow = table.Rows(0)
                            firstName_txt.Text = row("FirstName").ToString()
                            middleName_txt.Text = If(row("MiddleName") Is DBNull.Value, "", row("MiddleName").ToString())
                            lastName_txt.Text = row("LastName").ToString()
                            program_txt.Text = If(row("Program") Is DBNull.Value, "", row("Program").ToString())
                            department_txt.Text = If(row("Department") Is DBNull.Value, "", row("Department").ToString())
                            age_txt.Text = If(row("Age") Is DBNull.Value, "", row("Age").ToString())
                            yearLevel_txt.Text = If(row("YearLevel") Is DBNull.Value, "", row("YearLevel").ToString())

                            MessageBox.Show("User found! All fields populated with first result.")
                        Else
                            MessageBox.Show("No user found with that name!")
                            ClearFields()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error searching for user: " & ex.Message)
        End Try
    End Sub

    '===========================================================
    ' CLEAR FIELDS
    '===========================================================
    Private Sub btn_clear_Click(sender As Object, e As EventArgs) Handles btn_clear.Click
        ClearFields()
    End Sub

    '===========================================================
    ' REFRESH DATA
    '===========================================================
    Private Sub btn_refresh_Click(sender As Object, e As EventArgs) Handles btn_refresh.Click
        LoadUserData()
        ClearFields()
        MessageBox.Show("Data refreshed!")
    End Sub

    '===========================================================
    ' OTHER FUNCTIONS
    '===========================================================
    Private Sub ClearFields()
        firstName_txt.Clear()
        middleName_txt.Clear()
        lastName_txt.Clear()
        program_txt.Clear()
        department_txt.Clear()
        age_txt.Clear()
        yearLevel_txt.Clear()
    End Sub

    ' Timer tick handler to refresh data every 5 seconds
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        LoadUserData()
    End Sub

    ' Populate fields when DataGridView row is clicked
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            firstName_txt.Text = row.Cells("FirstName").Value.ToString()
            middleName_txt.Text = If(row.Cells("MiddleName").Value Is DBNull.Value, "", row.Cells("MiddleName").Value.ToString())
            lastName_txt.Text = row.Cells("LastName").Value.ToString()
            program_txt.Text = If(row.Cells("Program").Value Is DBNull.Value, "", row.Cells("Program").Value.ToString())
            department_txt.Text = If(row.Cells("Department").Value Is DBNull.Value, "", row.Cells("Department").Value.ToString())
            age_txt.Text = If(row.Cells("Age").Value Is DBNull.Value, "", row.Cells("Age").Value.ToString())
            yearLevel_txt.Text = If(row.Cells("YearLevel").Value Is DBNull.Value, "", row.Cells("YearLevel").Value.ToString())
        End If
    End Sub

End Class