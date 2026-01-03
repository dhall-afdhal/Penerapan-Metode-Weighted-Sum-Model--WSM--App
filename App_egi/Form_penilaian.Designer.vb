<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_penilaian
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
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.txt_kode = New System.Windows.Forms.TextBox
        Me.cmb_nik = New System.Windows.Forms.ComboBox
        Me.txt_k1 = New System.Windows.Forms.TextBox
        Me.txt_k2 = New System.Windows.Forms.TextBox
        Me.txt_k3 = New System.Windows.Forms.TextBox
        Me.txt_k4 = New System.Windows.Forms.TextBox
        Me.txt_k5 = New System.Windows.Forms.TextBox
        Me.Button1 = New System.Windows.Forms.Button
        Me.btn_simpan = New System.Windows.Forms.Button
        Me.btn_ubah = New System.Windows.Forms.Button
        Me.btn_hapus = New System.Windows.Forms.Button
        Me.btn_refresh = New System.Windows.Forms.Button
        Me.btn_keluar = New System.Windows.Forms.Button
        Me.lv1 = New System.Windows.Forms.ListView
        Me.ColumnHeader1 = New System.Windows.Forms.ColumnHeader
        Me.ColumnHeader2 = New System.Windows.Forms.ColumnHeader
        Me.ColumnHeader3 = New System.Windows.Forms.ColumnHeader
        Me.ColumnHeader4 = New System.Windows.Forms.ColumnHeader
        Me.ColumnHeader5 = New System.Windows.Forms.ColumnHeader
        Me.ColumnHeader6 = New System.Windows.Forms.ColumnHeader
        Me.ColumnHeader7 = New System.Windows.Forms.ColumnHeader
        Me.ColumnHeader8 = New System.Windows.Forms.ColumnHeader
        Me.cmb_k1 = New System.Windows.Forms.ComboBox
        Me.cmb_k2 = New System.Windows.Forms.ComboBox
        Me.cmb_k3 = New System.Windows.Forms.ComboBox
        Me.cmb_k4 = New System.Windows.Forms.ComboBox
        Me.cmb_k5 = New System.Windows.Forms.ComboBox
        Me.btn_proses = New System.Windows.Forms.Button
        Me.txt_b5 = New System.Windows.Forms.TextBox
        Me.txt_b4 = New System.Windows.Forms.TextBox
        Me.txt_b3 = New System.Windows.Forms.TextBox
        Me.txt_b2 = New System.Windows.Forms.TextBox
        Me.txt_b1 = New System.Windows.Forms.TextBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.txt_hasil = New System.Windows.Forms.TextBox
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(76, 61)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(106, 18)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Kode Penilaian"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(76, 98)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(32, 18)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "NIK"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(76, 136)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(98, 18)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Keturunannya"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(76, 250)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 18)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Agamanya"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(76, 212)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(67, 18)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Hartanya"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(76, 175)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(73, 18)
        Me.Label6.TabIndex = 3
        Me.Label6.Text = "Cantiknya"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(76, 292)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(54, 18)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "IPKnya"
        '
        'txt_kode
        '
        Me.txt_kode.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.txt_kode.Location = New System.Drawing.Point(211, 61)
        Me.txt_kode.Name = "txt_kode"
        Me.txt_kode.Size = New System.Drawing.Size(142, 20)
        Me.txt_kode.TabIndex = 7
        '
        'cmb_nik
        '
        Me.cmb_nik.FormattingEnabled = True
        Me.cmb_nik.Location = New System.Drawing.Point(213, 97)
        Me.cmb_nik.Name = "cmb_nik"
        Me.cmb_nik.Size = New System.Drawing.Size(121, 21)
        Me.cmb_nik.TabIndex = 8
        '
        'txt_k1
        '
        Me.txt_k1.Location = New System.Drawing.Point(391, 134)
        Me.txt_k1.Name = "txt_k1"
        Me.txt_k1.Size = New System.Drawing.Size(62, 20)
        Me.txt_k1.TabIndex = 9
        '
        'txt_k2
        '
        Me.txt_k2.Location = New System.Drawing.Point(391, 173)
        Me.txt_k2.Name = "txt_k2"
        Me.txt_k2.Size = New System.Drawing.Size(62, 20)
        Me.txt_k2.TabIndex = 10
        '
        'txt_k3
        '
        Me.txt_k3.Location = New System.Drawing.Point(391, 210)
        Me.txt_k3.Name = "txt_k3"
        Me.txt_k3.Size = New System.Drawing.Size(62, 20)
        Me.txt_k3.TabIndex = 11
        '
        'txt_k4
        '
        Me.txt_k4.Location = New System.Drawing.Point(391, 248)
        Me.txt_k4.Name = "txt_k4"
        Me.txt_k4.Size = New System.Drawing.Size(62, 20)
        Me.txt_k4.TabIndex = 12
        '
        'txt_k5
        '
        Me.txt_k5.Location = New System.Drawing.Point(391, 290)
        Me.txt_k5.Name = "txt_k5"
        Me.txt_k5.Size = New System.Drawing.Size(62, 20)
        Me.txt_k5.TabIndex = 13
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.LightSeaGreen
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(400, 50)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(118, 36)
        Me.Button1.TabIndex = 14
        Me.Button1.Text = "Tambah"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'btn_simpan
        '
        Me.btn_simpan.BackColor = System.Drawing.Color.LightSeaGreen
        Me.btn_simpan.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_simpan.Location = New System.Drawing.Point(762, 61)
        Me.btn_simpan.Name = "btn_simpan"
        Me.btn_simpan.Size = New System.Drawing.Size(118, 36)
        Me.btn_simpan.TabIndex = 15
        Me.btn_simpan.Text = "Simpan"
        Me.btn_simpan.UseVisualStyleBackColor = False
        '
        'btn_ubah
        '
        Me.btn_ubah.BackColor = System.Drawing.Color.LightSeaGreen
        Me.btn_ubah.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_ubah.Location = New System.Drawing.Point(762, 118)
        Me.btn_ubah.Name = "btn_ubah"
        Me.btn_ubah.Size = New System.Drawing.Size(118, 36)
        Me.btn_ubah.TabIndex = 16
        Me.btn_ubah.Text = "Ubah"
        Me.btn_ubah.UseVisualStyleBackColor = False
        '
        'btn_hapus
        '
        Me.btn_hapus.BackColor = System.Drawing.Color.LightSeaGreen
        Me.btn_hapus.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_hapus.Location = New System.Drawing.Point(762, 236)
        Me.btn_hapus.Name = "btn_hapus"
        Me.btn_hapus.Size = New System.Drawing.Size(118, 36)
        Me.btn_hapus.TabIndex = 17
        Me.btn_hapus.Text = "Hapus"
        Me.btn_hapus.UseVisualStyleBackColor = False
        '
        'btn_refresh
        '
        Me.btn_refresh.BackColor = System.Drawing.Color.LightSeaGreen
        Me.btn_refresh.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_refresh.Location = New System.Drawing.Point(762, 176)
        Me.btn_refresh.Name = "btn_refresh"
        Me.btn_refresh.Size = New System.Drawing.Size(118, 36)
        Me.btn_refresh.TabIndex = 18
        Me.btn_refresh.Text = "Refresh"
        Me.btn_refresh.UseVisualStyleBackColor = False
        '
        'btn_keluar
        '
        Me.btn_keluar.BackColor = System.Drawing.Color.LightSeaGreen
        Me.btn_keluar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_keluar.Location = New System.Drawing.Point(762, 292)
        Me.btn_keluar.Name = "btn_keluar"
        Me.btn_keluar.Size = New System.Drawing.Size(118, 36)
        Me.btn_keluar.TabIndex = 19
        Me.btn_keluar.Text = "Keluar"
        Me.btn_keluar.UseVisualStyleBackColor = False
        '
        'lv1
        '
        Me.lv1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader5, Me.ColumnHeader6, Me.ColumnHeader7, Me.ColumnHeader8})
        Me.lv1.FullRowSelect = True
        Me.lv1.GridLines = True
        Me.lv1.Location = New System.Drawing.Point(38, 350)
        Me.lv1.Name = "lv1"
        Me.lv1.Size = New System.Drawing.Size(815, 131)
        Me.lv1.TabIndex = 20
        Me.lv1.UseCompatibleStateImageBehavior = False
        Me.lv1.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Kode Penilaian"
        Me.ColumnHeader1.Width = 179
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "NIK"
        Me.ColumnHeader2.Width = 156
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "K1"
        Me.ColumnHeader3.Width = 92
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "K2"
        Me.ColumnHeader4.Width = 81
        '
        'ColumnHeader5
        '
        Me.ColumnHeader5.Text = "K3"
        Me.ColumnHeader5.Width = 89
        '
        'ColumnHeader6
        '
        Me.ColumnHeader6.Text = "K4"
        Me.ColumnHeader6.Width = 62
        '
        'ColumnHeader7
        '
        Me.ColumnHeader7.Text = "K5"
        Me.ColumnHeader7.Width = 83
        '
        'ColumnHeader8
        '
        Me.ColumnHeader8.Text = "Hasil"
        '
        'cmb_k1
        '
        Me.cmb_k1.FormattingEnabled = True
        Me.cmb_k1.Items.AddRange(New Object() {"Sangat Rendah (SR)", "Rendah (R)", "Cukup (C)", "Tinggi (T)", "Sangat Tinggi (ST)"})
        Me.cmb_k1.Location = New System.Drawing.Point(213, 137)
        Me.cmb_k1.Name = "cmb_k1"
        Me.cmb_k1.Size = New System.Drawing.Size(121, 21)
        Me.cmb_k1.TabIndex = 21
        '
        'cmb_k2
        '
        Me.cmb_k2.FormattingEnabled = True
        Me.cmb_k2.Items.AddRange(New Object() {"Sangat Rendah (SR)", "Rendah (R)", "Cukup (C)", "Tinggi (T)", "Sangat Tinggi (ST)"})
        Me.cmb_k2.Location = New System.Drawing.Point(213, 176)
        Me.cmb_k2.Name = "cmb_k2"
        Me.cmb_k2.Size = New System.Drawing.Size(121, 21)
        Me.cmb_k2.TabIndex = 22
        '
        'cmb_k3
        '
        Me.cmb_k3.FormattingEnabled = True
        Me.cmb_k3.Items.AddRange(New Object() {"Sangat Rendah (SR)", "Rendah (R)", "Cukup (C)", "Tinggi (T)", "Sangat Tinggi (ST)"})
        Me.cmb_k3.Location = New System.Drawing.Point(213, 210)
        Me.cmb_k3.Name = "cmb_k3"
        Me.cmb_k3.Size = New System.Drawing.Size(121, 21)
        Me.cmb_k3.TabIndex = 23
        '
        'cmb_k4
        '
        Me.cmb_k4.FormattingEnabled = True
        Me.cmb_k4.Items.AddRange(New Object() {"Sangat Rendah (SR)", "Rendah (R)", "Cukup (C)", "Tinggi (T)", "Sangat Tinggi (ST)"})
        Me.cmb_k4.Location = New System.Drawing.Point(213, 251)
        Me.cmb_k4.Name = "cmb_k4"
        Me.cmb_k4.Size = New System.Drawing.Size(121, 21)
        Me.cmb_k4.TabIndex = 24
        '
        'cmb_k5
        '
        Me.cmb_k5.FormattingEnabled = True
        Me.cmb_k5.Items.AddRange(New Object() {"Sangat Rendah (SR)", "Rendah (R)", "Cukup (C)", "Tinggi (T)", "Sangat Tinggi (ST)"})
        Me.cmb_k5.Location = New System.Drawing.Point(213, 290)
        Me.cmb_k5.Name = "cmb_k5"
        Me.cmb_k5.Size = New System.Drawing.Size(121, 21)
        Me.cmb_k5.TabIndex = 25
        '
        'btn_proses
        '
        Me.btn_proses.BackColor = System.Drawing.Color.Red
        Me.btn_proses.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_proses.Location = New System.Drawing.Point(552, 50)
        Me.btn_proses.Name = "btn_proses"
        Me.btn_proses.Size = New System.Drawing.Size(100, 37)
        Me.btn_proses.TabIndex = 26
        Me.btn_proses.Text = "Proses"
        Me.btn_proses.UseVisualStyleBackColor = False
        '
        'txt_b5
        '
        Me.txt_b5.Location = New System.Drawing.Point(502, 290)
        Me.txt_b5.Name = "txt_b5"
        Me.txt_b5.ReadOnly = True
        Me.txt_b5.Size = New System.Drawing.Size(62, 20)
        Me.txt_b5.TabIndex = 31
        Me.txt_b5.Text = "0.2"
        '
        'txt_b4
        '
        Me.txt_b4.Location = New System.Drawing.Point(502, 248)
        Me.txt_b4.Name = "txt_b4"
        Me.txt_b4.ReadOnly = True
        Me.txt_b4.Size = New System.Drawing.Size(62, 20)
        Me.txt_b4.TabIndex = 30
        Me.txt_b4.Text = "0.4"
        '
        'txt_b3
        '
        Me.txt_b3.Location = New System.Drawing.Point(502, 210)
        Me.txt_b3.Name = "txt_b3"
        Me.txt_b3.ReadOnly = True
        Me.txt_b3.Size = New System.Drawing.Size(62, 20)
        Me.txt_b3.TabIndex = 29
        Me.txt_b3.Text = "0.2"
        '
        'txt_b2
        '
        Me.txt_b2.Location = New System.Drawing.Point(502, 173)
        Me.txt_b2.Name = "txt_b2"
        Me.txt_b2.ReadOnly = True
        Me.txt_b2.Size = New System.Drawing.Size(62, 20)
        Me.txt_b2.TabIndex = 28
        Me.txt_b2.Text = "0.1"
        '
        'txt_b1
        '
        Me.txt_b1.Location = New System.Drawing.Point(502, 134)
        Me.txt_b1.Name = "txt_b1"
        Me.txt_b1.ReadOnly = True
        Me.txt_b1.Size = New System.Drawing.Size(62, 20)
        Me.txt_b1.TabIndex = 27
        Me.txt_b1.Text = "0.1"
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.GroupBox1.Controls.Add(Me.txt_hasil)
        Me.GroupBox1.Location = New System.Drawing.Point(589, 237)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(130, 74)
        Me.GroupBox1.TabIndex = 32
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Hasil"
        '
        'txt_hasil
        '
        Me.txt_hasil.Location = New System.Drawing.Point(6, 48)
        Me.txt_hasil.Name = "txt_hasil"
        Me.txt_hasil.Size = New System.Drawing.Size(88, 20)
        Me.txt_hasil.TabIndex = 33
        '
        'Form_penilaian
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLight
        Me.ClientSize = New System.Drawing.Size(979, 493)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txt_b5)
        Me.Controls.Add(Me.txt_b4)
        Me.Controls.Add(Me.txt_b3)
        Me.Controls.Add(Me.txt_b2)
        Me.Controls.Add(Me.txt_b1)
        Me.Controls.Add(Me.btn_proses)
        Me.Controls.Add(Me.cmb_k5)
        Me.Controls.Add(Me.cmb_k4)
        Me.Controls.Add(Me.cmb_k3)
        Me.Controls.Add(Me.cmb_k2)
        Me.Controls.Add(Me.cmb_k1)
        Me.Controls.Add(Me.lv1)
        Me.Controls.Add(Me.btn_keluar)
        Me.Controls.Add(Me.btn_refresh)
        Me.Controls.Add(Me.btn_hapus)
        Me.Controls.Add(Me.btn_ubah)
        Me.Controls.Add(Me.btn_simpan)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txt_k5)
        Me.Controls.Add(Me.txt_k4)
        Me.Controls.Add(Me.txt_k3)
        Me.Controls.Add(Me.txt_k2)
        Me.Controls.Add(Me.txt_k1)
        Me.Controls.Add(Me.cmb_nik)
        Me.Controls.Add(Me.txt_kode)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form_penilaian"
        Me.Text = "Form_penilaian"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txt_kode As System.Windows.Forms.TextBox
    Friend WithEvents cmb_nik As System.Windows.Forms.ComboBox
    Friend WithEvents txt_k1 As System.Windows.Forms.TextBox
    Friend WithEvents txt_k2 As System.Windows.Forms.TextBox
    Friend WithEvents txt_k3 As System.Windows.Forms.TextBox
    Friend WithEvents txt_k4 As System.Windows.Forms.TextBox
    Friend WithEvents txt_k5 As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents btn_simpan As System.Windows.Forms.Button
    Friend WithEvents btn_ubah As System.Windows.Forms.Button
    Friend WithEvents btn_hapus As System.Windows.Forms.Button
    Friend WithEvents btn_refresh As System.Windows.Forms.Button
    Friend WithEvents btn_keluar As System.Windows.Forms.Button
    Friend WithEvents lv1 As System.Windows.Forms.ListView
    Friend WithEvents ColumnHeader1 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader2 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader3 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader4 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader5 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader6 As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnHeader7 As System.Windows.Forms.ColumnHeader
    Friend WithEvents cmb_k1 As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_k2 As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_k3 As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_k4 As System.Windows.Forms.ComboBox
    Friend WithEvents cmb_k5 As System.Windows.Forms.ComboBox
    Friend WithEvents btn_proses As System.Windows.Forms.Button
    Friend WithEvents ColumnHeader8 As System.Windows.Forms.ColumnHeader
    Friend WithEvents txt_b5 As System.Windows.Forms.TextBox
    Friend WithEvents txt_b4 As System.Windows.Forms.TextBox
    Friend WithEvents txt_b3 As System.Windows.Forms.TextBox
    Friend WithEvents txt_b2 As System.Windows.Forms.TextBox
    Friend WithEvents txt_b1 As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txt_hasil As System.Windows.Forms.TextBox
End Class
