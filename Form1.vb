Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class Form1

    Private connectionString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=LibraryDB;"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView1.ReadOnly = True
        DataGridView1.AllowUserToAddRows = False
        ' Auto-set borrow date to today
        txt_BarrowDate.Text = DateTime.Now.ToString("MM/dd/yyyy")
        LoadAvailableBooks()
    End Sub

    '===========================================================
    ' LOAD AVAILABLE BOOKS FROM books1 TABLE
    '===========================================================
    Public Sub LoadAvailableBooks()
        Using conn As New SqlConnection(connectionString)
            ' Get books with quantity > 0 from books1 table
            Dim sql As String = "SELECT [Book Id] as BookID, Title, Author, Quantity FROM books1 WHERE Quantity > 0 ORDER BY Title"
            Using da As New SqlDataAdapter(sql, conn)
                Dim dt As New DataTable()
                Try
                    conn.Open()
                    da.Fill(dt)
                    DataGridView1.DataSource = dt
                Catch ex As Exception
                    MessageBox.Show("Error loading Available Books: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    '===========================================================
    ' BOOK ID TEXT CHANGED - POPULATE BOOK DETAILS
    '===========================================================
    Private Sub txt_BookID_TextChanged(sender As Object, e As EventArgs) Handles txt_BookID.TextChanged
        Dim bookID As String = txt_BookID.Text.Trim()

        If bookID.Length = 0 Then
            txt_Title.Clear()
            txt_Author.Clear()
            Return
        End If

        Using conn As New SqlConnection(connectionString)
            ' Get book details from books1 table
            Dim sql As String = "SELECT Title, Author, Quantity FROM books1 WHERE [Book Id] = @BookID"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@BookID", bookID)
                Try
                    conn.Open()
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim availableQuantity As Integer = Convert.ToInt32(reader("Quantity"))
                            If availableQuantity > 0 Then
                                txt_Title.Text = reader("Title").ToString()
                                txt_Author.Text = reader("Author").ToString()
                                ' Auto-set quantity to 1
                                txtQuantity.Text = "1"
                            Else
                                MessageBox.Show("The selected book is currently NOT Available (Out of stock).", "Book Status", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                txt_Title.Clear()
                                txt_Author.Clear()
                                txtQuantity.Clear()
                            End If
                        Else
                            txt_Title.Clear()
                            txt_Author.Clear()
                            txtQuantity.Clear()
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Error finding Book ID: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    '===========================================================
    ' STUDENT ID TEXT CHANGED - VERIFY STUDENT EXISTS AND GET DETAILS
    '===========================================================
    Private Sub txt_StudentID_TextChanged(sender As Object, e As EventArgs) Handles txt_StudentID.TextChanged
        Dim studentID As String = txt_StudentID.Text.Trim()

        If studentID.Length = 0 Then
            Return
        End If

        Using conn As New SqlConnection(connectionString)
            ' Check if student exists in user_log table and get details
            Dim sql As String = "SELECT FirstName, LastName, Program FROM user_log WHERE Student_ID = @StudentID"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@StudentID", studentID)
                Try
                    conn.Open()
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Student exists
                        Else
                            ' Student doesn't exist
                        End If
                    End Using
                Catch ex As Exception
                    ' Ignore errors during typing
                End Try
            End Using
        End Using
    End Sub

    '===========================================================
    ' BORROW BOOK BUTTON CLICK
    '===========================================================
    Private Sub btn_barrow_Click(sender As Object, e As EventArgs) Handles btn_barrow.Click
        Dim studentID As String = txt_StudentID.Text.Trim()
        Dim bookID As String = txt_BookID.Text.Trim()
        Dim title As String = txt_Title.Text.Trim()

        If String.IsNullOrEmpty(studentID) OrElse String.IsNullOrEmpty(bookID) OrElse String.IsNullOrEmpty(title) Then
            MessageBox.Show("Please fill up all required fields for borrowing.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate student exists and get student details
        Dim studentInfo As DataRow = GetStudentInfo(studentID)
        If studentInfo Is Nothing Then
            MessageBox.Show("Student ID not found in the system!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Get borrow quantity
        Dim quantityToBorrow As Integer = 1
        If Not String.IsNullOrEmpty(txtQuantity.Text) AndAlso Integer.TryParse(txtQuantity.Text, quantityToBorrow) Then
            If quantityToBorrow <= 0 Then
                MessageBox.Show("Quantity must be greater than 0!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If

        Using conn As New SqlConnection(connectionString)
            Try
                conn.Open()

                Using transaction As SqlTransaction = conn.BeginTransaction()

                    ' Check current quantity
                    Dim checkQuantitySql As String = "SELECT Quantity FROM books1 WHERE [Book Id] = @BookID"
                    Using checkCmd As New SqlCommand(checkQuantitySql, conn, transaction)
                        checkCmd.Parameters.AddWithValue("@BookID", bookID)
                        Dim currentQuantity As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                        If currentQuantity < quantityToBorrow Then
                            transaction.Rollback()
                            MessageBox.Show($"Only {currentQuantity} copies available! Cannot borrow {quantityToBorrow} copies.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Return
                        End If

                        ' Update books1 table - DECREASE QUANTITY and SET BORROWED FIELDS
                        Dim updateBookSql As String = "UPDATE books1 SET 
                            Quantity = Quantity - @Quantity, 
                            Borrowed = 'Yes',
                            [Return On] = @ReturnDate,
                            Student_ID = @StudentID,
                            BorrowedQuantity = @Quantity
                            WHERE [Book Id] = @BookID"

                        Using updateBookCmd As New SqlCommand(updateBookSql, conn, transaction)
                            updateBookCmd.Parameters.AddWithValue("@BookID", bookID)
                            updateBookCmd.Parameters.AddWithValue("@Quantity", quantityToBorrow)
                            updateBookCmd.Parameters.AddWithValue("@StudentID", studentID)

                            ' Calculate return date (14 days from today)
                            Dim returnDate As DateTime = DateTime.Now.AddDays(14)
                            updateBookCmd.Parameters.AddWithValue("@ReturnDate", returnDate)

                            Dim rowsAffected As Integer = updateBookCmd.ExecuteNonQuery()

                            If rowsAffected = 0 Then
                                transaction.Rollback()
                                MessageBox.Show("Borrow failed. Book not found or out of stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                Return
                            End If
                        End Using
                    End Using

                    transaction.Commit()
                    MessageBox.Show($"Book successfully borrowed!{vbCrLf}Book: {title}{vbCrLf}Student ID: {studentID}{vbCrLf}Quantity: {quantityToBorrow}{vbCrLf}Return Date: {DateTime.Now.AddDays(14):MM/dd/yyyy}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ClearBarrowForm()
                    LoadAvailableBooks()

                    ' Refresh Form2 if it's open
                    If Application.OpenForms().OfType(Of Form2)().Any() Then
                        Application.OpenForms().OfType(Of Form2)().First().LoadBorrowedBooks()
                    End If

                End Using

            Catch ex As Exception
                MessageBox.Show("Borrowing Error: " & ex.Message, "Transaction Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    '===========================================================
    ' GET STUDENT INFO FROM user_log TABLE
    '===========================================================
    Private Function GetStudentInfo(studentID As String) As DataRow
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "SELECT FirstName, LastName, Program FROM user_log WHERE Student_ID = @StudentID"
            Using da As New SqlDataAdapter(sql, conn)
                da.SelectCommand.Parameters.AddWithValue("@StudentID", studentID)
                Dim dt As New DataTable()
                Try
                    conn.Open()
                    da.Fill(dt)
                    If dt.Rows.Count > 0 Then
                        Return dt.Rows(0)
                    Else
                        Return Nothing
                    End If
                Catch ex As Exception
                    Return Nothing
                End Try
            End Using
        End Using
    End Function

    '===========================================================
    ' CLEAR FORM FIELDS
    '===========================================================
    Private Sub ClearBarrowForm()
        txt_StudentID.Clear()
        txt_BookID.Clear()
        txt_Title.Clear()
        txt_Author.Clear()
        txtQuantity.Clear()
        ' Keep the date as today for next borrow
        txt_BarrowDate.Text = DateTime.Now.ToString("MM/dd/yyyy")
    End Sub

    '===========================================================
    ' MAKE TITLE AND AUTHOR READ-ONLY
    '===========================================================
    Private Sub txt_Title_Leave(sender As Object, e As EventArgs) Handles txt_Title.Leave
        txt_Title.ReadOnly = True
    End Sub

    Private Sub txt_Author_Leave(sender As Object, e As EventArgs) Handles txt_Author.Leave
        txt_Author.ReadOnly = True
    End Sub

    '===========================================================
    ' GO TO RETURN FORM (FORM2)
    '===========================================================
    Private Sub btn_History_Click(sender As Object, e As EventArgs) Handles btn_history.Click
        Dim form2 As Form2 = Application.OpenForms().OfType(Of Form2)().FirstOrDefault()

        If IsNothing(form2) Then
            form2 = New Form2()
            form2.Show()
        Else
            form2.Show()
            form2.BringToFront()
            form2.LoadBorrowedBooks()
        End If

        Me.Hide()
    End Sub

    '===========================================================
    ' REFRESH DATA
    '===========================================================
    Private Sub btn_Refresh_Click(sender As Object, e As EventArgs) Handles btn_Refresh.Click
        LoadAvailableBooks()
        MessageBox.Show("Data refreshed!", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    '===========================================================
    ' POPULATE FIELDS WHEN DATAGRIDVIEW ROW IS CLICKED
    '===========================================================
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txt_BookID.Text = row.Cells("BookID").Value.ToString()
            txt_Title.Text = row.Cells("Title").Value.ToString()
            txt_Author.Text = row.Cells("Author").Value.ToString()
            txtQuantity.Text = "1" ' Auto-set quantity to 1 when clicking a book
        End If
    End Sub

End Class