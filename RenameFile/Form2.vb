Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Text.RegularExpressions
Public Class Form2

    Private Sub btnfolderpath_Click(sender As Object, e As EventArgs) Handles btnfolderpath.Click
        ' Buka FolderBrowserDialog untuk memilih folder
        Using folderDialog As New FolderBrowserDialog()
            folderDialog.ShowNewFolderButton = False ' Opsional: hanya bisa memilih folder yang sudah ada
            If folderDialog.ShowDialog() = DialogResult.OK Then
                txtfolderpath.Text = folderDialog.SelectedPath
            End If
        End Using
    End Sub
    Private Sub btnrename_Click(sender As Object, e As EventArgs) Handles btnrename.Click
        ' Pastikan folder path tidak kosong
        If txtfolderpath.Text.Trim() = "" Then
            MsgBox("Pilih folder terlebih dahulu!", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        ' Ambil semua file PDF di folder dan subfolder
        Dim files As String() = Directory.GetFiles(txtfolderpath.Text, "*.pdf", SearchOption.AllDirectories)

        For Each filePath In files
            Dim directoryPath As String = Path.GetDirectoryName(filePath) ' Ambil path folder file
            Dim fileName As String = Path.GetFileNameWithoutExtension(filePath) ' Ambil nama file tanpa ekstensi
            Dim fileExtension As String = Path.GetExtension(filePath) ' Ambil ekstensi file

            ' Gunakan regex untuk menghapus underscore berlebih
            Dim newFileName As String = Regex.Replace(fileName, "_+", "_") ' Mengganti banyak "_" menjadi satu "_"

            ' Buat path baru dengan nama file yang diperbaiki
            Dim newFilePath As String = Path.Combine(directoryPath, newFileName & fileExtension)

            ' Jika nama berubah, lakukan rename
            If filePath <> newFilePath Then
                Try
                    File.Move(filePath, newFilePath)
                    Console.WriteLine("Berhasil mengubah: {filePath} -> {newFilePath}")
                Catch ex As Exception
                    MsgBox("Gagal mengubah nama file: {filePath}{vbNewLine}{ex.Message}", MsgBoxStyle.Critical, "Error")
                End Try
            End If
        Next

        MsgBox("Proses rename selesai!", MsgBoxStyle.Information, "Selesai")

    End Sub

End Class