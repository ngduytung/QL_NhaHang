<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Nhan_Su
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
        Me.Luu = New System.Windows.Forms.Button()
        Me.Date_N = New System.Windows.Forms.DateTimePicker()
        Me.Sua = New System.Windows.Forms.Button()
        Me.Cb_Loai = New System.Windows.Forms.ComboBox()
        Me.ChucVu = New System.Windows.Forms.Button()
        Me.TxtLuong = New System.Windows.Forms.TextBox()
        Me.TxtMaNS = New System.Windows.Forms.TextBox()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Lương = New System.Windows.Forms.Button()
        Me.Loai = New System.Windows.Forms.Button()
        Me.NhanSU = New System.Windows.Forms.Button()
        Me.Xoa = New System.Windows.Forms.Button()
        Me.Them = New System.Windows.Forms.Button()
        Me.List_DS = New System.Windows.Forms.ListView()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.TxtTen = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.CB_CV = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'Luu
        '
        Me.Luu.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Luu.ForeColor = System.Drawing.Color.Blue
        Me.Luu.Location = New System.Drawing.Point(739, 241)
        Me.Luu.Name = "Luu"
        Me.Luu.Size = New System.Drawing.Size(94, 49)
        Me.Luu.TabIndex = 35
        Me.Luu.Text = "Lưu"
        Me.Luu.UseVisualStyleBackColor = True
        '
        'Date_N
        '
        Me.Date_N.Location = New System.Drawing.Point(675, 97)
        Me.Date_N.Name = "Date_N"
        Me.Date_N.Size = New System.Drawing.Size(158, 26)
        Me.Date_N.TabIndex = 34
        '
        'Sua
        '
        Me.Sua.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Sua.ForeColor = System.Drawing.Color.Blue
        Me.Sua.Location = New System.Drawing.Point(737, 158)
        Me.Sua.Name = "Sua"
        Me.Sua.Size = New System.Drawing.Size(94, 49)
        Me.Sua.TabIndex = 33
        Me.Sua.Text = "Sửa"
        Me.Sua.UseVisualStyleBackColor = True
        '
        'Cb_Loai
        '
        Me.Cb_Loai.FormattingEnabled = True
        Me.Cb_Loai.Items.AddRange(New Object() {"Thu", "Chi"})
        Me.Cb_Loai.Location = New System.Drawing.Point(406, 94)
        Me.Cb_Loai.Name = "Cb_Loai"
        Me.Cb_Loai.Size = New System.Drawing.Size(121, 28)
        Me.Cb_Loai.TabIndex = 32
        '
        'ChucVu
        '
        Me.ChucVu.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChucVu.ForeColor = System.Drawing.Color.Blue
        Me.ChucVu.Location = New System.Drawing.Point(551, 17)
        Me.ChucVu.Name = "ChucVu"
        Me.ChucVu.Size = New System.Drawing.Size(113, 36)
        Me.ChucVu.TabIndex = 31
        Me.ChucVu.Text = "Chức Vụ"
        Me.ChucVu.UseVisualStyleBackColor = True
        '
        'TxtLuong
        '
        Me.TxtLuong.Location = New System.Drawing.Point(405, 25)
        Me.TxtLuong.Name = "TxtLuong"
        Me.TxtLuong.Size = New System.Drawing.Size(122, 26)
        Me.TxtLuong.TabIndex = 30
        '
        'TxtMaNS
        '
        Me.TxtMaNS.Location = New System.Drawing.Point(115, 25)
        Me.TxtMaNS.Name = "TxtMaNS"
        Me.TxtMaNS.Size = New System.Drawing.Size(122, 26)
        Me.TxtMaNS.TabIndex = 28
        '
        'Button3
        '
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Blue
        Me.Button3.Location = New System.Drawing.Point(551, 87)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(113, 36)
        Me.Button3.TabIndex = 27
        Me.Button3.Text = "Ngày"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Lương
        '
        Me.Lương.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lương.ForeColor = System.Drawing.Color.Blue
        Me.Lương.Location = New System.Drawing.Point(271, 18)
        Me.Lương.Name = "Lương"
        Me.Lương.Size = New System.Drawing.Size(113, 36)
        Me.Lương.TabIndex = 26
        Me.Lương.Text = "Lương"
        Me.Lương.UseVisualStyleBackColor = True
        '
        'Loai
        '
        Me.Loai.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Loai.ForeColor = System.Drawing.Color.Blue
        Me.Loai.Location = New System.Drawing.Point(272, 89)
        Me.Loai.Name = "Loai"
        Me.Loai.Size = New System.Drawing.Size(106, 36)
        Me.Loai.TabIndex = 25
        Me.Loai.Text = "Loại"
        Me.Loai.UseVisualStyleBackColor = True
        '
        'NhanSU
        '
        Me.NhanSU.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NhanSU.ForeColor = System.Drawing.Color.Blue
        Me.NhanSU.Location = New System.Drawing.Point(3, 15)
        Me.NhanSU.Name = "NhanSU"
        Me.NhanSU.Size = New System.Drawing.Size(106, 36)
        Me.NhanSU.TabIndex = 24
        Me.NhanSU.Text = "Mã NS"
        Me.NhanSU.UseVisualStyleBackColor = True
        '
        'Xoa
        '
        Me.Xoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Xoa.ForeColor = System.Drawing.Color.Blue
        Me.Xoa.Location = New System.Drawing.Point(593, 240)
        Me.Xoa.Name = "Xoa"
        Me.Xoa.Size = New System.Drawing.Size(94, 49)
        Me.Xoa.TabIndex = 23
        Me.Xoa.Text = "Xóa"
        Me.Xoa.UseVisualStyleBackColor = True
        '
        'Them
        '
        Me.Them.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Them.ForeColor = System.Drawing.Color.Blue
        Me.Them.Location = New System.Drawing.Point(595, 158)
        Me.Them.Name = "Them"
        Me.Them.Size = New System.Drawing.Size(94, 49)
        Me.Them.TabIndex = 22
        Me.Them.Text = "Thêm"
        Me.Them.UseVisualStyleBackColor = True
        '
        'List_DS
        '
        Me.List_DS.Location = New System.Drawing.Point(12, 158)
        Me.List_DS.Name = "List_DS"
        Me.List_DS.Size = New System.Drawing.Size(569, 215)
        Me.List_DS.TabIndex = 21
        Me.List_DS.UseCompatibleStateImageBehavior = False
        '
        'Button6
        '
        Me.Button6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.Blue
        Me.Button6.Location = New System.Drawing.Point(657, 304)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(118, 69)
        Me.Button6.TabIndex = 20
        Me.Button6.Text = "Trở về"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'TxtTen
        '
        Me.TxtTen.Location = New System.Drawing.Point(115, 94)
        Me.TxtTen.Name = "TxtTen"
        Me.TxtTen.Size = New System.Drawing.Size(122, 26)
        Me.TxtTen.TabIndex = 37
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.Blue
        Me.Button1.Location = New System.Drawing.Point(3, 84)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(106, 36)
        Me.Button1.TabIndex = 36
        Me.Button1.Text = "Tên NS"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'CB_CV
        '
        Me.CB_CV.FormattingEnabled = True
        Me.CB_CV.Items.AddRange(New Object() {"QL", "PQL", "TT", "NV"})
        Me.CB_CV.Location = New System.Drawing.Point(675, 20)
        Me.CB_CV.Name = "CB_CV"
        Me.CB_CV.Size = New System.Drawing.Size(141, 28)
        Me.CB_CV.TabIndex = 38
        '
        'Nhan_Su
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(871, 397)
        Me.Controls.Add(Me.CB_CV)
        Me.Controls.Add(Me.TxtTen)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Luu)
        Me.Controls.Add(Me.Date_N)
        Me.Controls.Add(Me.Sua)
        Me.Controls.Add(Me.Cb_Loai)
        Me.Controls.Add(Me.ChucVu)
        Me.Controls.Add(Me.TxtLuong)
        Me.Controls.Add(Me.TxtMaNS)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Lương)
        Me.Controls.Add(Me.Loai)
        Me.Controls.Add(Me.NhanSU)
        Me.Controls.Add(Me.Xoa)
        Me.Controls.Add(Me.Them)
        Me.Controls.Add(Me.List_DS)
        Me.Controls.Add(Me.Button6)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Name = "Nhan_Su"
        Me.Text = "Nhan_Su"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Luu As Button
    Friend WithEvents Date_N As DateTimePicker
    Friend WithEvents Sua As Button
    Friend WithEvents Cb_Loai As ComboBox
    Friend WithEvents ChucVu As Button
    Friend WithEvents TxtLuong As TextBox
    Friend WithEvents TxtMaNS As TextBox
    Friend WithEvents Button3 As Button
    Friend WithEvents Lương As Button
    Friend WithEvents Loai As Button
    Friend WithEvents NhanSU As Button
    Friend WithEvents Xoa As Button
    Friend WithEvents Them As Button
    Friend WithEvents List_DS As ListView
    Friend WithEvents Button6 As Button
    Friend WithEvents TxtTen As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents CB_CV As ComboBox
End Class
