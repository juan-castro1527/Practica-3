Public Class Form1
    Private Sub promediador_Click(sender As Object, e As EventArgs) Handles promediador.Click
        Dim mat1, mat2, mat3, mat4, mat5 As Double
        Dim mat6, mat7, mat8, mat9, mat10 As Double
        Dim mat11, mat12, mat13 As Double
        Dim ma As Double
        mat1 = Val(mt1.Text)
        mat2 = Val(mt2.Text)
        mat3 = Val(mt3.Text)
        mat4 = Val(mt4.Text)
        mat5 = Val(mt5.Text)
        mat6 = Val(mt6.Text)
        mat7 = Val(mt7.Text)
        mat8 = Val(mt8.Text)
        mat9 = Val(mt9.Text)
        mat10 = Val(mt10.Text)
        mat11 = Val(mt10.Text)
        mat12 = Val(mt12.Text)
        mat13 = Val(mt13.Text)

        ma = (mat1 + mat2 + mat3 + mat4 + mat5 + mat6 + mat7 + mat8 + mat9 + mat10 + mat11 + mat12 + mat13) / 13
        Dim rma As Double = Math.Round(ma, 1)
        result.Text = rma.ToString

        If ma = 10 Then
            Label15.Text = "Excelente :D"
            Label15.BackColor = Color.Lime
            Label15.ForeColor = Color.Black
        ElseIf ma >= 6 Then
            Label15.Text = "Aprobado :)"
            Label15.BackColor = Color.Green
            Label15.ForeColor = Color.White
        Else
            Label15.Text = "Reprobado :("
            Label15.BackColor = Color.Red
            Label15.ForeColor = Color.White
        End If
    End Sub


End Class
