Imports System.Data.OleDb
Public Class Form_alternatif

    Sub tampil()

        strSQL = "SELECT * FROM data_alternatif order by NIK"
        objCommand = New OleDbCommand(strSQL, Koneksi.open)
        Using Data As OleDbDataReader = objCommand.ExecuteReader
            Dim x As Integer
            LV1.Items.Clear()
            While Data.Read
                LV1.Items.Add(Data("NIK"))
                LV1.Items(x).SubItems.Add(Data("namanasabah"))
                LV1.Items(x).SubItems.Add(Data("jeniskelamin"))
                LV1.Items(x).SubItems.Add(Data("alamat"))
                LV1.Items(x).SubItems.Add(Data("telepon"))
                LV1.Items(x).SubItems.Add(Data("agama"))
                LV1.Items(x).SubItems.Add(Data("usia"))

                x = x + 1
            End While
        End Using
        bersih()
    End Sub
    Sub cari_nik()
        strSQL = "SELECT * FROM data_alternatif where nik like '%" & txt_cari.Text & "%'"
        objCommand = New OleDbCommand(strSQL, Koneksi.open)
        Using Data As OleDbDataReader = objCommand.ExecuteReader
            Dim x As Integer
            LV1.Items.Clear()
            While Data.Read
                LV1.Items.Add(Data("NIK"))
                LV1.Items(x).SubItems.Add(Data("namanasabah"))
                LV1.Items(x).SubItems.Add(Data("jeniskelamin"))
                LV1.Items(x).SubItems.Add(Data("Alamat"))
                LV1.Items(x).SubItems.Add(Data("telepon"))
                LV1.Items(x).SubItems.Add(Data("agama"))
                LV1.Items(x).SubItems.Add(Data("usia"))

                x = x + 1
            End While
        End Using
    End Sub
    Sub cari_nama()
        strSQL = "SELECT * FROM data_alternatif where namanasabah like '%" & txt_cari.Text & "%'"
        objCommand = New OleDbCommand(strSQL, Koneksi.open)
        Using Data As OleDbDataReader = objCommand.ExecuteReader
            Dim x As Integer
            LV1.Items.Clear()
            While Data.Read
                LV1.Items.Add(Data("NIK"))
                LV1.Items(x).SubItems.Add(Data("namanasabah"))
                LV1.Items(x).SubItems.Add(Data("jeniskelamin"))
                LV1.Items(x).SubItems.Add(Data("Alamat"))
                LV1.Items(x).SubItems.Add(Data("telepon"))
                LV1.Items(x).SubItems.Add(Data("agama"))
                LV1.Items(x).SubItems.Add(Data("usia"))

                x = x + 1
            End While
        End Using
    End Sub
  
    Sub bersih()
        txt_nik.Clear()
        txt_nama.Clear()
        cmb_jk.Text = "-Pilih-"
        txt_alamat.Clear()
        txt_telepon.Clear()
        cmb_agama.Text = "-Pilih-"
        txt_usia.Clear()
    End Sub
 
     
   
     
    Private Sub Form_alternatif_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        tampil()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.Text = "NIK" Then
            cari_nik()
        Else
            cari_nama()
        End If
    End Sub

    Private Sub btn_keluar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_keluar.Click
        Me.Hide()
        Form_Menu_Utama.Show()
    End Sub

    Private Sub btn_bersih_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_bersih.Click
        tampil()
    End Sub
 
    Private Sub btn_hapus_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_hapus.Click

        Using Cmd As New OleDbCommand("Delete From [Data_alternatif] where nik='" & _
              txt_nik.Text & "'", Koneksi.open)
            Cmd.CommandType = CommandType.Text
            Cmd.ExecuteNonQuery()
            MsgBox("Berhasil Menghapus data", MsgBoxStyle.Information, "Hapus Data")
            tampil()
        End Using
    End Sub

    Private Sub btn_ubah_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ubah.Click
        Try
            Using cmd As New OleDbCommand("update [data_alternatif] set namanasabah='" & txt_nama.Text & _
                                          "',jeniskelamin='" & cmb_jk.Text & _
                                          "',alamat='" & txt_alamat.Text & _
                                                      "',telepon='" & txt_telepon.Text & _
                                                      "',agama='" & cmb_agama.Text & _
                                                      "',usia='" & txt_usia.Text & "' where nik='" & txt_nik.Text & "'", Koneksi.open)
                cmd.CommandType = CommandType.Text
                cmd.ExecuteNonQuery()
                MsgBox("Berhasil Memperbaiki data", MsgBoxStyle.Information, "Edit Data")
                tampil()

            End Using
        Catch ex As Exception
            'MsgBox(ex.Message())
            MsgBox("Data Sudah Ada, Mohon Periksa Kembali Data Anda", MsgBoxStyle.Critical)
            bersih()
        End Try
    End Sub

    Private Sub btn_simpan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_simpan.Click
        Try
            If txt_nik.Text = "" Or txt_nama.Text = "" Or cmb_jk.Text = "-Pilih-" Or txt_alamat.Text = "" Or txt_telepon.Text = "" Or cmb_agama.Text = "-Pilih-" Or txt_usia.Text = "" _
           Then MsgBox("Data belum lengkap, mohon periksa kembali data yang akan disimpan !", MsgBoxStyle.Exclamation, "Informasi") : Exit Sub
            Using Cmd As New OleDbCommand("Insert Into [data_alternatif] Values('" & _
                                          txt_nik.Text & "','" & _
                                          txt_nama.Text & "','" & _
                                          cmb_jk.Text & "','" & _
                                          txt_alamat.Text & "','" & _
                                          txt_telepon.Text & "','" & _
                                          cmb_agama.Text & "','" & _
                                          txt_usia.Text & "')", Koneksi.open)
                Cmd.CommandType = CommandType.Text
                Cmd.ExecuteNonQuery()
                MsgBox("Berhasil menambah data", MsgBoxStyle.Information, "Tambah Data")
                tampil()

            End Using
        Catch ex As Exception
            'MsgBox(ex.Message())
            MsgBox("Data Sudah Ada, Mohon Periksa Kembali Data Anda", MsgBoxStyle.Critical)
            bersih()
        End Try
    End Sub

    Private Sub LV1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles LV1.DoubleClick
        Try
            If txt_nik.Text = "" Or txt_nama.Text = "" Or cmb_jk.Text = "-Pilih-" Or txt_alamat.Text = "" Or txt_telepon.Text = "" Or cmb_agama.Text = "-Pilih-" Or txt_usia.Text = "" _
           Then MsgBox("Data belum lengkap, mohon periksa kembali data yang akan disimpan !", MsgBoxStyle.Exclamation, "Informasi") : Exit Sub
            Using Cmd As New OleDbCommand("Insert Into [data_alternatif] Values('" & _
                                          txt_nik.Text & "','" & _
                                          txt_nama.Text & "','" & _
                                          cmb_jk.Text & "','" & _
                                          txt_alamat.Text & "','" & _
                                          txt_telepon.Text & "','" & _
                                          cmb_agama.Text & "','" & _
                                          txt_usia.Text & "')", Koneksi.open)
                Cmd.CommandType = CommandType.Text
                Cmd.ExecuteNonQuery()
                MsgBox("Berhasil menambah data", MsgBoxStyle.Information, "Tambah Data")
                tampil()

            End Using
        Catch ex As Exception
            'MsgBox(ex.Message())
            MsgBox("Data Sudah Ada, Mohon Periksa Kembali Data Anda", MsgBoxStyle.Critical)
            bersih()
        End Try
    End Sub
End Class