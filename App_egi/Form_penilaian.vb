Imports System.Data.OleDb
Public Class Form_penilaian

    Sub auto_num()
        Koneksi.open()
        strSQL = "SELECT MAX(kode_penilaian) AS N FROM penilaian Where Left(kode_penilaian,4)=" & Year(Now) & ""
        objCommand = New OleDbCommand(strSQL, Koneksi.open)
        Using Data As OleDbDataReader = objCommand.ExecuteReader
            Data.Read()

            If Data.HasRows = True Then
                If Microsoft.VisualBasic.IsDBNull(Data("N")) = True Then
                    txt_kode.Text = Year(Now) & "10001"
                Else
                    txt_kode.Text = Data("N")
                    txt_kode.Text = Microsoft.VisualBasic.Right(txt_kode.Text, 5)
                    txt_kode.Text = Val(txt_kode.Text) + 1
                    If Len(txt_kode.Text) = 1 Then
                        txt_kode.Text = Year(Now) & "1000" & txt_kode.Text
                    ElseIf Len(txt_kode.Text) = 2 Then
                        txt_kode.Text = Year(Now) & "100" & txt_kode.Text
                    ElseIf Len(txt_kode.Text) = 3 Then
                        txt_kode.Text = Year(Now) & "10" & txt_kode.Text
                    ElseIf Len(txt_kode.Text) = 4 Then
                        txt_kode.Text = Year(Now) & "1" & txt_kode.Text
                    ElseIf Len(txt_kode.Text) = 5 Then
                        txt_kode.Text = Year(Now) & txt_kode.Text

                    End If
                End If
            Else

            End If
        End Using
    End Sub
    Sub isi_cmd()

        Using Cmd As New OleDbCommand("select * from data_alternatif order by nik", Koneksi.open)
            Dim dtR As OleDbDataReader = Cmd.ExecuteReader
            cmb_nik.Text = "-Pilih-"
            If dtR.HasRows = True Then
                While dtR.Read
                    cmb_nik.Items.Add(dtR(0))
                    ''& " " & dtR(1)

                End While
            End If
        End Using
    End Sub
    Sub tampil()

        strSQL = "SELECT * FROM penilaian order by kode_penilaian"
        objCommand = New OleDbCommand(strSQL, Koneksi.open)
        Using Data As OleDbDataReader = objCommand.ExecuteReader
            Dim x As Integer
            LV1.Items.Clear()
            While Data.Read
                lv1.Items.Add(Data("kode_penilaian"))
                lv1.Items(x).SubItems.Add(Data("nik"))
                lv1.Items(x).SubItems.Add(Data("k1"))
                lv1.Items(x).SubItems.Add(Data("k2"))
                lv1.Items(x).SubItems.Add(Data("k3"))
                lv1.Items(x).SubItems.Add(Data("k4"))
                lv1.Items(x).SubItems.Add(Data("k5"))
                lv1.Items(x).SubItems.Add(Data("hasil"))

                x = x + 1
            End While
        End Using
        bersih()
    End Sub
    Sub bersih()
        txt_k1.Clear()
        txt_k2.Clear()
        txt_k3.Clear()
        txt_k4.Clear()
        txt_k5.Clear()
        txt_kode.Text = "-"
        txt_hasil.Clear()

        cmb_k1.Text = "-Pilih-"
        cmb_k2.Text = "-Pilih-"
        cmb_k3.Text = "-Pilih-"
        cmb_k4.Text = "-Pilih-"
        cmb_k5.Text = "-Pilih-"
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        auto_num()
    End Sub

    Private Sub Form_penilaian_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        isi_cmd()
        tampil()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_simpan.Click
        Try
            If txt_kode.Text = "" Or cmb_nik.Text = "" Or txt_k1.Text = "-Pilih-" Or txt_k2.Text = "" Or txt_k3.Text = "" Or txt_k4.Text = "-Pilih-" Or txt_k5.Text = "" Or txt_hasil.Text = "" _
           Then MsgBox("Data belum lengkap, mohon periksa kembali data yang akan disimpan !", MsgBoxStyle.Exclamation, "Informasi") : Exit Sub
            Using Cmd As New OleDbCommand("Insert Into [penilaian] Values('" & _
                                          txt_kode.Text & "','" & _
                                          cmb_nik.Text & "','" & _
                                          txt_k1.Text & "','" & _
                                          txt_k2.Text & "','" & _
                                          txt_k3.Text & "','" & _
                                          txt_k4.Text & "','" & _
                                          txt_k5.Text & "','" & _
                                          txt_hasil.Text & "')", Koneksi.open)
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
    Sub proses()
        'coding k1
        If cmb_k1.Text = "Sangat Rendah (SR)" Then
            txt_k1.Text = 0
        ElseIf cmb_k1.Text = "Rendah (R)" Then
            txt_k1.Text = 0.25
        ElseIf cmb_k1.Text = "Cukup (C)" Then
            txt_k1.Text = 0.5
        ElseIf cmb_k1.Text = "Tinggi (T)" Then
            txt_k1.Text = 0.75
        ElseIf cmb_k1.Text = "Sangat Tinggi (ST)" Then
            txt_k1.Text = 1
        End If

        'coding k2
        If cmb_k2.Text = "Sangat Rendah (SR)" Then
            txt_k2.Text = 0
        ElseIf cmb_k2.Text = "Rendah (R)" Then
            txt_k2.Text = 0.25
        ElseIf cmb_k2.Text = "Cukup (C)" Then
            txt_k2.Text = 0.5
        ElseIf cmb_k2.Text = "Tinggi (T)" Then
            txt_k2.Text = 0.75
        ElseIf cmb_k2.Text = "Sangat Tinggi (ST)" Then
            txt_k2.Text = 1

        End If

        'coding k3
        If cmb_k3.Text = "Sangat Rendah (SR)" Then
            txt_k3.Text = 0
        ElseIf cmb_k3.Text = "Rendah (R)" Then
            txt_k3.Text = 0.25
        ElseIf cmb_k3.Text = "Cukup (C)" Then
            txt_k3.Text = 0.5
        ElseIf cmb_k3.Text = "Tinggi (T)" Then
            txt_k3.Text = 0.75
        ElseIf cmb_k3.Text = "Sangat Tinggi (ST)" Then
            txt_k3.Text = 1

        End If

        'coding k4
        If cmb_k4.Text = "Sangat Rendah (SR)" Then
            txt_k4.Text = 0
        ElseIf cmb_k4.Text = "Rendah (R)" Then
            txt_k4.Text = 0.25
        ElseIf cmb_k4.Text = "Cukup (C)" Then
            txt_k4.Text = 0.5
        ElseIf cmb_k4.Text = "Tinggi (T)" Then
            txt_k4.Text = 0.75
        ElseIf cmb_k4.Text = "Sangat Tinggi (ST)" Then
            txt_k4.Text = 1

        End If

        'coding k5
        If cmb_k5.Text = "Sangat Rendah (SR)" Then
            txt_k5.Text = 0
        ElseIf cmb_k5.Text = "Rendah (R)" Then
            txt_k5.Text = 0.25
        ElseIf cmb_k5.Text = "Cukup (C)" Then
            txt_k5.Text = 0.5
        ElseIf cmb_k5.Text = "Tinggi (T)" Then
            txt_k5.Text = 0.75
        ElseIf cmb_k5.Text = "Sangat Tinggi (ST)" Then
            txt_k5.Text = 1

        End If

         

    End Sub
     
    Private Sub btn_proses_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_proses.Click
        proses()

    End Sub
 

    Private Sub btn_keluar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_keluar.Click
        Close()
    End Sub
End Class