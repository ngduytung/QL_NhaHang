
Imports System.Data.SqlClient
        Imports System.Data

Public Class Form1

    Public Shared Ket_Noi As SqlConnection

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Ket_Noi = New SqlConnection("Data Source=ADMIN-PC\SQLEXPRESS;Initial Catalog=NhaHang;Integrated Security=True")
            Ket_Noi.Open()

            MsgBox("Kết nối CSDL thành công!", vbInformation)

            Dim frmMenu As New Trang_chu()
            frmMenu.Show()
            Me.Hide()

        Catch ex As Exception
            MsgBox("Lỗi kết nối CSDL: " & ex.Message, vbCritical)
                Me.Close()
            End Try
        End Sub

    Private Sub Form1_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing

        If Not Ket_Noi Is Nothing AndAlso Ket_Noi.State = ConnectionState.Open Then
                Ket_Noi.Close()
            End If
        End Sub

    Private Sub BtMenu_Click(sender As Object, e As EventArgs) Handles BtMenu.Click
        Dim frmMenu As New Trang_chu()
        frmMenu.Show()
        Me.Hide()
    End Sub
End Class
