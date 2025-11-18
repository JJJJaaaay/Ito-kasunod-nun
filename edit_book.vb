Imports Microsoft.Data.SqlClient

Public Class edit_book
    Private connectionString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=LibraryDB;"

    ' Form Load event
    Private Sub edit_book_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CreateBooksTable()
        LoadData()
    End Sub

    ' Create the books1 table if it doesn't exist
    Private Sub CreateBooksTable()
        Try
            Using connection As New SqlConnection("Server=(localdb)\MSSQLLocalDB;Integrated Security=true;")
                connection.Open()

                ' Create LibraryDB if it doesn't exist
                Dim createDb As String = "IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'LibraryDB') CREATE DATABASE LibraryDB;"
                Using cmd As New SqlCommand(createDb, connection)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Create books1 table with Quantity column
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                Dim createTable As String = "
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='books1' AND xtype='U')
                    CREATE TABLE books1 (
                        [Book Id] INT PRIMARY KEY IDENTITY(1,1),
                        [Title] NVARCHAR(100),
                        [Author] NVARCHAR(100),
                        [Genre] NVARCHAR(50),
                        [Quantity] INT DEFAULT 1,
                        [Date Added] DATE DEFAULT GETDATE()
                    );"

                Using cmd As New SqlCommand(createTable, connection)
                    cmd.ExecuteNonQuery()
                End Using

                ' Insert sample data if table is empty
                Dim insertData As String = "
                    IF NOT EXISTS (SELECT * FROM books1)
                    INSERT INTO books1 ([Title], [Author], [Genre], [Quantity]) VALUES 
                    ('The Great Gatsby', 'F. Scott Fitzgerald', 'Fiction', 3),
                    ('To Kill a Mockingbird', 'Harper Lee', 'Fiction', 2),
                    ('1984', 'George Orwell', 'Science Fiction', 5),
                    ('Pride and Prejudice', 'Jane Austen', 'Romance', 4),
                    ('The Hobbit', 'J.R.R. Tolkien', 'Fantasy', 3);"

                Using cmd As New SqlCommand(insertData, connection)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error creating table: " & ex.Message)
        End Try
    End Sub

    ' Load data into DataGridView
    Private Sub LoadData()
        Try
            Using connection As New SqlConnection(connectionString)
                ' Include Quantity in the SELECT query
                Using adapter As New SqlDataAdapter("SELECT [Book Id], [Title], [Author], [Genre], [Quantity], [Date Added] FROM books1", connection)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    DataGridView1.DataSource = table

                    ' Optional: Format the column headers for better readability
                    If DataGridView1.Columns.Count > 0 Then
                        DataGridView1.Columns("Book Id").HeaderText = "Book ID"
                        DataGridView1.Columns("Title").HeaderText = "Title"
                        DataGridView1.Columns("Author").HeaderText = "Author"
                        DataGridView1.Columns("Genre").HeaderText = "Genre"
                        DataGridView1.Columns("Quantity").HeaderText = "Quantity"
                        DataGridView1.Columns("Date Added").HeaderText = "Date Added"
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    ' Add new book to the database
    Private Sub btn_add_Click(sender As Object, e As EventArgs) Handles btn_add.Click
        If String.IsNullOrWhiteSpace(title_txt.Text) OrElse String.IsNullOrWhiteSpace(author_txt.Text) Then
            MessageBox.Show("Please enter title and author!")
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                ' Include Quantity in INSERT statement
                Dim query As String = "INSERT INTO books1 ([Title], [Author], [Genre], [Quantity]) VALUES (@Title, @Author, @Genre, @Quantity)"
                Using cmd As New SqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@Title", title_txt.Text)
                    cmd.Parameters.AddWithValue("@Author", author_txt.Text)
                    cmd.Parameters.AddWithValue("@Genre", If(String.IsNullOrWhiteSpace(genre_txt.Text), DBNull.Value, genre_txt.Text))

                    ' Handle quantity - default to 1 if not provided
                    Dim quantity As Integer = 1
                    If Not String.IsNullOrWhiteSpace(quantity_txt.Text) AndAlso Integer.TryParse(quantity_txt.Text, quantity) Then
                        cmd.Parameters.AddWithValue("@Quantity", quantity)
                    Else
                        cmd.Parameters.AddWithValue("@Quantity", 1)
                    End If

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Book added successfully!")
            ClearFields()
            LoadData()

        Catch ex As Exception
            MessageBox.Show("Error adding book: " & ex.Message)
        End Try
    End Sub

    ' Update an existing book
    Private Sub upd_txt_Click(sender As Object, e As EventArgs) Handles upd_txt.Click
        If String.IsNullOrWhiteSpace(id_txt.Text) Then
            MessageBox.Show("Please enter a Book ID to update!")
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                ' Include Quantity in UPDATE statement
                Dim query As String = "UPDATE books1 SET [Title] = @Title, [Author] = @Author, [Genre] = @Genre, [Quantity] = @Quantity WHERE [Book Id] = @BookId"
                Using cmd As New SqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@BookId", id_txt.Text)
                    cmd.Parameters.AddWithValue("@Title", title_txt.Text)
                    cmd.Parameters.AddWithValue("@Author", author_txt.Text)
                    cmd.Parameters.AddWithValue("@Genre", If(String.IsNullOrWhiteSpace(genre_txt.Text), DBNull.Value, genre_txt.Text))

                    ' Handle quantity
                    Dim quantity As Integer = 1
                    If Not String.IsNullOrWhiteSpace(quantity_txt.Text) AndAlso Integer.TryParse(quantity_txt.Text, quantity) Then
                        cmd.Parameters.AddWithValue("@Quantity", quantity)
                    Else
                        cmd.Parameters.AddWithValue("@Quantity", 1)
                    End If

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Book updated successfully!")
                    Else
                        MessageBox.Show("No book found with that ID!")
                    End If
                End Using
            End Using

            ClearFields()
            LoadData()

        Catch ex As Exception
            MessageBox.Show("Error updating book: " & ex.Message)
        End Try
    End Sub

    ' Delete a book
    Private Sub dlt_txt_Click(sender As Object, e As EventArgs) Handles dlt_txt.Click
        If String.IsNullOrWhiteSpace(id_txt.Text) Then
            MessageBox.Show("Please enter a Book ID to delete!")
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this book?", "Confirm Delete", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            Try
                Using connection As New SqlConnection(connectionString)
                    connection.Open()
                    Dim query As String = "DELETE FROM books1 WHERE [Book Id] = @BookId"
                    Using cmd As New SqlCommand(query, connection)
                        cmd.Parameters.AddWithValue("@BookId", id_txt.Text)
                        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                        If rowsAffected > 0 Then
                            MessageBox.Show("Book deleted successfully!")
                        Else
                            MessageBox.Show("No book found with that ID!")
                        End If
                    End Using
                End Using

                ClearFields()
                LoadData()

            Catch ex As Exception
                MessageBox.Show("Error deleting book: " & ex.Message)
            End Try
        End If
    End Sub

    ' Search for a book by ID
    Private Sub find_txt_Click(sender As Object, e As EventArgs) Handles find_txt.Click
        If String.IsNullOrWhiteSpace(id_txt.Text) Then
            MessageBox.Show("Please enter a Book ID to search!")
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                ' Include Quantity in SELECT statement
                Dim query As String = "SELECT * FROM books1 WHERE [Book Id] = @BookId"
                Using cmd As New SqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@BookId", id_txt.Text)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            title_txt.Text = reader("Title").ToString()
                            author_txt.Text = reader("Author").ToString()
                            genre_txt.Text = reader("Genre").ToString()
                            quantity_txt.Text = reader("Quantity").ToString()
                            MessageBox.Show("Book found!")
                        Else
                            MessageBox.Show("No book found with that ID!")
                            ClearFields()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error searching for book: " & ex.Message)
        End Try
    End Sub

    ' Generate a new book ID
    Private Sub gn_id_Click(sender As Object, e As EventArgs) Handles gn_id.Click
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim query As String = "SELECT ISNULL(MAX([Book Id]), 0) + 1 AS NextId FROM books1"
                Using cmd As New SqlCommand(query, connection)
                    Dim nextId As Object = cmd.ExecuteScalar()
                    id_txt.Text = nextId.ToString()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error generating ID: " & ex.Message)
        End Try
    End Sub

    ' Clear the text fields
    Private Sub clear_Click(sender As Object, e As EventArgs) Handles clear.Click
        ClearFields()
    End Sub

    ' Helper method to clear all input fields
    Private Sub ClearFields()
        id_txt.Clear()
        title_txt.Clear()
        author_txt.Clear()
        genre_txt.Clear()
        quantity_txt.Clear()
    End Sub

    ' Populate fields when a DataGridView row is clicked
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            id_txt.Text = row.Cells("Book Id").Value.ToString()
            title_txt.Text = row.Cells("Title").Value.ToString()
            author_txt.Text = row.Cells("Author").Value.ToString()
            genre_txt.Text = row.Cells("Genre").Value.ToString()
            quantity_txt.Text = row.Cells("Quantity").Value.ToString()
        End If
    End Sub
End Class