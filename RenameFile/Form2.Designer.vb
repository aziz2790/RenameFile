<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Me.txtfolderpath = New System.Windows.Forms.TextBox()
        Me.btnfolderpath = New System.Windows.Forms.Button()
        Me.btnrename = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtfolderpath
        '
        Me.txtfolderpath.Location = New System.Drawing.Point(105, 63)
        Me.txtfolderpath.Name = "txtfolderpath"
        Me.txtfolderpath.Size = New System.Drawing.Size(332, 20)
        Me.txtfolderpath.TabIndex = 2
        '
        'btnfolderpath
        '
        Me.btnfolderpath.Location = New System.Drawing.Point(12, 63)
        Me.btnfolderpath.Name = "btnfolderpath"
        Me.btnfolderpath.Size = New System.Drawing.Size(75, 23)
        Me.btnfolderpath.TabIndex = 4
        Me.btnfolderpath.Text = "Folder Path"
        Me.btnfolderpath.UseVisualStyleBackColor = True
        '
        'btnrename
        '
        Me.btnrename.Location = New System.Drawing.Point(105, 103)
        Me.btnrename.Name = "btnrename"
        Me.btnrename.Size = New System.Drawing.Size(332, 23)
        Me.btnrename.TabIndex = 5
        Me.btnrename.Text = "RENAME"
        Me.btnrename.UseVisualStyleBackColor = True
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(473, 151)
        Me.Controls.Add(Me.btnrename)
        Me.Controls.Add(Me.btnfolderpath)
        Me.Controls.Add(Me.txtfolderpath)
        Me.Name = "Form2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtfolderpath As System.Windows.Forms.TextBox
    Friend WithEvents btnfolderpath As System.Windows.Forms.Button
    Friend WithEvents btnrename As System.Windows.Forms.Button
End Class
