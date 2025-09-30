Imports System.Data.SqlClient
Imports System.Data

Public Class Trang_chu

    Private Sub BtKhachHang_Click(sender As Object, e As EventArgs) Handles BtKhachHang.Click

        Dim frmKhachHang As New khach_hang()
        frmKhachHang.Show()
        Me.Hide()
    End Sub

    Private Sub BtNhanSu_Click(sender As Object, e As EventArgs) Handles BtNhanSu.Click

        Dim frmNhanSu As New nhan_su()
        frmNhanSu.Show()
        Me.Hide()
    End Sub

    Private Sub BtTaiChinh_Click(sender As Object, e As EventArgs) Handles BtTaiChinh.Click

        Dim frmTaiChinh As New tai_chinh()
        frmTaiChinh.Show()
        Me.Hide()
    End Sub

    Private Sub F_MenuChinh_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing

        Application.Exit()
    End Sub

    Private Sub Trang_chu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class