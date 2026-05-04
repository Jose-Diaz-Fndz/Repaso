Public Class MikuDayo
    'Click en el botón para cambiar la etiqueta
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Gummies.Click
        TetoTest.Text = "Uhh Miku already ate them. 💀💀"
        TetoTest.ForeColor = Color.PaleVioletRed
        TetoTest.BackColor = Color.IndianRed
    End Sub
    'Click en la etiqueta para cambiarla
    Private Sub TetoTest_Click(sender As Object, e As EventArgs) Handles TetoTest.Click
        TetoTest.Text = "Lowkey I was kidding. Teto here you go."
        TetoTest.ForeColor = Color.LimeGreen
        TetoTest.BackColor = Color.CadetBlue
    End Sub
    'Click para desaparecer todo
    Private Sub Neru_Click(sender As Object, e As EventArgs) Handles Neru.Click
        If Gummies.Visible = True Then
            Gummies.Visible = False
            TetoTest.Visible = False
        ElseIf Gummies.Visible = False Then
            Gummies.Visible = True
            TetoTest.Visible = True
        End If
    End Sub
End Class