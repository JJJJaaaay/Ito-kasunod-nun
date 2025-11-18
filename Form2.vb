Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class Form2

    Private connectionString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=LibraryDB;"

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadBorrowedBooks()
    End Sub

    Public Sub LoadBorrowedBooks()
        Using conn As New SqlConnection(connectionString)
            Dim sql As String = "SELECT [Book Id] as BookID, Title, Author, Borrowed, [Return On], Student_ID, BorrowedQuantity FROM books1 WHERE Borrowed = 'Yes' ORDER BY [Return On]"
            Using da As New SqlDataAdapter(sql, conn)
                Dim dt As New DataTable()
                Try
                    conn.Open()
                    da.Fill(dt)
                    DataGridView1.DataSource = dt
                Catch ex As Exception
                    MessageBox.Show("Error loading Borrowed Books: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub btn_Return_Click(sender As Object, e As EventArgs) Handles btn_Return.Click
        Dim bookID As String = txt_BookID.Text.Trim()

        If String.IsNullOrEmpty(bookID) Then
            MessageBox.Show("Please enter a valid Book ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Get return quantity
        Dim quantityToReturn As Integer = 1
        If Not String.IsNullOrEmpty(txtQuantity.Text) AndAlso Integer.TryParse(txtQuantity.Text, quantityToReturn) Then
            If quantityToReturn <= 0 Then
                MessageBox.Show("Quantity must be greater than 0!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If

        Using conn As New SqlConnection(connectionString)
            Try
                conn.Open()

                ' First, check how many copies are currently borrowed and get book title
                Dim checkBorrowedSql As String = "SELECT BorrowedQuantity, Title FROM books1 WHERE [Book Id] = @BookID AND Borrowed = 'Yes'"
                Using checkCmd As New SqlCommand(checkBorrowedSql, conn)
                    checkCmd.Parameters.AddWithValue("@BookID", bookID)
                    Using reader As SqlDataReader = checkCmd.ExecuteReader()
                        If reader.Read() Then
                            Dim currentBorrowed As Integer = Convert.ToInt32(reader("BorrowedQuantity"))
                            Dim bookTitle As String = reader("Title").ToString()

                            If quantityToReturn > currentBorrowed Then
                                MessageBox.Show($"Cannot return {quantityToReturn} copies. Only {currentBorrowed} copies of '{bookTitle}' are borrowed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                Return
                            End If

                            ' Ask for confirmation for partial returns
                            If quantityToReturn < currentBorrowed Then
                                Dim result As DialogResult = MessageBox.Show(
                                    $"Return {quantityToReturn} out of {currentBorrowed} borrowed copies of '{bookTitle}'?{vbCrLf}{vbCrLf}This will return {quantityToReturn} copy/copies and keep {currentBorrowed - quantityToReturn} copy/copies as borrowed.",
                                    "Confirm Partial Return",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question)

                                If result = DialogResult.No Then
                                    Return
                                End If
                            End If
                        Else
                            MessageBox.Show("Book ID not found or not currently borrowed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Return
                        End If
                    End Using
                End Using

                Using transaction As SqlTransaction = conn.BeginTransaction()
                    Try
                        ' Update books1 table - INCREASE QUANTITY and handle borrowed status
                        Dim updateBookSql As String = "UPDATE books1 SET 
                            Quantity = Quantity + @Quantity, 
                            BorrowedQuantity = BorrowedQuantity - @Quantity,
                            Borrowed = CASE WHEN (BorrowedQuantity - @Quantity) <= 0 THEN 'No' ELSE 'Yes' END,
                            [Return On] = CASE WHEN (BorrowedQuantity - @Quantity) <= 0 THEN NULL ELSE [Return On] END,
                            Student_ID = CASE WHEN (BorrowedQuantity - @Quantity) <= 0 THEN NULL ELSE Student_ID END
                            WHERE [Book Id] = @BookID AND Borrowed = 'Yes'"

                        Using updateBookCmd As New SqlCommand(updateBookSql, conn, transaction)
                            updateBookCmd.Parameters.AddWithValue("@BookID", bookID)
                            updateBookCmd.Parameters.AddWithValue("@Quantity", quantityToReturn)
                            Dim rowsAffected As Integer = updateBookCmd.ExecuteNonQuery()

                            If rowsAffected = 0 Then
                                transaction.Rollback()
                                MessageBox.Show("Return failed. The book is either not borrowed or the ID is invalid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                Return
                            End If
                        End Using

                        transaction.Commit()

                        ' Get updated borrowed quantity to show remaining
                        Dim getRemainingSql As String = "SELECT BorrowedQuantity FROM books1 WHERE [Book Id] = @BookID"
                        Using getRemainingCmd As New SqlCommand(getRemainingSql, conn)
                            getRemainingCmd.Parameters.AddWithValue("@BookID", bookID)
                            Dim remainingBorrowed As Integer = Convert.ToInt32(getRemainingCmd.ExecuteScalar())

                            If remainingBorrowed > 0 Then
                                MessageBox.Show($"Successfully returned {quantityToReturn} copy/copies!{vbCrLf}{vbCrLf}Remaining borrowed: {remainingBorrowed} copy/copies", "Partial Return Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Else
                                MessageBox.Show($"Successfully returned {quantityToReturn} copy/copies!{vbCrLf}{vbCrLf}All copies have been returned.", "Return Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            End If
                        End Using

                        txt_BookID.Clear()
                        txtQuantity.Clear()
                        LoadBorrowedBooks()

                        If Application.OpenForms().OfType(Of Form1)().Any() Then
                            Application.OpenForms().OfType(Of Form1)().First().LoadAvailableBooks()
                        End If

                    Catch ex As Exception
                        transaction.Rollback()
                        Throw
                    End Try
                End Using

            Catch ex As Exception
                MessageBox.Show("Returning Error: " & ex.Message, "Transaction Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    '===========================================================
    ' RETURN ALL COPIES BUTTON
    '===========================================================
    Private Sub btn_ReturnAll_Click(sender As Object, e As EventArgs) Handles btn_ReturnAll.Click
        Dim bookID As String = txt_BookID.Text.Trim()

        If String.IsNullOrEmpty(bookID) Then
            MessageBox.Show("Please enter a valid Book ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As New SqlConnection(connectionString)
            Try
                conn.Open()

                ' Get current borrowed quantity and book title
                Dim checkBorrowedSql As String = "SELECT BorrowedQuantity, Title FROM books1 WHERE [Book Id] = @BookID AND Borrowed = 'Yes'"
                Using checkCmd As New SqlCommand(checkBorrowedSql, conn)
                    checkCmd.Parameters.AddWithValue("@BookID", bookID)
                    Using reader As SqlDataReader = checkCmd.ExecuteReader()
                        If reader.Read() Then
                            Dim currentBorrowed As Integer = Convert.ToInt32(reader("BorrowedQuantity"))
                            Dim bookTitle As String = reader("Title").ToString()

                            Dim result As DialogResult = MessageBox.Show(
                                $"Return ALL {currentBorrowed} borrowed copies of '{bookTitle}'?",
                                "Confirm Return All",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question)

                            If result = DialogResult.No Then
                                Return
                            End If

                            ' Set the quantity to return all
                            txtQuantity.Text = currentBorrowed.ToString()
                        Else
                            MessageBox.Show("Book ID not found or not currently borrowed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Return
                        End If
                    End Using
                End Using

                ' Call the regular return function with the full quantity
                btn_Return_Click(sender, e)

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub btn_Back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Dim form1 As Form1 = Application.OpenForms().OfType(Of Form1)().FirstOrDefault()

        If IsNothing(form1) Then
            form1 = New Form1()
            form1.Show()
        Else
            form1.Show()
            form1.BringToFront()
            form1.LoadAvailableBooks()
        End If

        Me.Hide()
    End Sub

    '===========================================================
    ' REFRESH DATA
    '===========================================================
    Private Sub btn_Refresh_Click(sender As Object, e As EventArgs) Handles btn_Refresh.Click
        LoadBorrowedBooks()
        MessageBox.Show("Borrowed books list refreshed!", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Populate fields when DataGridView row is clicked
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txt_BookID.Text = row.Cells("BookID").Value.ToString()

            ' Show current borrowed quantity
            If row.Cells("BorrowedQuantity").Value IsNot Nothing Then
                txtQuantity.Text = row.Cells("BorrowedQuantity").Value.ToString()
            Else
                txtQuantity.Text = "1"
            End If
        End If
    End Sub

End Class