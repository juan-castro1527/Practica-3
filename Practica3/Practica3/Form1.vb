Public Class Form1
    Private Sub promediador_Click(sender As Object, e As EventArgs) Handles promediador.Click
        Dim mat1, mat2, mat3, mat4, mat5 As Double
        Dim ma As Double
        mat1 = Val(mt1.Text)
        mat2 = Val(mt2.Text)
        mat3 = Val(mt3.Text)
        mat4 = Val(mt4.Text)
        mat5 = Val(mt5.Text)

        ma = (mat1 + mat2 + mat3 + mat4 + mat5) / 5
        result.Text = ma.ToString
    End Sub
End Class
