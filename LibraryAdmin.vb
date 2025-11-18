Imports Microsoft.Data.SqlClient
Imports System.Data

Public Class LibraryAdmin

    Private connectionString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=LibraryDB;"


    ' -------------------------
    '  PANEL SWITCH SYSTEM
    ' -------------------------
    Sub switchPanel(ByVal panel As Form)
        Panel2.Controls.Clear()
        panel.TopLevel = False
        Panel2.Controls.Add(panel)
        panel.Show()
    End Sub


    ' -------------------------
    '  BUTTON HIGHLIGHT SYSTEM
    ' -------------------------
    Private Sub HighlightButton(active As Button)
        ' Reset all buttons inside Panel1
        For Each ctrl As Control In Panel1.Controls
            If TypeOf ctrl Is Button Then
                ctrl.BackColor = Color.FromArgb(230, 230, 230) ' normal color
                ctrl.ForeColor = Color.Black
            End If
        Next

        ' Apply highlight to selected button
        active.BackColor = Color.FromArgb(52, 152, 219) ' blue highlight
        active.ForeColor = Color.White
    End Sub



    ' -------------------------
    '  BUTTON CLICK HANDLERS
    ' -------------------------
    Private Sub btn_dashboard_Click(sender As Object, e As EventArgs) Handles btn_dashboard.Click
        HighlightButton(btn_dashboard)
        switchPanel(superadmin)
    End Sub

    Private Sub button_edit_Click(sender As Object, e As EventArgs) Handles button_edit.Click
        HighlightButton(button_edit)
        switchPanel(edit_book)
    End Sub

    Private Sub button_users_Click(sender As Object, e As EventArgs) Handles button_users.Click
        HighlightButton(button_users)
        switchPanel(user)
    End Sub

    Private Sub return_btn_Click(sender As Object, e As EventArgs) Handles return_btn.Click
        HighlightButton(return_btn)
        switchPanel(Form2)
    End Sub

    Private Sub borrow_btn_Click(sender As Object, e As EventArgs) Handles borrow_btn.Click
        HighlightButton(borrow_btn)
        switchPanel(Form1)
    End Sub

    Private Sub btn_logout_Click(sender As Object, e As EventArgs) Handles btn_logout.Click
        HighlightButton(btn_logout)
        Dim result = MessageBox.Show("Are you sure you want to logout?", "Logout",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Dim Burat As New login()
            Burat.Show()
            Me.Hide()

        End If
    End Sub



    ' -------------------------
    ' AUTO LOAD DEFAULT PANEL
    ' -------------------------
    Private Sub LibraryAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CreateDatabaseAndTables()
        LoadData()

        ' Highlight dashboard on start
        HighlightButton(btn_dashboard)
        switchPanel(superadmin)

        Timer1.Interval = 5000
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        LoadData()
    End Sub



    ' -------------------------
    ' DATABASE CREATION SYSTEM
    ' -------------------------
    Private Sub CreateDatabaseAndTables()
        Try
            ' Step 1: Create LibraryDB if missing
            Using connection As New SqlConnection("Server=(localdb)\MSSQLLocalDB;Integrated Security=true;")
                connection.Open()

                Dim createDb As String = "
                    IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'LibraryDB')
                    CREATE DATABASE LibraryDB;
                "

                Using cmd As New SqlCommand(createDb, connection)
                    cmd.ExecuteNonQuery()
                End Using
            End Using


            ' Step 2: Create tables if not exist
            Using connection As New SqlConnection(connectionString)
                connection.Open()


                ' user_log
                Dim createUserLogTable As String = "
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='user_log' AND xtype='U')
                    CREATE TABLE [user_log] (
                        Id INT PRIMARY KEY IDENTITY(1,1),
                        Student_ID INT,
                        program NVARCHAR(100),
                        department NVARCHAR(100)
                    );
                "
                Using cmd As New SqlCommand(createUserLogTable, connection)
                    cmd.ExecuteNonQuery()
                End Using


                ' books1
                Dim createBooksTable As String = "
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='books1' AND xtype='U')
                    CREATE TABLE books1 (
                        [Book Id] INT PRIMARY KEY IDENTITY(1,1),
                        [Title] NVARCHAR(100),
                        [Author] NVARCHAR(100),
                        [Genre] NVARCHAR(50),
                        [Date Added] DATE DEFAULT GETDATE()
                    );
                "
                Using cmd As New SqlCommand(createBooksTable, connection)
                    cmd.ExecuteNonQuery()
                End Using


                ' tbl_Inventory
                Dim createInventoryTable As String = "
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='tbl_Inventory' AND xtype='U')
                    CREATE TABLE tbl_Inventory (
                        BookID NVARCHAR(50) PRIMARY KEY,
                        Title NVARCHAR(255) NOT NULL,
                        Author NVARCHAR(255) NOT NULL,
                        Status NVARCHAR(20) NOT NULL DEFAULT 'Available'
                    );
                "
                Using cmd As New SqlCommand(createInventoryTable, connection)
                    cmd.ExecuteNonQuery()
                End Using


                ' tbl_BorrowedBooks
                Dim createBorrowedTable As String = "
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='tbl_BorrowedBooks' AND xtype='U')
                    CREATE TABLE tbl_BorrowedBooks (
                        BorrowID INT PRIMARY KEY IDENTITY(1,1),
                        StudentID NVARCHAR(50) NOT NULL,
                        BookID NVARCHAR(50) NOT NULL,
                        Title NVARCHAR(255) NOT NULL,
                        Author NVARCHAR(255) NOT NULL,
                        BorrowDate NVARCHAR(50) NOT NULL
                    );
                "
                Using cmd As New SqlCommand(createBorrowedTable, connection)
                    cmd.ExecuteNonQuery()
                End Using


                ' Sample user data
                Dim insertSampleUserData As String = "
                    IF NOT EXISTS (SELECT * FROM [user_log])
                    INSERT INTO [user_log] (Student_ID, program, department) VALUES
                    (1, 'Computer Science', 'Engineering'),
                    (2, 'Business Administration', 'Business'),
                    (3, 'Psychology', 'Social Sciences');
                "
                Using cmd As New SqlCommand(insertSampleUserData, connection)
                    cmd.ExecuteNonQuery()
                End Using


                ' Sample books
                Dim insertSampleBooksData As String = "
                    IF NOT EXISTS (SELECT * FROM books1)
                    INSERT INTO books1 ([Title], [Author], [Genre]) VALUES
                    ('The Great Gatsby', 'F. Scott Fitzgerald', 'Fiction'),
                    ('To Kill a Mockingbird', 'Harper Lee', 'Fiction'),
                    ('1984', 'George Orwell', 'Science Fiction');
                "
                Using cmd As New SqlCommand(insertSampleBooksData, connection)
                    cmd.ExecuteNonQuery()
                End Using


                ' Sample inventory
                Dim insertSampleInventoryData As String = "
                    IF NOT EXISTS (SELECT * FROM tbl_Inventory)
                    INSERT INTO tbl_Inventory (BookID, Title, Author, Status) VALUES
                    ('B001', 'The Great Gatsby', 'F. Scott Fitzgerald', 'Available'),
                    ('B002', 'To Kill a Mockingbird', 'Harper Lee', 'Available'),
                    ('B003', '1984', 'George Orwell', 'Available');
                "
                Using cmd As New SqlCommand(insertSampleInventoryData, connection)
                    cmd.ExecuteNonQuery()
                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("Error creating database tables: " & ex.Message)
        End Try
    End Sub



    ' -------------------------
    ' UI DATA LOADER
    ' -------------------------
    Private Sub LoadData()
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                ' Count Students
                Dim usersque As String = "SELECT COUNT(*) FROM [user_log]"
                Dim userCount As Integer = Convert.ToInt32(New SqlCommand(usersque, connection).ExecuteScalar())

                ' Count Books
                Dim booksque As String = "SELECT COUNT(*) FROM books1"
                Dim bookCount As Integer = Convert.ToInt32(New SqlCommand(booksque, connection).ExecuteScalar())

                ' Update UI
                If total_books IsNot Nothing Then
                    total_books.Text = "Total Books: " & bookCount
                End If

                If total_students IsNot Nothing Then
                    total_students.Text = "Total Students: " & userCount
                End If

            End Using
        Catch ex As Exception
            ' Timer silent fail
        End Try
    End Sub


    Public Sub RefreshAllData()
        LoadData()
    End Sub

    Public Sub ShowLibraryAdmin()
        Me.Show()
        LoadData()
    End Sub

End Class
