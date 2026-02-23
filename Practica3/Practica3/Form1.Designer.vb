<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.mt1 = New System.Windows.Forms.TextBox()
        Me.mt2 = New System.Windows.Forms.TextBox()
        Me.mt3 = New System.Windows.Forms.TextBox()
        Me.mt4 = New System.Windows.Forms.TextBox()
        Me.mt5 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.result = New System.Windows.Forms.Label()
        Me.promediador = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(28, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(73, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Soc. y Cultura"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(28, 71)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Matemáticas IV"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(28, 119)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(97, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Med. y Tecnología"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(28, 172)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Inglés"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(28, 218)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(77, 13)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Or. Vocavional"
        '
        'mt1
        '
        Me.mt1.Location = New System.Drawing.Point(171, 24)
        Me.mt1.Name = "mt1"
        Me.mt1.Size = New System.Drawing.Size(100, 20)
        Me.mt1.TabIndex = 5
        Me.mt1.Text = "0"
        Me.mt1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'mt2
        '
        Me.mt2.Location = New System.Drawing.Point(171, 71)
        Me.mt2.Name = "mt2"
        Me.mt2.Size = New System.Drawing.Size(100, 20)
        Me.mt2.TabIndex = 6
        Me.mt2.Text = "0"
        Me.mt2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'mt3
        '
        Me.mt3.Location = New System.Drawing.Point(171, 119)
        Me.mt3.Name = "mt3"
        Me.mt3.Size = New System.Drawing.Size(100, 20)
        Me.mt3.TabIndex = 7
        Me.mt3.Text = "0"
        Me.mt3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'mt4
        '
        Me.mt4.Location = New System.Drawing.Point(171, 172)
        Me.mt4.Name = "mt4"
        Me.mt4.Size = New System.Drawing.Size(100, 20)
        Me.mt4.TabIndex = 8
        Me.mt4.Text = "0"
        Me.mt4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'mt5
        '
        Me.mt5.Location = New System.Drawing.Point(171, 218)
        Me.mt5.Name = "mt5"
        Me.mt5.Size = New System.Drawing.Size(100, 20)
        Me.mt5.TabIndex = 9
        Me.mt5.Text = "0"
        Me.mt5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(492, 71)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(51, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Promedio"
        '
        'result
        '
        Me.result.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.result.Location = New System.Drawing.Point(446, 119)
        Me.result.Name = "result"
        Me.result.Size = New System.Drawing.Size(133, 52)
        Me.result.TabIndex = 11
        Me.result.Text = "0"
        Me.result.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'promediador
        '
        Me.promediador.Location = New System.Drawing.Point(477, 190)
        Me.promediador.Name = "promediador"
        Me.promediador.Size = New System.Drawing.Size(75, 48)
        Me.promediador.TabIndex = 12
        Me.promediador.Text = "Calcular promedio"
        Me.promediador.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 272)
        Me.Controls.Add(Me.promediador)
        Me.Controls.Add(Me.result)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.mt5)
        Me.Controls.Add(Me.mt4)
        Me.Controls.Add(Me.mt3)
        Me.Controls.Add(Me.mt2)
        Me.Controls.Add(Me.mt1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents mt1 As TextBox
    Friend WithEvents mt2 As TextBox
    Friend WithEvents mt3 As TextBox
    Friend WithEvents mt4 As TextBox
    Friend WithEvents mt5 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents result As Label
    Friend WithEvents promediador As Button
End Class
