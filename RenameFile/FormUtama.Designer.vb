<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormUtama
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
        Me.btnrenamersyarsi = New System.Windows.Forms.Button()
        Me.btnrsharkit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnrenamersyarsi
        '
        Me.btnrenamersyarsi.Location = New System.Drawing.Point(12, 25)
        Me.btnrenamersyarsi.Name = "btnrenamersyarsi"
        Me.btnrenamersyarsi.Size = New System.Drawing.Size(260, 23)
        Me.btnrenamersyarsi.TabIndex = 0
        Me.btnrenamersyarsi.Text = "REWORK RS YARSI"
        Me.btnrenamersyarsi.UseVisualStyleBackColor = True
        '
        'btnrsharkit
        '
        Me.btnrsharkit.Location = New System.Drawing.Point(12, 54)
        Me.btnrsharkit.Name = "btnrsharkit"
        Me.btnrsharkit.Size = New System.Drawing.Size(260, 23)
        Me.btnrsharkit.TabIndex = 1
        Me.btnrsharkit.Text = "HARAPAN KITA"
        Me.btnrsharkit.UseVisualStyleBackColor = True
        '
        'FormUtama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(284, 261)
        Me.Controls.Add(Me.btnrsharkit)
        Me.Controls.Add(Me.btnrenamersyarsi)
        Me.Name = "FormUtama"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormUtama"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnrenamersyarsi As System.Windows.Forms.Button
    Friend WithEvents btnrsharkit As System.Windows.Forms.Button
End Class
