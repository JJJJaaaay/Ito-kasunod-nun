<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LibraryAdmin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(LibraryAdmin))
        button_edit = New Button()
        button_users = New Button()
        Panel1 = New Panel()
        btn_logout = New Button()
        RoundPictureBox1 = New Library_System_New.RoundPictureBox()
        borrow_btn = New Button()
        return_btn = New Button()
        btn_dashboard = New Button()
        Panel2 = New Panel()
        Panel4 = New Panel()
        total_books = New Label()
        Panel3 = New Panel()
        total_students = New Label()
        Timer1 = New Timer(components)
        Panel1.SuspendLayout()
        CType(RoundPictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        Panel4.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' button_edit
        ' 
        button_edit.Location = New Point(0, 218)
        button_edit.Margin = New Padding(2)
        button_edit.Name = "button_edit"
        button_edit.Size = New Size(156, 50)
        button_edit.TabIndex = 6
        button_edit.Text = "Edit Book"
        button_edit.UseVisualStyleBackColor = True
        ' 
        ' button_users
        ' 
        button_users.Location = New Point(0, 272)
        button_users.Margin = New Padding(2)
        button_users.Name = "button_users"
        button_users.Size = New Size(156, 50)
        button_users.TabIndex = 7
        button_users.Text = "Users"
        button_users.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ActiveCaption
        Panel1.Controls.Add(btn_logout)
        Panel1.Controls.Add(RoundPictureBox1)
        Panel1.Controls.Add(borrow_btn)
        Panel1.Controls.Add(return_btn)
        Panel1.Controls.Add(btn_dashboard)
        Panel1.Controls.Add(button_edit)
        Panel1.Controls.Add(button_users)
        Panel1.Location = New Point(0, -2)
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(156, 500)
        Panel1.TabIndex = 11
        ' 
        ' btn_logout
        ' 
        btn_logout.Location = New Point(0, 437)
        btn_logout.Margin = New Padding(2)
        btn_logout.Name = "btn_logout"
        btn_logout.Size = New Size(156, 53)
        btn_logout.TabIndex = 15
        btn_logout.Text = "Log Out"
        btn_logout.UseVisualStyleBackColor = True
        ' 
        ' RoundPictureBox1
        ' 
        RoundPictureBox1.BackColor = Color.Transparent
        RoundPictureBox1.BackgroundImage = CType(resources.GetObject("RoundPictureBox1.BackgroundImage"), Image)
        RoundPictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        RoundPictureBox1.BorderRadius = 20
        RoundPictureBox1.Image = Nothing
        RoundPictureBox1.Location = New Point(3, 50)
        RoundPictureBox1.Name = "RoundPictureBox1"
        RoundPictureBox1.Size = New Size(150, 87)
        RoundPictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        RoundPictureBox1.TabIndex = 14
        ' 
        ' borrow_btn
        ' 
        borrow_btn.Location = New Point(0, 380)
        borrow_btn.Margin = New Padding(2)
        borrow_btn.Name = "borrow_btn"
        borrow_btn.Size = New Size(156, 53)
        borrow_btn.TabIndex = 14
        borrow_btn.Text = "Borrow"
        borrow_btn.UseVisualStyleBackColor = True
        ' 
        ' return_btn
        ' 
        return_btn.Location = New Point(0, 326)
        return_btn.Margin = New Padding(2)
        return_btn.Name = "return_btn"
        return_btn.Size = New Size(156, 50)
        return_btn.TabIndex = 14
        return_btn.Text = "Return"
        return_btn.UseVisualStyleBackColor = True
        ' 
        ' btn_dashboard
        ' 
        btn_dashboard.Location = New Point(0, 164)
        btn_dashboard.Margin = New Padding(2)
        btn_dashboard.Name = "btn_dashboard"
        btn_dashboard.Size = New Size(156, 50)
        btn_dashboard.TabIndex = 10
        btn_dashboard.Text = "Dashboard"
        btn_dashboard.UseVisualStyleBackColor = True
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(Panel4)
        Panel2.Controls.Add(Panel3)
        Panel2.Location = New Point(162, 22)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1300, 700)
        Panel2.TabIndex = 12
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = SystemColors.ActiveCaption
        Panel4.Controls.Add(total_books)
        Panel4.Font = New Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Panel4.Location = New Point(369, 26)
        Panel4.Margin = New Padding(2)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(302, 88)
        Panel4.TabIndex = 3
        ' 
        ' total_books
        ' 
        total_books.AutoSize = True
        total_books.Font = New Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        total_books.Location = New Point(22, 28)
        total_books.Margin = New Padding(2, 0, 2, 0)
        total_books.Name = "total_books"
        total_books.Size = New Size(137, 26)
        total_books.TabIndex = 3
        total_books.Text = "Total Books"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = SystemColors.ActiveCaption
        Panel3.Controls.Add(total_students)
        Panel3.Location = New Point(56, 26)
        Panel3.Margin = New Padding(2)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(302, 88)
        Panel3.TabIndex = 13
        ' 
        ' total_students
        ' 
        total_students.AutoSize = True
        total_students.Font = New Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        total_students.Location = New Point(22, 28)
        total_students.Margin = New Padding(2, 0, 2, 0)
        total_students.Name = "total_students"
        total_students.Size = New Size(165, 26)
        total_students.TabIndex = 2
        total_students.Text = "Total Students"
        ' 
        ' Timer1
        ' 
        ' 
        ' LibraryAdmin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(984, 499)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(2)
        Name = "LibraryAdmin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        Panel1.ResumeLayout(False)
        CType(RoundPictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)

    End Sub
    Friend WithEvents button_edit As Button
    Friend WithEvents button_users As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btn_dashboard As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents total_students As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents total_books As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents borrow_btn As Button
    Friend WithEvents return_btn As Button
    Friend WithEvents RoundPictureBox1 As Library_System_New.RoundPictureBox
    Friend WithEvents btn_logout As Button
End Class
