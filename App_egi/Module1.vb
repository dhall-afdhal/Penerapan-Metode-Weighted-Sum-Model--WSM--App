Imports System.Data.OleDb
Module Module1
    Public Koneksi As New KoneksiDatabase
    Public objCommand As OleDb.OleDbCommand
    Public strSQL As String
    Public STRCetak As String
    Public Parameter As String
    Public cmd As OleDbCommand
    Public rd As OleDbDataReader
    Public str As String

    Public Class KoneksiDatabase
        Public Function open() As OleDb.OleDbConnection
            Dim conect As New OleDb.OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Application.StartupPath & "\database.mdb")
            conect.Open()
            Return conect
        End Function
    End Class
End Module
