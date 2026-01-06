<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.btnproses = New System.Windows.Forms.Button()
        Me.txtfolderpath = New System.Windows.Forms.TextBox()
        Me.btnfolderpath = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnproses
        '
        Me.btnproses.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnproses.Location = New System.Drawing.Point(99, 84)
        Me.btnproses.Name = "btnproses"
        Me.btnproses.Size = New System.Drawing.Size(332, 23)
        Me.btnproses.TabIndex = 0
        Me.btnproses.Text = "P R O S E S"
        Me.btnproses.UseVisualStyleBackColor = True
        '
        'txtfolderpath
        '
        Me.txtfolderpath.Location = New System.Drawing.Point(99, 46)
        Me.txtfolderpath.Name = "txtfolderpath"
        Me.txtfolderpath.Size = New System.Drawing.Size(332, 20)
        Me.txtfolderpath.TabIndex = 1
        '
        'btnfolderpath
        '
        Me.btnfolderpath.Location = New System.Drawing.Point(13, 43)
        Me.btnfolderpath.Name = "btnfolderpath"
        Me.btnfolderpath.Size = New System.Drawing.Size(75, 23)
        Me.btnfolderpath.TabIndex = 3
        Me.btnfolderpath.Text = "Folder Path"
        Me.btnfolderpath.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft YaHei", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(94, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(185, 26)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "RENAME FILE PDF"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(126, 84)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(134, 23)
        Me.Button1.TabIndex = 5
        Me.Button1.Text = "Brightness -45%"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.btnfolderpath)
        Me.Panel1.Controls.Add(Me.txtfolderpath)
        Me.Panel1.Controls.Add(Me.btnproses)
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Location = New System.Drawing.Point(11, 11)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(449, 128)
        Me.Panel1.TabIndex = 6
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkOrange
        Me.ClientSize = New System.Drawing.Size(473, 151)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnproses As System.Windows.Forms.Button
    Friend WithEvents txtfolderpath As System.Windows.Forms.TextBox
    Friend WithEvents btnfolderpath As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel

End Class
