Imports System.Data.OleDb
Public Class Form1
 
 
    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim Login As String = "SELECT * FROM [user] WHERE username='" & TextBox1.Text & "' AND Password='" & TextBox2.Text & "'"
        Dim cmd As New OleDbCommand(Login, Koneksi.open)
        Koneksi.open()
        Dim reader As OleDbDataReader = cmd.ExecuteReader
        If reader.HasRows = True Then
            reader.Read()
            If TextBox1.Text = reader.Item("username").ToString And TextBox2.Text = reader.Item("Password").ToString Then
                MessageBox.Show("Login Sukses..")
                Me.Hide()
                TextBox1.Clear()
                TextBox2.Clear()
                'untuk link ke menu utama
                Form_Menu_Utama.Show()
                Me.Hide()

            End If
        Else
            TextBox1.Clear()
            TextBox2.Clear()

            MsgBox("User name atau password yang anda ketikkan salah!", MsgBoxStyle.OkCancel, "Peringatan")
        End If

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        End
    End Sub
End Class
