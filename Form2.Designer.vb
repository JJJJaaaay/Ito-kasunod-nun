<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form2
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
        DataGridView1 = New DataGridView()
        lbl_BookID = New Label()
        txt_BookID = New TextBox()
        btn_Return = New Button()
        btn_back = New Button()
        Label1 = New Label()
        txtQuantity = New TextBox()
        btn_returnAll = New Button()
        btn_Refresh = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(99, 96)
        DataGridView1.Margin = New Padding(4, 3, 4, 3)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(749, 295)
        DataGridView1.TabIndex = 2
        ' 
        ' lbl_BookID
        ' 
        lbl_BookID.AutoSize = True
        lbl_BookID.Font = New Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl_BookID.Location = New Point(267, 408)
        lbl_BookID.Margin = New Padding(4, 0, 4, 0)
        lbl_BookID.Name = "lbl_BookID"
        lbl_BookID.Size = New Size(56, 15)
        lbl_BookID.TabIndex = 1
        lbl_BookID.Text = "Book ID:"
        ' 
        ' txt_BookID
        ' 
        txt_BookID.Font = New Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txt_BookID.Location = New Point(367, 405)
        txt_BookID.Margin = New Padding(4, 3, 4, 3)
        txt_BookID.Name = "txt_BookID"
        txt_BookID.Size = New Size(118, 22)
        txt_BookID.TabIndex = 7
        ' 
        ' btn_Return
        ' 
        btn_Return.Font = New Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn_Return.Location = New Point(525, 402)
        btn_Return.Margin = New Padding(4, 3, 4, 3)
        btn_Return.Name = "btn_Return"
        btn_Return.Size = New Size(110, 27)
        btn_Return.TabIndex = 11
        btn_Return.Text = "RETURN"
        btn_Return.UseVisualStyleBackColor = True
        ' 
        ' btn_back
        ' 
        btn_back.Font = New Font("Times New Roman", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn_back.Location = New Point(27, 25)
        btn_back.Margin = New Padding(4, 3, 4, 3)
        btn_back.Name = "btn_back"
        btn_back.Size = New Size(88, 39)
        btn_back.TabIndex = 12
        btn_back.Text = "BACK"
        btn_back.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(188, 444)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(173, 15)
        Label1.TabIndex = 13
        Label1.Text = "How Many Books To Return? :"
        ' 
        ' txtQuantity
        ' 
        txtQuantity.Font = New Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtQuantity.Location = New Point(367, 437)
        txtQuantity.Margin = New Padding(4, 3, 4, 3)
        txtQuantity.Name = "txtQuantity"
        txtQuantity.Size = New Size(118, 22)
        txtQuantity.TabIndex = 14
        ' 
        ' btn_returnAll
        ' 
        btn_returnAll.Font = New Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn_returnAll.Location = New Point(525, 437)
        btn_returnAll.Margin = New Padding(4, 3, 4, 3)
        btn_returnAll.Name = "btn_returnAll"
        btn_returnAll.Size = New Size(110, 27)
        btn_returnAll.TabIndex = 15
        btn_returnAll.Text = "RETURN ALL"
        btn_returnAll.UseVisualStyleBackColor = True
        ' 
        ' btn_Refresh
        ' 
        btn_Refresh.Font = New Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn_Refresh.Location = New Point(669, 37)
        btn_Refresh.Margin = New Padding(4, 3, 4, 3)
        btn_Refresh.Name = "btn_Refresh"
        btn_Refresh.Size = New Size(110, 27)
        btn_Refresh.TabIndex = 16
        btn_Refresh.Text = "REFRESH"
        btn_Refresh.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Linen
        ClientSize = New Size(933, 519)
        Controls.Add(btn_Refresh)
        Controls.Add(btn_returnAll)
        Controls.Add(txtQuantity)
        Controls.Add(Label1)
        Controls.Add(lbl_BookID)
        Controls.Add(txt_BookID)
        Controls.Add(btn_back)
        Controls.Add(btn_Return)
        Controls.Add(DataGridView1)
        Margin = New Padding(4, 3, 4, 3)
        Name = "Form2"
        Text = "Form2"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents lbl_BookID As Label
    Friend WithEvents txt_BookID As TextBox
    Friend WithEvents btn_Return As Button
    Friend WithEvents btn_back As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents btn_returnAll As Button
    Friend WithEvents btn_Refresh As Button
End Class