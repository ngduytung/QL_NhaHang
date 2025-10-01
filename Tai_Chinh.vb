
Imports System.Data.SqlClient
    Imports System.Data

Public Class Tai_Chinh
    Private Ma_BtSua As String
    Private records As New List(Of String)
    Private index As Integer = 0


    Private Sub Tai_Chinh_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        List_DS.View = View.Details
        List_DS.Columns.Add("Mã GD", 80, HorizontalAlignment.Center)
        List_DS.Columns.Add("Số Tiền", 120, HorizontalAlignment.Center)
        List_DS.Columns.Add("Nội Dung", 100, HorizontalAlignment.Center)
        List_DS.Columns.Add("Ngày ", 100, HorizontalAlignment.Center)
        List_DS.Columns.Add("Loại", 100, HorizontalAlignment.Center)

    End Sub
    Private Sub Them_Click(sender As Object, e As EventArgs) Handles Them.Click
        Dim MaGD As String = TxtMaGD.Text.Trim()
        Dim SoTien As String = TxtSoTien.Text.Trim()
        Dim NoiDung As String = TxtNoiDung.Text.Trim()
        Dim LoaiGD As String = CbLoaiGD.Text.Trim()
        Dim Ngay As String = Date_N.Text.Trim()
        If MaGD = "" Then
            MessageBox.Show("Mã Giao Dịch không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        For Each TxtMaGD As ListViewItem In List_DS.Items
            If TxtMaGD.Text = MaGD Then
                MessageBox.Show("Mã Giao Dịch đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        Next
        Dim item As New ListViewItem(MaGD)
        item.SubItems.Add(SoTien)
        item.SubItems.Add(NoiDung)
        item.SubItems.Add(Ngay)
        item.SubItems.Add(LoaiGD)
        List_DS.Items.Add(item)
        MessageBox.Show("Thêm Mã Giao Dịch thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

        '==
        records.Add("Bản ghi " & (records.Count + 1))
        index = records.Count - 1
        '==
        TxtMaGD.Clear()
        TxtSoTien.Clear()
        TxtNoiDung.Clear()

        CbLoaiGD.Text = ""
        TxtMaGD.Focus()

    End Sub
    Private Sub CbLoaiGD_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbLoaiGD.SelectedIndexChanged
        Dim Chucvu As String
        Chucvu = CbLoaiGD.Text
        Select Case Chucvu
            Case "Thu"
                TxtSoTien.Text = 3000000
            Case "Chi"
                TxtSoTien.Text = 25000000

        End Select

    End Sub
    Private Sub BtSua_Click(sender As Object, e As EventArgs) Handles BtSua.Click
        Ma_BtSua = InputBox("Nhập Mã Giao Dịch cần sửa: ", "Nhập đi..")
        If String.IsNullOrWhiteSpace(Ma_BtSua) Then
            MessageBox.Show("Nhập Mã Giao Dịch", "Lỗi ", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim Ma_TK As Boolean = False
        For Each iTEM As ListViewItem In List_DS.Items
            If iTEM.Text = Ma_BtSua Then
                Ma_TK = True
                TxtSoTien.Text = iTEM.SubItems(1).Text
                TxtNoiDung.Text = iTEM.SubItems(2).Text
                Date_N.Text = iTEM.SubItems(3).Text
                CbLoaiGD.Text = iTEM.SubItems(4).Text
                Exit Sub
            End If
        Next
    End Sub
    Private Sub BtLuu_Click(sender As Object, e As EventArgs) Handles BtLuu.Click
        If String.IsNullOrWhiteSpace(Ma_BtSua) Then
            MsgBox("Không có Mã Giao Dịch này")
        End If
        Dim Ma_KT As Boolean = False
        List_DS.BeginUpdate()
        For Each item As ListViewItem In List_DS.Items
            If item.Text = Ma_BtSua Then
                Ma_KT = True
                If Not String.IsNullOrWhiteSpace(TxtSoTien.Text) Then item.SubItems(1).Text = TxtSoTien.Text
                If Not String.IsNullOrWhiteSpace(TxtNoiDung.Text) Then item.SubItems(2).Text = TxtNoiDung.Text
                If Not String.IsNullOrWhiteSpace(Date_N.Text) Then item.SubItems(3).Text = Date_N.Text
                If Not String.IsNullOrWhiteSpace(CbLoaiGD.Text) Then item.SubItems(4).Text = CbLoaiGD.Text
                MsgBox("Lưu thành công")
                TxtSoTien.Clear()
                CbLoaiGD.Text = ""
                Date_N.Text = ""
                TxtNoiDung.Clear()
                TxtMaGD.Focus()
                Exit For
            End If
        Next
        List_DS.EndUpdate()
    End Sub
    Private Sub BtXoa_Click(sender As Object, e As EventArgs) Handles BtXoa.Click

        Dim recordID As String
        recordID = InputBox("Nhập Mã Giao Dịch cần xóa:", "Xóa bản ghi")

        If recordID <> "" Then
            For Each item As ListViewItem In List_DS.Items
                If item.Text = recordID Then
                    List_DS.Items.Remove(item)
                    MsgBox("Bản ghi " & recordID & " đã được xóa.", vbInformation)
                    Exit Sub
                End If
            Next

            MsgBox("Không tìm thấy Mã Giao Dịch " & recordID & ".", vbExclamation)
        Else
            MsgBox("Bạn chưa nhập Mã Giao Dịch.", vbExclamation)
        End If
    End Sub
    Private Sub BtTroVe_Click(sender As Object, e As EventArgs) Handles BtTroVe.Click
        Dim frmMenu As New Trang_chu()
        frmMenu.Show()
        Me.Hide()
    End Sub
End Class

