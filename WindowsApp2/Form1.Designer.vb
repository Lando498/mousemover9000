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
        Me.components = New System.ComponentModel.Container()
        Me.down = New System.Windows.Forms.Button()
        Me.up = New System.Windows.Forms.Button()
        Me.right = New System.Windows.Forms.Button()
        Me.left = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'down
        '
        Me.down.Location = New System.Drawing.Point(85, 85)
        Me.down.Name = "down"
        Me.down.Size = New System.Drawing.Size(75, 75)
        Me.down.TabIndex = 0
        Me.down.Text = "↓"
        Me.down.UseVisualStyleBackColor = True
        '
        'up
        '
        Me.up.Location = New System.Drawing.Point(85, 4)
        Me.up.Name = "up"
        Me.up.Size = New System.Drawing.Size(75, 75)
        Me.up.TabIndex = 1
        Me.up.Text = "↑"
        Me.up.UseVisualStyleBackColor = True
        '
        'right
        '
        Me.right.Location = New System.Drawing.Point(165, 85)
        Me.right.Name = "right"
        Me.right.Size = New System.Drawing.Size(75, 75)
        Me.right.TabIndex = 2
        Me.right.Text = "→"
        Me.right.UseVisualStyleBackColor = True
        '
        'left
        '
        Me.left.Location = New System.Drawing.Point(4, 85)
        Me.left.Name = "left"
        Me.left.Size = New System.Drawing.Size(75, 75)
        Me.left.TabIndex = 3
        Me.left.Text = "←"
        Me.left.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(244, 163)
        Me.Controls.Add(Me.left)
        Me.Controls.Add(Me.right)
        Me.Controls.Add(Me.up)
        Me.Controls.Add(Me.down)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents down As Button
    Friend WithEvents up As Button
    Friend WithEvents right As Button
    Friend WithEvents left As Button
    Friend WithEvents Timer1 As Timer
End Class
