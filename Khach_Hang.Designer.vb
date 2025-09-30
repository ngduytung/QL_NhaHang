<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class khach_hang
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
        Me.BtTroVe = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.TxtMaKH = New System.Windows.Forms.TextBox()
        Me.TxtTenKH = New System.Windows.Forms.TextBox()
        Me.TxtSDT = New System.Windows.Forms.TextBox()
        Me.TxtDiaChi = New System.Windows.Forms.TextBox()
        Me.BtThem = New System.Windows.Forms.Button()
        Me.BtSua = New System.Windows.Forms.Button()
        Me.BtXoa = New System.Windows.Forms.Button()
        Me.List_DS = New System.Windows.Forms.ListView()
        Me.SuspendLayout()
        '
        'BtTroVe
        '
        Me.BtTroVe.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtTroVe.ForeColor = System.Drawing.Color.Red
        Me.BtTroVe.Location = New System.Drawing.Point(704, 12)
        Me.BtTroVe.Name = "BtTroVe"
        Me.BtTroVe.Size = New System.Drawing.Size(118, 69)
        Me.BtTroVe.TabIndex = 0
        Me.BtTroVe.Text = "Trở về"
        Me.BtTroVe.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(36, 29)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(160, 35)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Mã Khách Hàng:"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button2.Location = New System.Drawing.Point(36, 85)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(160, 35)
        Me.Button2.TabIndex = 3
        Me.Button2.Text = "Tên Khách Hàng:"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button3.Location = New System.Drawing.Point(356, 27)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(192, 35)
        Me.Button3.TabIndex = 4
        Me.Button3.Text = "Địa Chỉ:"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(356, 81)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(192, 35)
        Me.Button4.TabIndex = 5
        Me.Button4.Text = "Số ĐIện Thoại:"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'TxtMaKH
        '
        Me.TxtMaKH.Location = New System.Drawing.Point(218, 33)
        Me.TxtMaKH.Name = "TxtMaKH"
        Me.TxtMaKH.Size = New System.Drawing.Size(132, 26)
        Me.TxtMaKH.TabIndex = 6
        '
        'TxtTenKH
        '
        Me.TxtTenKH.Location = New System.Drawing.Point(218, 92)
        Me.TxtTenKH.Name = "TxtTenKH"
        Me.TxtTenKH.Size = New System.Drawing.Size(132, 26)
        Me.TxtTenKH.TabIndex = 7
        '
        'TxtSDT
        '
        Me.TxtSDT.Location = New System.Drawing.Point(554, 87)
        Me.TxtSDT.Name = "TxtSDT"
        Me.TxtSDT.Size = New System.Drawing.Size(132, 26)
        Me.TxtSDT.TabIndex = 9
        '
        'TxtDiaChi
        '
        Me.TxtDiaChi.Location = New System.Drawing.Point(554, 31)
        Me.TxtDiaChi.Name = "TxtDiaChi"
        Me.TxtDiaChi.Size = New System.Drawing.Size(132, 26)
        Me.TxtDiaChi.TabIndex = 8
        '
        'BtThem
        '
        Me.BtThem.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtThem.ForeColor = System.Drawing.Color.Red
        Me.BtThem.Location = New System.Drawing.Point(683, 180)
        Me.BtThem.Name = "BtThem"
        Me.BtThem.Size = New System.Drawing.Size(118, 35)
        Me.BtThem.TabIndex = 10
        Me.BtThem.Text = "Thêm"
        Me.BtThem.UseVisualStyleBackColor = True
        '
        'BtSua
        '
        Me.BtSua.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtSua.ForeColor = System.Drawing.Color.Red
        Me.BtSua.Location = New System.Drawing.Point(683, 237)
        Me.BtSua.Name = "BtSua"
        Me.BtSua.Size = New System.Drawing.Size(118, 35)
        Me.BtSua.TabIndex = 11
        Me.BtSua.Text = "Sửa"
        Me.BtSua.UseVisualStyleBackColor = True
        '
        'BtXoa
        '
        Me.BtXoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtXoa.ForeColor = System.Drawing.Color.Red
        Me.BtXoa.Location = New System.Drawing.Point(683, 288)
        Me.BtXoa.Name = "BtXoa"
        Me.BtXoa.Size = New System.Drawing.Size(118, 35)
        Me.BtXoa.TabIndex = 12
        Me.BtXoa.Text = "Xóa"
        Me.BtXoa.UseVisualStyleBackColor = True
        '
        'List_DS
        '
        Me.List_DS.Location = New System.Drawing.Point(70, 160)
        Me.List_DS.Name = "List_DS"
        Me.List_DS.Size = New System.Drawing.Size(557, 208)
        Me.List_DS.TabIndex = 13
        Me.List_DS.UseCompatibleStateImageBehavior = False
        '
        'khach_hang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(834, 394)
        Me.Controls.Add(Me.List_DS)
        Me.Controls.Add(Me.BtXoa)
        Me.Controls.Add(Me.BtSua)
        Me.Controls.Add(Me.BtThem)
        Me.Controls.Add(Me.TxtSDT)
        Me.Controls.Add(Me.TxtDiaChi)
        Me.Controls.Add(Me.TxtTenKH)
        Me.Controls.Add(Me.TxtMaKH)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.BtTroVe)
        Me.Name = "khach_hang"
        Me.Text = "Khach_Hang"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtTroVe As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents TxtMaKH As TextBox
    Friend WithEvents TxtTenKH As TextBox
    Friend WithEvents TxtSDT As TextBox
    Friend WithEvents TxtDiaChi As TextBox
    Friend WithEvents BtThem As Button
    Friend WithEvents BtSua As Button
    Friend WithEvents BtXoa As Button
    Friend WithEvents List_DS As ListView
End Class
