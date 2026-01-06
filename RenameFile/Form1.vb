Imports System.Drawing
Imports System.Drawing.Imaging
Public Class Form1

    Private Sub btnproses_Click(sender As Object, e As EventArgs) Handles btnproses.Click
        'Ambil path dari TextBox txtfolderpath
        Dim folderPath As String = txtfolderpath.Text

        ' Cek apakah folder ada
        If Not IO.Directory.Exists(folderPath) Then
            MessageBox.Show("Folder tidak ditemukan.")
            Return
        End If

        ' Ambil semua file PDF di folder tersebut
        Dim pdfFiles As String() = IO.Directory.GetFiles(folderPath, "*.pdf")

        ' Proses setiap file PDF
        For Each filePath As String In pdfFiles
            Try
                ' Ambil nama file tanpa path dan tanpa ekstensi
                Dim fileName As String = IO.Path.GetFileNameWithoutExtension(filePath)

                ' Pisahkan nama berdasarkan underscore (_)
                Dim parts As String() = fileName.Split("_"c)

                ' Pastikan jumlah bagian minimal 3
                If parts.Length >= 3 Then
                    ' Ambil kode dan ubah formatnya
                    Dim kode As String = parts(0).Substring(1) ' Hilangkan '0' di awal
                    Dim formattedKode As String = _
                        kode.Substring(0, 2) & "-" & kode.Substring(2, 2) & "-" & kode.Substring(4)

                    ' Tentukan nama file baru dengan path lengkap
                    Dim newFileName As String = formattedKode & ".pdf"
                    Dim newFilePath As String = IO.Path.Combine(folderPath, newFileName)

                    ' Ganti nama file jika belum ada nama file dengan nama baru
                    If Not IO.File.Exists(newFilePath) Then
                        IO.File.Move(filePath, newFilePath)
                    Else
                        MessageBox.Show("File " & newFileName & " sudah ada. Melewatkan...")
                    End If
                Else
                    MessageBox.Show("Format nama file " & fileName & " tidak valid.")
                End If

            Catch ex As Exception
                ' Tangani error jika ada
                MessageBox.Show("Gagal memproses file " & filePath & ": " & ex.Message)
            End Try
        Next

        MessageBox.Show("Proses selesai!")
    End Sub

    Private Sub btnfolderpath_Click(sender As Object, e As EventArgs) Handles btnfolderpath.Click
        ' Buka FolderBrowserDialog untuk memilih folder
        Using folderDialog As New FolderBrowserDialog()
            If folderDialog.ShowDialog() = DialogResult.OK Then
                txtfolderpath.Text = folderDialog.SelectedPath
            End If
        End Using
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Direktori input dan output
        Dim inputDir As String = "C:\Users\padama\Desktop\image\241120-0001 (388 item)"
        Dim outputDir As String = "C:\Users\padama\Desktop\image\241120-0001"

        ' Pastikan folder output ada
        If Not IO.Directory.Exists(outputDir) Then
            IO.Directory.CreateDirectory(outputDir)
        End If

        ' Proses setiap file dalam folder input
        For Each filePath As String In IO.Directory.GetFiles(inputDir, "*.jpg")
            Dim originalImage As Bitmap = CType(Image.FromFile(filePath), Bitmap)

            ' Kurangi brightness
            Dim adjustedImage As Bitmap = AdjustBrightness(originalImage, 0.7) ' 100% - 45% = 55%

            ' Simpan gambar hasil
            Dim fileName As String = IO.Path.GetFileName(filePath)
            adjustedImage.Save(IO.Path.Combine(outputDir, fileName), ImageFormat.Jpeg)

            ' Bersihkan objek untuk menghemat memori
            originalImage.Dispose()
            adjustedImage.Dispose()
        Next

        MessageBox.Show("Proses selesai!")
    End Sub
    Private Function AdjustBrightness(image As Bitmap, brightnessFactor As Double) As Bitmap
        Dim tempBitmap As New Bitmap(image.Width, image.Height)
        Dim g As Graphics = Graphics.FromImage(tempBitmap)
        Dim brightnessMatrix As New Imaging.ColorMatrix(New Single()() {
            New Single() {brightnessFactor, 0, 0, 0, 0},
            New Single() {0, brightnessFactor, 0, 0, 0},
            New Single() {0, 0, brightnessFactor, 0, 0},
            New Single() {0, 0, 0, 1, 0},
            New Single() {0, 0, 0, 0, 1}
        })

        Dim attributes As New Imaging.ImageAttributes()
        attributes.SetColorMatrix(brightnessMatrix)

        g.DrawImage(image, New Rectangle(0, 0, image.Width, image.Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes)
        g.Dispose()
        Return tempBitmap
    End Function

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
