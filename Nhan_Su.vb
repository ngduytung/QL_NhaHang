Public Class Nhan_Su
    Private Sub BtTroVe_Click(sender As Object, e As EventArgs)
        Dim frmMenu As New Trang_chu()
        frmMenu.Show()
        Me.Hide()

    End Sub
    Private Ma_Sua As String
        Private records As New List(Of String)
    Private index As Integer = 0
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        List_DS.View = View.Details
        List_DS.Columns.Add("Mã NS", 80, HorizontalAlignment.Center)
        List_DS.Columns.Add("Tên NS", 120, HorizontalAlignment.Center)
        List_DS.Columns.Add("Ngày", 100, HorizontalAlignment.Center)
        List_DS.Columns.Add("Loại", 100, HorizontalAlignment.Center)
        List_DS.Columns.Add("Chức Vụ", 100, HorizontalAlignment.Center)
        List_DS.Columns.Add("Lương", 100, HorizontalAlignment.Center)

    End Sub
    Private Sub Them_Click(sender As Object, e As EventArgs) Handles Them.Click
        Dim MaNS As String = TxtMaNS.Text.Trim()
        Dim TenNhanSu As String = TxtTen.Text.Trim()
        Dim Ngay As String = Date_N.Text.Trim()
        Dim Loai As String = Cb_Loai.Text.Trim()
        Dim Luong As String = TxtLuong.Text.Trim()
        Dim ChucVu As String = CB_CV.Text.Trim()
        If MaNS = "" Then
            MessageBox.Show("Mã nhân viên không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        For Each TxtMaNS As ListViewItem In List_DS.Items
            If TxtMaNS.Text = MaNS Then
                MessageBox.Show("Mã nhân viên đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        Next
        Dim item As New ListViewItem(MaNS)
        item.SubItems.Add(TenNhanSu)
        item.SubItems.Add(Ngay)
        item.SubItems.Add(Loai)
        item.SubItems.Add(ChucVu)
        item.SubItems.Add(Luong)
        List_DS.Items.Add(item)
        MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

        '==
        records.Add("Bản ghi " & (records.Count + 1))
        index = records.Count - 1
        '==
        TxtMaNS.Clear()
        TxtMaNS.Clear()
        TxtTen.Clear()
        TxtLuong.Clear()

        Cb_Loai.Text = ""
        TxtMaNS.Focus()

    End Sub
    Private Sub CB_Loai_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cb_Loai.SelectedIndexChanged
        Dim Chucvu As String
        Chucvu = Cb_Loai.Text

    End Sub
    Private Sub Sua_Click(sender As Object, e As EventArgs) Handles Sua.Click
        Ma_Sua = InputBox("Nhập mã nhân viên cần sửa: ", "Nhập đi..")
        If String.IsNullOrWhiteSpace(Ma_Sua) Then
            MessageBox.Show("Nhập mã nhân viên đi", "Lỗi kìa", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim Ma_TK As Boolean = False
        For Each iTEM As ListViewItem In List_DS.Items
            If iTEM.Text = Ma_Sua Then
                Ma_TK = True
                TxtMaNS.Text = iTEM.SubItems(1).Text
                TxtTen.Text = iTEM.SubItems(2).Text
                Date_N.Text = iTEM.SubItems(3).Text
                Cb_Loai.Text = iTEM.SubItems(4).Text
                TxtLuong.Text = iTEM.SubItems(5).Text
                CB_CV.Text = iTEM.SubItems(6).Text
                Exit Sub
            End If
        Next
    End Sub
    Private Sub Luu_Click(sender As Object, e As EventArgs) Handles Luu.Click
        If String.IsNullOrWhiteSpace(Ma_Sua) Then
            MsgBox("Không có mã nhân viên này")
        End If
        Dim Ma_KT As Boolean = False
        List_DS.BeginUpdate()
        For Each item As ListViewItem In List_DS.Items
            If item.Text = Ma_Sua Then
                Ma_KT = True
                If Not String.IsNullOrWhiteSpace(TxtMaNS.Text) Then item.SubItems(1).Text = TxtMaNS.Text
                If Not String.IsNullOrWhiteSpace(TxtTen.Text) Then item.SubItems(2).Text = TxtTen.Text
                If Not String.IsNullOrWhiteSpace(Date_N.Text) Then item.SubItems(3).Text = Date_N.Text
                If Not String.IsNullOrWhiteSpace(Cb_Loai.Text) Then item.SubItems(4).Text = Cb_Loai.Text
                If Not String.IsNullOrWhiteSpace(TxtLuong.Text) Then item.SubItems(5).Text = TxtLuong.Text
                If Not String.IsNullOrWhiteSpace(CB_CV.Text) Then item.SubItems(6).Text = CB_CV.Text
                MsgBox("Lưu thành công")
                TxtMaNS.Clear()
                TxtLuong.Clear()
                Cb_Loai.Text = ""
                Date_N.Text = ""
                TxtTen.Clear()
                TxtMaNS.Focus()
                Exit For
            End If
        Next
        List_DS.EndUpdate()
    End Sub
    Private Sub Xoa_Click(sender As Object, e As EventArgs) Handles Xoa.Click

        Dim recordID As String
        recordID = InputBox("Nhập mã nhân viên cần xóa:", "Xóa bản ghi")

        If recordID <> "" Then
            For Each item As ListViewItem In List_DS.Items
                If item.Text = recordID Then
                    List_DS.Items.Remove(item)
                    MsgBox("Bản ghi " & recordID & " đã được xóa.", vbInformation)
                    Exit Sub
                End If
            Next

            MsgBox("Không tìm thấy mã nhân viên " & recordID & ".", vbExclamation)
        Else
            MsgBox("Bạn chưa nhập mã nhân viên.", vbExclamation)
        End If
    End Sub




    Private Sub List_DS_SelectedIndexChanged(sender As Object, e As EventArgs) Handles List_DS.SelectedIndexChanged

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim frmMenu As New Trang_chu()
        frmMenu.Show()
        Me.Hide()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CB_CV.SelectedIndexChanged
        Dim Chucvu As String
        Chucvu = CB_CV.Text
        Select Case Chucvu
            Case "QL"
                TxtLuong.Text = 3000000
            Case "PQL"
                TxtLuong.Text = 25000000
            Case "TT"
                TxtLuong.Text = 2000000
            Case "NV"
                TxtLuong.Text = 13000000
        End Select
    End Sub

    Private Sub Cb_CV_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cb_Loai.SelectedIndexChanged

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub
End Class


