Imports System.Data.SqlClient
Imports System.Data


Public Class khach_hang

    Private records As New List(Of String)
    Private index As Integer = 0
    Private Ma_Sua As String
    Dim Ket_Noi_Chung As SqlConnection = Form1.Ket_Noi
    Private Sub UpdateLabel()
        If index >= List_DS.Items.Count Then
            index = List_DS.Items.Count - 1
        End If

        If List_DS.Items.Count > 0 And index >= 0 Then
        Else

        End If
    End Sub
    Private Sub Khach_Hang_LOAD(sender As Object, e As EventArgs) Handles MyBase.Load
        List_DS.View = View.Details
        List_DS.FullRowSelect = True
        List_DS.Columns.Clear()
        List_DS.Columns.Add("Mã KH", 80, HorizontalAlignment.Center)
        List_DS.Columns.Add("Tên KH", 150, HorizontalAlignment.Left)
        List_DS.Columns.Add("Địa chỉ", 200, HorizontalAlignment.Left)
        List_DS.Columns.Add("SĐT", 100, HorizontalAlignment.Center)

        UpdateLabel()
    End Sub

    Private Sub BtThem_Click(sender As Object, e As EventArgs) Handles BtThem.Click
        Dim MaKH As String = TxtMaKH.Text.Trim()
        Dim TenKH As String = TxtTenKH.Text.Trim()
        Dim DiaChi As String = TxtDiaChi.Text.Trim()
        Dim SoDienThoai As String = TxtSDT.Text.Trim()

        If MaKH = "" Then
            MessageBox.Show("Mã khách hàng không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtMaKH.Focus()
            Exit Sub
        End If
        For Each itemToFind As ListViewItem In List_DS.Items
            If itemToFind.Text = MaKH Then
                MessageBox.Show("Mã khách hàng đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TxtMaKH.Focus()
                Exit Sub
            End If
        Next

        ' 2. THÊM VÀO LISTVIEW
        Dim item As New ListViewItem(MaKH)
        item.SubItems.Add(TenKH)
        item.SubItems.Add(DiaChi)
        item.SubItems.Add(SoDienThoai)

        List_DS.Items.Add(item)

        MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

        records.Add("Bản ghi " & (records.Count + 1))
        index = records.Count - 1
        UpdateLabel()

        TxtMaKH.Clear()
        TxtTenKH.Clear()
        TxtDiaChi.Clear()
        TxtSDT.Clear()
        TxtMaKH.Focus()

    End Sub
    Private Sub BtXoa_Click(sender As Object, e As EventArgs) Handles BtXoa.Click
        Dim MaKH_Xoa As String = TxtMaKH.Text.Trim()

        If MaKH_Xoa = "" Then
            MsgBox("Chọn khách hàng cần xóa!", vbExclamation, "Thông báo")
            Exit Sub
        End If

        If MsgBox("Bạn có chắc chắn muốn xóa khách hàng " & MaKH_Xoa & "?", vbYesNo + vbQuestion, "Xác nhận") = vbYes Then
            Dim itemToRemove As ListViewItem = Nothing

            For Each item As ListViewItem In List_DS.Items
                If item.Text = MaKH_Xoa Then
                    itemToRemove = item
                    Exit For
                End If
            Next

            If itemToRemove IsNot Nothing Then
                List_DS.Items.Remove(itemToRemove)
                If records.Count > 0 Then records.RemoveAt(index)
                If index >= records.Count Then index = records.Count - 1
                UpdateLabel()

                MsgBox("Xóa thành công!", vbInformation, "Thông báo")
                TxtMaKH.Clear() : TxtTenKH.Clear() : TxtDiaChi.Clear() : TxtSDT.Clear()
            Else
                MsgBox("Không tìm thấy Mã khách hàng " & MaKH_Xoa & ".", vbExclamation, "Thông báo")
            End If
        End If
    End Sub
    Private Sub BtSua_Click(sender As Object, e As EventArgs) Handles BtSua.Click
        Dim MaKH_Sua As String = TxtMaKH.Text.Trim()

        If MaKH_Sua = "" Then
            MsgBox("Chọn khách hàng cần sửa!", vbExclamation, "Thông báo")
            Exit Sub
        End If

        Dim MaKH_TimThay As Boolean = False
        List_DS.BeginUpdate()

        For Each item As ListViewItem In List_DS.Items
            If item.Text = MaKH_Sua Then
                MaKH_TimThay = True
                item.SubItems(1).Text = TxtTenKH.Text.Trim()
                item.SubItems(2).Text = TxtDiaChi.Text.Trim()
                item.SubItems(3).Text = TxtSDT.Text.Trim()

                MsgBox("Cập nhật thành công!", vbInformation, "Thông báo")
                Exit For
            End If
        Next

        List_DS.EndUpdate()

        If Not MaKH_TimThay Then
            MsgBox("Không tìm thấy Mã khách hàng " & MaKH_Sua & ".", vbExclamation, "Thông báo")
        End If

    End Sub

    Private Sub List_DS_SelectedIndexChanged(sender As Object, e As EventArgs) Handles List_DS.SelectedIndexChanged
        If List_DS.SelectedItems.Count > 0 Then
            Dim selectedItem As ListViewItem = List_DS.SelectedItems(0)

            TxtMaKH.Text = selectedItem.Text
            TxtTenKH.Text = selectedItem.SubItems(1).Text
            TxtDiaChi.Text = selectedItem.SubItems(2).Text
            TxtSDT.Text = selectedItem.SubItems(3).Text
            index = selectedItem.Index
            Ma_Sua = selectedItem.Text
            UpdateLabel()
        End If
    End Sub

    Private Sub BtTroVe_Click(sender As Object, e As EventArgs) Handles BtTroVe.Click
        Dim frmMenu As New Trang_chu()
        frmMenu.Show()
        Me.Hide()
    End Sub
End Class