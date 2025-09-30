<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Tai_Chinh
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.BtTroVe = New System.Windows.Forms.Button()
        Me.List_DS = New System.Windows.Forms.ListView()
        Me.Them = New System.Windows.Forms.Button()
        Me.BtXoa = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.TxtMaGD = New System.Windows.Forms.TextBox()
        Me.TxtNoiDung = New System.Windows.Forms.TextBox()
        Me.TxtSoTien = New System.Windows.Forms.TextBox()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.CbLoaiGD = New System.Windows.Forms.ComboBox()
        Me.BtSua = New System.Windows.Forms.Button()
        Me.Date_N = New System.Windows.Forms.DateTimePicker()
        Me.BtLuu = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'BtTroVe
        '
        Me.BtTroVe.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtTroVe.ForeColor = System.Drawing.Color.Red
        Me.BtTroVe.Location = New System.Drawing.Point(689, 318)
        Me.BtTroVe.Name = "BtTroVe"
        Me.BtTroVe.Size = New System.Drawing.Size(118, 69)
        Me.BtTroVe.TabIndex = 2
        Me.BtTroVe.Text = "Trở về"
        Me.BtTroVe.UseVisualStyleBackColor = True
        '
        'List_DS
        '
        Me.List_DS.Location = New System.Drawing.Point(39, 172)
        Me.List_DS.Name = "List_DS"
        Me.List_DS.Size = New System.Drawing.Size(569, 215)
        Me.List_DS.TabIndex = 3
        Me.List_DS.UseCompatibleStateImageBehavior = False
        '
        'Them
        '
        Me.Them.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Them.ForeColor = System.Drawing.Color.Red
        Me.Them.Location = New System.Drawing.Point(621, 172)
        Me.Them.Name = "Them"
        Me.Them.Size = New System.Drawing.Size(94, 49)
        Me.Them.TabIndex = 4
        Me.Them.Text = "Thêm"
        Me.Them.UseVisualStyleBackColor = True
        '
        'BtXoa
        '
        Me.BtXoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtXoa.ForeColor = System.Drawing.Color.Red
        Me.BtXoa.Location = New System.Drawing.Point(621, 250)
        Me.BtXoa.Name = "BtXoa"
        Me.BtXoa.Size = New System.Drawing.Size(94, 49)
        Me.BtXoa.TabIndex = 5
        Me.BtXoa.Text = "Xóa"
        Me.BtXoa.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.Fuchsia
        Me.Button1.Location = New System.Drawing.Point(113, 106)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(130, 36)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "Loại"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.Fuchsia
        Me.Button2.Location = New System.Drawing.Point(16, 27)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(130, 36)
        Me.Button2.TabIndex = 6
        Me.Button2.Text = "Mã GD"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Fuchsia
        Me.Button3.Location = New System.Drawing.Point(459, 103)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(113, 36)
        Me.Button3.TabIndex = 9
        Me.Button3.Text = "Ngày"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.Fuchsia
        Me.Button4.Location = New System.Drawing.Point(316, 27)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(113, 36)
        Me.Button4.TabIndex = 8
        Me.Button4.Text = "Số tiền"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'TxtMaGD
        '
        Me.TxtMaGD.Location = New System.Drawing.Point(152, 34)
        Me.TxtMaGD.Name = "TxtMaGD"
        Me.TxtMaGD.Size = New System.Drawing.Size(122, 26)
        Me.TxtMaGD.TabIndex = 10
        '
        'TxtNoiDung
        '
        Me.TxtNoiDung.Location = New System.Drawing.Point(756, 40)
        Me.TxtNoiDung.Name = "TxtNoiDung"
        Me.TxtNoiDung.Size = New System.Drawing.Size(122, 26)
        Me.TxtNoiDung.TabIndex = 11
        '
        'TxtSoTien
        '
        Me.TxtSoTien.Location = New System.Drawing.Point(450, 34)
        Me.TxtSoTien.Name = "TxtSoTien"
        Me.TxtSoTien.Size = New System.Drawing.Size(122, 26)
        Me.TxtSoTien.TabIndex = 12
        '
        'Button5
        '
        Me.Button5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.ForeColor = System.Drawing.Color.Fuchsia
        Me.Button5.Location = New System.Drawing.Point(602, 30)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(148, 36)
        Me.Button5.TabIndex = 14
        Me.Button5.Text = "Nội dung"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'CbLoaiGD
        '
        Me.CbLoaiGD.FormattingEnabled = True
        Me.CbLoaiGD.Items.AddRange(New Object() {"Thu", "Chi"})
        Me.CbLoaiGD.Location = New System.Drawing.Point(249, 106)
        Me.CbLoaiGD.Name = "CbLoaiGD"
        Me.CbLoaiGD.Size = New System.Drawing.Size(121, 28)
        Me.CbLoaiGD.TabIndex = 16
        '
        'BtSua
        '
        Me.BtSua.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtSua.ForeColor = System.Drawing.Color.Red
        Me.BtSua.Location = New System.Drawing.Point(784, 172)
        Me.BtSua.Name = "BtSua"
        Me.BtSua.Size = New System.Drawing.Size(94, 49)
        Me.BtSua.TabIndex = 17
        Me.BtSua.Text = "Sửa"
        Me.BtSua.UseVisualStyleBackColor = True
        '
        'Date_N
        '
        Me.Date_N.Location = New System.Drawing.Point(593, 103)
        Me.Date_N.Name = "Date_N"
        Me.Date_N.Size = New System.Drawing.Size(200, 26)
        Me.Date_N.TabIndex = 18
        '
        'BtLuu
        '
        Me.BtLuu.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtLuu.ForeColor = System.Drawing.Color.Red
        Me.BtLuu.Location = New System.Drawing.Point(784, 250)
        Me.BtLuu.Name = "BtLuu"
        Me.BtLuu.Size = New System.Drawing.Size(94, 49)
        Me.BtLuu.TabIndex = 19
        Me.BtLuu.Text = "Lưu"
        Me.BtLuu.UseVisualStyleBackColor = True
        '
        'Tai_Chinh
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(904, 399)
        Me.Controls.Add(Me.BtLuu)
        Me.Controls.Add(Me.Date_N)
        Me.Controls.Add(Me.BtSua)
        Me.Controls.Add(Me.CbLoaiGD)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.TxtSoTien)
        Me.Controls.Add(Me.TxtNoiDung)
        Me.Controls.Add(Me.TxtMaGD)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.BtXoa)
        Me.Controls.Add(Me.Them)
        Me.Controls.Add(Me.List_DS)
        Me.Controls.Add(Me.BtTroVe)
        Me.Name = "Tai_Chinh"
        Me.Text = "Tai_Chinh"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtTroVe As Button
    Friend WithEvents List_DS As ListView
    Friend WithEvents Them As Button
    Friend WithEvents BtXoa As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents TxtMaGD As TextBox
    Friend WithEvents TxtNoiDung As TextBox
    Friend WithEvents TxtSoTien As TextBox
    Friend WithEvents Button5 As Button
    Friend WithEvents CbLoaiGD As ComboBox
    Friend WithEvents BtSua As Button
    Friend WithEvents Date_N As DateTimePicker
    Friend WithEvents BtLuu As Button
End Class
