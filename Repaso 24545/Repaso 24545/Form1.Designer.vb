<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MikuDayo
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.TetoTest = New System.Windows.Forms.Label()
        Me.Gummies = New System.Windows.Forms.Button()
        Me.Neru = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'TetoTest
        '
        Me.TetoTest.AutoSize = True
        Me.TetoTest.Font = New System.Drawing.Font("Nirmala UI", 27.75!, CType((((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic) _
                Or System.Drawing.FontStyle.Underline) _
                Or System.Drawing.FontStyle.Strikeout), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Me.TetoTest.ForeColor = System.Drawing.Color.Chocolate
        Me.TetoTest.Location = New System.Drawing.Point(52, 38)
        Me.TetoTest.Name = "TetoTest"
        Me.TetoTest.Size = New System.Drawing.Size(195, 50)
        Me.TetoTest.TabIndex = 0
        Me.TetoTest.Text = "Baguettes"
        '
        'Gummies
        '
        Me.Gummies.Font = New System.Drawing.Font("Old English Text MT", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Gummies.Location = New System.Drawing.Point(38, 294)
        Me.Gummies.Name = "Gummies"
        Me.Gummies.Size = New System.Drawing.Size(321, 144)
        Me.Gummies.TabIndex = 1
        Me.Gummies.Text = "GUMI"
        Me.Gummies.UseVisualStyleBackColor = True
        '
        'Neru
        '
        Me.Neru.Font = New System.Drawing.Font("MS Gothic", 27.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Neru.Location = New System.Drawing.Point(445, 294)
        Me.Neru.Name = "Neru"
        Me.Neru.Size = New System.Drawing.Size(321, 144)
        Me.Neru.TabIndex = 2
        Me.Neru.Text = "Demise."
        Me.Neru.UseVisualStyleBackColor = True
        '
        'MikuDayo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Neru)
        Me.Controls.Add(Me.Gummies)
        Me.Controls.Add(Me.TetoTest)
        Me.Name = "MikuDayo"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TetoTest As Label
    Friend WithEvents Gummies As Button
    Friend WithEvents Neru As Button
End Class
