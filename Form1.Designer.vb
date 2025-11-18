<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Dim SortOption3 As System.DirectoryServices.SortOption = New DirectoryServices.SortOption()
        Dim SortOption4 As System.DirectoryServices.SortOption = New DirectoryServices.SortOption()
        DataGridView1 = New DataGridView()
        GroupBox1 = New GroupBox()
        txtQuantity = New TextBox()
        Quantity = New Label()
        PictureBox1 = New PictureBox()
        btn_barrow = New Button()
        txt_BarrowDate = New TextBox()
        txt_Author = New TextBox()
        txt_Title = New TextBox()
        txt_BookID = New TextBox()
        txt_StudentID = New TextBox()
        Label2 = New Label()
        lbl_BarrowDate = New Label()
        lbl_Author2 = New Label()
        lbl_Title2 = New Label()
        lbl_BookID2 = New Label()
        lbl_StudentID2 = New Label()
        DirectorySearcher1 = New DirectoryServices.DirectorySearcher()
        DirectorySearcher2 = New DirectoryServices.DirectorySearcher()
        btn_history = New Button()
        btn_Refresh = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(306, 97)
        DataGridView1.Margin = New Padding(4, 3, 4, 3)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(516, 301)
        DataGridView1.TabIndex = 0
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Bisque
        GroupBox1.Controls.Add(txtQuantity)
        GroupBox1.Controls.Add(Quantity)
        GroupBox1.Controls.Add(PictureBox1)
        GroupBox1.Controls.Add(btn_barrow)
        GroupBox1.Controls.Add(txt_BarrowDate)
        GroupBox1.Controls.Add(txt_Author)
        GroupBox1.Controls.Add(txt_Title)
        GroupBox1.Controls.Add(txt_BookID)
        GroupBox1.Controls.Add(txt_StudentID)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(lbl_BarrowDate)
        GroupBox1.Controls.Add(lbl_Author2)
        GroupBox1.Controls.Add(lbl_Title2)
        GroupBox1.Controls.Add(lbl_BookID2)
        GroupBox1.Controls.Add(lbl_StudentID2)
        GroupBox1.Location = New Point(1, 1)
        GroupBox1.Margin = New Padding(4, 3, 4, 3)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(4, 3, 4, 3)
        GroupBox1.Size = New Size(274, 528)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        ' 
        ' txtQuantity
        ' 
        txtQuantity.Location = New Point(131, 379)
        txtQuantity.Margin = New Padding(4, 3, 4, 3)
        txtQuantity.Name = "txtQuantity"
        txtQuantity.Size = New Size(118, 23)
        txtQuantity.TabIndex = 14
        ' 
        ' Quantity
        ' 
        Quantity.AutoSize = True
        Quantity.Font = New Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Quantity.Location = New Point(24, 382)
        Quantity.Margin = New Padding(4, 0, 4, 0)
        Quantity.Name = "Quantity"
        Quantity.Size = New Size(59, 15)
        Quantity.TabIndex = 13
        Quantity.Text = "Quantity:"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Location = New Point(72, 76)
        PictureBox1.Margin = New Padding(4, 3, 4, 3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(139, 72)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 12
        PictureBox1.TabStop = False
        ' 
        ' btn_barrow
        ' 
        btn_barrow.Font = New Font("Times New Roman", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn_barrow.Location = New Point(62, 426)
        btn_barrow.Margin = New Padding(4, 3, 4, 3)
        btn_barrow.Name = "btn_barrow"
        btn_barrow.Size = New Size(149, 27)
        btn_barrow.TabIndex = 11
        btn_barrow.Text = "BARROW BOOK"
        btn_barrow.UseVisualStyleBackColor = True
        ' 
        ' txt_BarrowDate
        ' 
        txt_BarrowDate.Location = New Point(131, 338)
        txt_BarrowDate.Margin = New Padding(4, 3, 4, 3)
        txt_BarrowDate.Name = "txt_BarrowDate"
        txt_BarrowDate.Size = New Size(118, 23)
        txt_BarrowDate.TabIndex = 10
        ' 
        ' txt_Author
        ' 
        txt_Author.Location = New Point(131, 292)
        txt_Author.Margin = New Padding(4, 3, 4, 3)
        txt_Author.Name = "txt_Author"
        txt_Author.Size = New Size(118, 23)
        txt_Author.TabIndex = 9
        ' 
        ' txt_Title
        ' 
        txt_Title.Location = New Point(131, 253)
        txt_Title.Margin = New Padding(4, 3, 4, 3)
        txt_Title.Name = "txt_Title"
        txt_Title.Size = New Size(118, 23)
        txt_Title.TabIndex = 8
        ' 
        ' txt_BookID
        ' 
        txt_BookID.Location = New Point(131, 209)
        txt_BookID.Margin = New Padding(4, 3, 4, 3)
        txt_BookID.Name = "txt_BookID"
        txt_BookID.Size = New Size(118, 23)
        txt_BookID.TabIndex = 7
        ' 
        ' txt_StudentID
        ' 
        txt_StudentID.Location = New Point(131, 166)
        txt_StudentID.Margin = New Padding(4, 3, 4, 3)
        txt_StudentID.Name = "txt_StudentID"
        txt_StudentID.Size = New Size(118, 23)
        txt_StudentID.TabIndex = 6
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(50, 33)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(160, 24)
        Label2.TabIndex = 5
        Label2.Text = "INFORMATION"
        ' 
        ' lbl_BarrowDate
        ' 
        lbl_BarrowDate.AutoSize = True
        lbl_BarrowDate.Font = New Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl_BarrowDate.Location = New Point(24, 344)
        lbl_BarrowDate.Margin = New Padding(4, 0, 4, 0)
        lbl_BarrowDate.Name = "lbl_BarrowDate"
        lbl_BarrowDate.Size = New Size(77, 15)
        lbl_BarrowDate.TabIndex = 4
        lbl_BarrowDate.Text = "Barrow Date:"
        ' 
        ' lbl_Author2
        ' 
        lbl_Author2.AutoSize = True
        lbl_Author2.Font = New Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl_Author2.Location = New Point(24, 298)
        lbl_Author2.Margin = New Padding(4, 0, 4, 0)
        lbl_Author2.Name = "lbl_Author2"
        lbl_Author2.Size = New Size(48, 15)
        lbl_Author2.TabIndex = 3
        lbl_Author2.Text = "Author:"
        ' 
        ' lbl_Title2
        ' 
        lbl_Title2.AutoSize = True
        lbl_Title2.Font = New Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl_Title2.Location = New Point(24, 258)
        lbl_Title2.Margin = New Padding(4, 0, 4, 0)
        lbl_Title2.Name = "lbl_Title2"
        lbl_Title2.Size = New Size(37, 15)
        lbl_Title2.TabIndex = 2
        lbl_Title2.Text = "Title:"
        ' 
        ' lbl_BookID2
        ' 
        lbl_BookID2.AutoSize = True
        lbl_BookID2.Font = New Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl_BookID2.Location = New Point(24, 215)
        lbl_BookID2.Margin = New Padding(4, 0, 4, 0)
        lbl_BookID2.Name = "lbl_BookID2"
        lbl_BookID2.Size = New Size(54, 15)
        lbl_BookID2.TabIndex = 1
        lbl_BookID2.Text = "Book ID:"
        ' 
        ' lbl_StudentID2
        ' 
        lbl_StudentID2.AutoSize = True
        lbl_StudentID2.Font = New Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl_StudentID2.Location = New Point(24, 168)
        lbl_StudentID2.Margin = New Padding(4, 0, 4, 0)
        lbl_StudentID2.Name = "lbl_StudentID2"
        lbl_StudentID2.Size = New Size(69, 15)
        lbl_StudentID2.TabIndex = 0
        lbl_StudentID2.Text = "Student ID:"
        ' 
        ' DirectorySearcher1
        ' 
        DirectorySearcher1.ClientTimeout = TimeSpan.Parse("-00:00:01")
        DirectorySearcher1.ServerPageTimeLimit = TimeSpan.Parse("-00:00:01")
        DirectorySearcher1.ServerTimeLimit = TimeSpan.Parse("-00:00:01")
        DirectorySearcher1.Sort = SortOption3
        ' 
        ' DirectorySearcher2
        ' 
        DirectorySearcher2.ClientTimeout = TimeSpan.Parse("-00:00:01")
        DirectorySearcher2.ServerPageTimeLimit = TimeSpan.Parse("-00:00:01")
        DirectorySearcher2.ServerTimeLimit = TimeSpan.Parse("-00:00:01")
        DirectorySearcher2.Sort = SortOption4
        ' 
        ' btn_history
        ' 
        btn_history.Font = New Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn_history.Location = New Point(734, 38)
        btn_history.Margin = New Padding(4, 3, 4, 3)
        btn_history.Name = "btn_history"
        btn_history.Size = New Size(88, 27)
        btn_history.TabIndex = 2
        btn_history.Text = "HISTORY"
        btn_history.UseVisualStyleBackColor = True
        ' 
        ' btn_Refresh
        ' 
        btn_Refresh.Font = New Font("Times New Roman", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn_Refresh.Location = New Point(306, 38)
        btn_Refresh.Margin = New Padding(4, 3, 4, 3)
        btn_Refresh.Name = "btn_Refresh"
        btn_Refresh.Size = New Size(149, 27)
        btn_Refresh.TabIndex = 15
        btn_Refresh.Text = "REFRESH"
        btn_Refresh.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.SeaShell
        ClientSize = New Size(844, 496)
        Controls.Add(btn_Refresh)
        Controls.Add(btn_history)
        Controls.Add(GroupBox1)
        Controls.Add(DataGridView1)
        Margin = New Padding(4, 3, 4, 3)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btn_barrow As Button
    Friend WithEvents txt_BarrowDate As TextBox
    Friend WithEvents txt_Author As TextBox
    Friend WithEvents txt_Title As TextBox
    Friend WithEvents txt_BookID As TextBox
    Friend WithEvents txt_StudentID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents lbl_BarrowDate As Label
    Friend WithEvents lbl_Author2 As Label
    Friend WithEvents lbl_Title2 As Label
    Friend WithEvents lbl_BookID2 As Label
    Friend WithEvents lbl_StudentID2 As Label
    Friend WithEvents DirectorySearcher1 As DirectoryServices.DirectorySearcher
    Friend WithEvents DirectorySearcher2 As DirectoryServices.DirectorySearcher
    Friend WithEvents btn_history As Button
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents Quantity As Label
    Friend WithEvents btn_Refresh As Button
End Class