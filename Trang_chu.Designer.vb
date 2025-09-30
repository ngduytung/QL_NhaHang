<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Trang_chu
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
        Me.BtTaiChinh = New System.Windows.Forms.Button()
        Me.BtNhanSu = New System.Windows.Forms.Button()
        Me.BtKhachHang = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'BtTaiChinh
        '
        Me.BtTaiChinh.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BtTaiChinh.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtTaiChinh.ForeColor = System.Drawing.Color.Red
        Me.BtTaiChinh.Location = New System.Drawing.Point(196, 201)
        Me.BtTaiChinh.Name = "BtTaiChinh"
        Me.BtTaiChinh.Size = New System.Drawing.Size(312, 39)
        Me.BtTaiChinh.TabIndex = 5
        Me.BtTaiChinh.Text = "Quản lý tài chính"
        Me.BtTaiChinh.UseVisualStyleBackColor = False
        '
        'BtNhanSu
        '
        Me.BtNhanSu.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BtNhanSu.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtNhanSu.ForeColor = System.Drawing.Color.Red
        Me.BtNhanSu.Location = New System.Drawing.Point(396, 88)
        Me.BtNhanSu.Name = "BtNhanSu"
        Me.BtNhanSu.Size = New System.Drawing.Size(293, 39)
        Me.BtNhanSu.TabIndex = 4
        Me.BtNhanSu.Text = "Quản lý nhân sự"
        Me.BtNhanSu.UseVisualStyleBackColor = False
        '
        'BtKhachHang
        '
        Me.BtKhachHang.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BtKhachHang.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtKhachHang.ForeColor = System.Drawing.Color.Red
        Me.BtKhachHang.Location = New System.Drawing.Point(8, 78)
        Me.BtKhachHang.Name = "BtKhachHang"
        Me.BtKhachHang.Size = New System.Drawing.Size(296, 41)
        Me.BtKhachHang.TabIndex = 3
        Me.BtKhachHang.Text = "Quản lý khách hàng"
        Me.BtKhachHang.UseVisualStyleBackColor = False
        '
        'Trang_chu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(701, 357)
        Me.Controls.Add(Me.BtTaiChinh)
        Me.Controls.Add(Me.BtNhanSu)
        Me.Controls.Add(Me.BtKhachHang)
        Me.Name = "Trang_chu"
        Me.Text = "Trang_chu"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents BtTaiChinh As Button
    Friend WithEvents BtNhanSu As Button
    Friend WithEvents BtKhachHang As Button
End Class
