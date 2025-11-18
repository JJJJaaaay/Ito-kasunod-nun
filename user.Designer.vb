<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class user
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
        firstName_txt = New TextBox()
        program_txt = New TextBox()
        department_txt = New TextBox()
        btn_find = New Button()
        Timer1 = New Timer(components)
        btn_delete = New Button()
        UserlogBindingSource = New BindingSource(components)
        btn_add = New Button()
        btn_update = New Button()
        btn_clear = New Button()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        btn_refresh = New Button()
        Label5 = New Label()
        lastName_txt = New TextBox()
        Label6 = New Label()
        middleName_txt = New TextBox()
        Label7 = New Label()
        age_txt = New TextBox()
        Label8 = New Label()
        yearLevel_txt = New TextBox()
        DataGridView1 = New DataGridView()
        Panel_Controls = New Panel()
        Panel1 = New Panel()
        Panel2 = New Panel()
        Panel3 = New Panel()
        Panel4 = New Panel()
        Panel5 = New Panel()
        CType(UserlogBindingSource, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel_Controls.SuspendLayout()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        Panel5.SuspendLayout()
        SuspendLayout()
        ' 
        ' firstName_txt
        ' 
        firstName_txt.Location = New Point(102, 35)
        firstName_txt.Margin = New Padding(2)
        firstName_txt.Name = "firstName_txt"
        firstName_txt.Size = New Size(118, 23)
        firstName_txt.TabIndex = 1
        ' 
        ' program_txt
        ' 
        program_txt.Location = New Point(102, 221)
        program_txt.Margin = New Padding(2)
        program_txt.Name = "program_txt"
        program_txt.Size = New Size(118, 23)
        program_txt.TabIndex = 6
        ' 
        ' department_txt
        ' 
        department_txt.Location = New Point(102, 257)
        department_txt.Margin = New Padding(2)
        department_txt.Name = "department_txt"
        department_txt.Size = New Size(118, 23)
        department_txt.TabIndex = 7
        ' 
        ' btn_find
        ' 
        btn_find.Location = New Point(0, 0)
        btn_find.Margin = New Padding(2)
        btn_find.Name = "btn_find"
        btn_find.Size = New Size(117, 26)
        btn_find.TabIndex = 0
        btn_find.Text = "Find User"
        btn_find.UseVisualStyleBackColor = True
        ' 
        ' Timer1
        ' 
        Timer1.Enabled = True
        Timer1.Interval = 5000
        ' 
        ' btn_delete
        ' 
        btn_delete.BackColor = Color.LightCoral
        btn_delete.Location = New Point(0, 0)
        btn_delete.Margin = New Padding(2)
        btn_delete.Name = "btn_delete"
        btn_delete.Size = New Size(117, 26)
        btn_delete.TabIndex = 0
        btn_delete.Text = "Delete User"
        btn_delete.UseVisualStyleBackColor = False
        ' 
        ' UserlogBindingSource
        ' 
        UserlogBindingSource.DataMember = "user_log"
        ' 
        ' btn_add
        ' 
        btn_add.BackColor = Color.LightGreen
        btn_add.Location = New Point(-1, 0)
        btn_add.Margin = New Padding(2)
        btn_add.Name = "btn_add"
        btn_add.Size = New Size(117, 26)
        btn_add.TabIndex = 0
        btn_add.Text = "Add User"
        btn_add.UseVisualStyleBackColor = False
        ' 
        ' btn_update
        ' 
        btn_update.BackColor = Color.LightBlue
        btn_update.Location = New Point(-1, 0)
        btn_update.Margin = New Padding(2)
        btn_update.Name = "btn_update"
        btn_update.Size = New Size(117, 26)
        btn_update.TabIndex = 0
        btn_update.Text = "Update User"
        btn_update.UseVisualStyleBackColor = False
        ' 
        ' btn_clear
        ' 
        btn_clear.Location = New Point(0, 0)
        btn_clear.Margin = New Padding(2)
        btn_clear.Name = "btn_clear"
        btn_clear.Size = New Size(117, 26)
        btn_clear.TabIndex = 0
        btn_clear.Text = "Clear"
        btn_clear.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(11, 39)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(67, 15)
        Label2.TabIndex = 12
        Label2.Text = "First Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(11, 224)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(56, 15)
        Label3.TabIndex = 13
        Label3.Text = "Program:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(10, 260)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(73, 15)
        Label4.TabIndex = 14
        Label4.Text = "Department:"
        ' 
        ' btn_refresh
        ' 
        btn_refresh.Location = New Point(0, 0)
        btn_refresh.Margin = New Padding(2)
        btn_refresh.Name = "btn_refresh"
        btn_refresh.Size = New Size(117, 26)
        btn_refresh.TabIndex = 0
        btn_refresh.Text = "Refresh Data"
        btn_refresh.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(10, 118)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(66, 15)
        Label5.TabIndex = 16
        Label5.Text = "Last Name:"
        ' 
        ' lastName_txt
        ' 
        lastName_txt.Location = New Point(102, 114)
        lastName_txt.Margin = New Padding(2)
        lastName_txt.Name = "lastName_txt"
        lastName_txt.Size = New Size(118, 23)
        lastName_txt.TabIndex = 3
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(10, 79)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(82, 15)
        Label6.TabIndex = 18
        Label6.Text = "Middle Name:"
        ' 
        ' middleName_txt
        ' 
        middleName_txt.Location = New Point(102, 74)
        middleName_txt.Margin = New Padding(2)
        middleName_txt.Name = "middleName_txt"
        middleName_txt.Size = New Size(118, 23)
        middleName_txt.TabIndex = 2
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(13, 155)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(31, 15)
        Label7.TabIndex = 20
        Label7.Text = "Age:"
        ' 
        ' age_txt
        ' 
        age_txt.Location = New Point(102, 150)
        age_txt.Margin = New Padding(2)
        age_txt.Name = "age_txt"
        age_txt.Size = New Size(118, 23)
        age_txt.TabIndex = 4
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(13, 190)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(62, 15)
        Label8.TabIndex = 22
        Label8.Text = "Year Level:"
        ' 
        ' yearLevel_txt
        ' 
        yearLevel_txt.Location = New Point(102, 185)
        yearLevel_txt.Margin = New Padding(2)
        yearLevel_txt.Name = "yearLevel_txt"
        yearLevel_txt.Size = New Size(118, 23)
        yearLevel_txt.TabIndex = 5
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AutoGenerateColumns = False
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.DataSource = UserlogBindingSource
        DataGridView1.Location = New Point(243, 12)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(541, 112)
        DataGridView1.TabIndex = 0
        ' 
        ' Panel_Controls
        ' 
        Panel_Controls.Controls.Add(btn_find)
        Panel_Controls.Location = New Point(1, 326)
        Panel_Controls.Name = "Panel_Controls"
        Panel_Controls.Size = New Size(117, 26)
        Panel_Controls.TabIndex = 25
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(btn_refresh)
        Panel1.Location = New Point(1, 418)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(117, 26)
        Panel1.TabIndex = 26
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(btn_add)
        Panel2.Location = New Point(124, 370)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(117, 26)
        Panel2.TabIndex = 26
        ' 
        ' Panel3
        ' 
        Panel3.Controls.Add(btn_clear)
        Panel3.Location = New Point(1, 370)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(117, 26)
        Panel3.TabIndex = 26
        ' 
        ' Panel4
        ' 
        Panel4.Controls.Add(btn_delete)
        Panel4.Location = New Point(124, 418)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(117, 26)
        Panel4.TabIndex = 26
        ' 
        ' Panel5
        ' 
        Panel5.Controls.Add(btn_update)
        Panel5.Location = New Point(124, 326)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(117, 26)
        Panel5.TabIndex = 26
        ' 
        ' user
        ' 
        AllowDrop = True
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1011, 485)
        Controls.Add(DataGridView1)
        Controls.Add(Panel4)
        Controls.Add(Panel2)
        Controls.Add(Panel3)
        Controls.Add(Panel5)
        Controls.Add(Panel1)
        Controls.Add(Panel_Controls)
        Controls.Add(yearLevel_txt)
        Controls.Add(Label8)
        Controls.Add(age_txt)
        Controls.Add(Label7)
        Controls.Add(middleName_txt)
        Controls.Add(Label6)
        Controls.Add(lastName_txt)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(department_txt)
        Controls.Add(program_txt)
        Controls.Add(firstName_txt)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(2)
        Name = "user"
        Text = "user"
        CType(UserlogBindingSource, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel_Controls.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        Panel5.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents firstName_txt As TextBox
    Friend WithEvents program_txt As TextBox
    Friend WithEvents department_txt As TextBox
    Friend WithEvents btn_find As Button
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btn_delete As Button
    Friend WithEvents UserlogBindingSource As BindingSource
    Friend WithEvents IdDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UsernameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ProgramDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DepartmentDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents btn_add As Button
    Friend WithEvents btn_update As Button
    Friend WithEvents btn_clear As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btn_refresh As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents lastName_txt As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents middleName_txt As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents age_txt As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents yearLevel_txt As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Panel_Controls As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
End Class