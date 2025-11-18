Imports System.Data.SqlClient

Public Class login

    ' Use your LibraryDB database connection
    Dim connectionString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=LibraryDB;"

    Private Sub login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim user As String = Trim(txtUsername.TextValue)
        Dim pass As String = Trim(txtPassword.TextValue)

        If user = "" Or pass = "" Then
            MsgBox("Please enter your Student ID and Password.", MsgBoxStyle.Exclamation, "Missing Fields")
            Exit Sub
        End If

        ' Admin login
        If LCase(user) = "admin" And pass = "1234" Then
            Dim adminForm As New LoadingScreen()
            adminForm.LoggedStudentID = "admin"
            adminForm.Show()
            Me.Hide()
            Exit Sub
        End If

        ' Validate numeric StudentID
        Dim studentID As Integer
        If Not IsNumeric(user) Then
            MsgBox("Student ID must be a number (e.g., 2024001).", MsgBoxStyle.Exclamation, "Invalid Input")
            Exit Sub
        Else
            studentID = CInt(user)
        End If

        ' Check login in Student table
        Using conn As New SqlConnection(connectionString)
            Try
                conn.Open()

                Dim checkIDQuery As String = "SELECT COUNT(*) FROM Student WHERE StudentID = @StudentID"
                Using cmd As New SqlCommand(checkIDQuery, conn)
                    cmd.Parameters.AddWithValue("@StudentID", studentID)
                    Dim idExists As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If idExists > 0 Then
                        ' Check password
                        Dim checkPassQuery As String = "SELECT COUNT(*) FROM Student WHERE StudentID = @StudentID AND Password = @Password"
                        Using cmdPass As New SqlCommand(checkPassQuery, conn)
                            cmdPass.Parameters.AddWithValue("@StudentID", studentID)
                            cmdPass.Parameters.AddWithValue("@Password", pass)
                            Dim passCorrect As Integer = Convert.ToInt32(cmdPass.ExecuteScalar())

                            If passCorrect > 0 Then
                                Dim nextForm As New LoadingScreen()
                                nextForm.LoggedStudentID = studentID.ToString()
                                nextForm.Show()
                                Me.Hide()
                            Else
                                MsgBox("Wrong Password. Please try again.", MsgBoxStyle.Exclamation, "Login Failed")
                            End If
                        End Using
                    Else
                        MsgBox("Student ID not found. Please check your ID.", MsgBoxStyle.Exclamation, "Login Failed")
                    End If
                End Using

            Catch ex As Exception
                MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Database Error")
            End Try
        End Using
    End Sub

End Class
